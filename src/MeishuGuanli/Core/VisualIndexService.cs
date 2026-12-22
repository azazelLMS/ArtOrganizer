using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MeishuGuanli.Core;

public sealed class VisualIndexStatus
{
    public int Indexed { get; set; }
    public int Total { get; set; }
    public bool IsIndexing { get; set; }
    public long ScanVersion { get; set; }
}

public sealed class VisualIndexService : IDisposable
{
    private const int CacheSchemaVersion = 1;
    private const int PersistEveryItems = 120;

    private static readonly JsonSerializerOptions CacheJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private readonly string _cacheFilePath;
    private readonly object _cacheLock = new();
    private readonly Dictionary<string, CharacterVisualFeature> _cache = new(StringComparer.Ordinal);
    private bool _cacheDirty;

    private readonly object _runLock = new();
    private CancellationTokenSource? _runCts;
    private Task? _runTask;
    private long _activeScanVersion;
    private int _indexedCount;
    private int _totalCount;
    private bool _isIndexing;
    private string? _priorityProjectKey;

    private readonly object _queueLock = new();
    private readonly List<AssetItem> _pendingQueue = [];
    private int _itemsSinceLastSave;
    private bool _disposed;

    public event Action<VisualIndexStatus>? StatusUpdated;

    public VisualIndexService(string cacheFilePath)
    {
        _cacheFilePath = cacheFilePath;
        LoadCacheFromDisk();
    }

    public static string ComputeCacheKey(AssetItem asset)
    {
        return ComputeCacheKey(asset.AbsolutePath, asset.LastWriteTicks, asset.FileSize);
    }

    public static string ComputeCacheKey(string absolutePath, long lastWriteTicks, long fileSize)
    {
        string raw = $"{absolutePath.ToLowerInvariant()}|{lastWriteTicks}|{fileSize}|vv{CacheSchemaVersion}";
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash)[..24].ToLowerInvariant();
    }

    public VisualIndexStatus GetStatus()
    {
        lock (_runLock)
        {
            return new VisualIndexStatus
            {
                Indexed = _indexedCount,
                Total = _totalCount,
                IsIndexing = _isIndexing,
                ScanVersion = _activeScanVersion
            };
        }
    }

    public CharacterVisualFeature? TryGetCached(AssetItem asset)
    {
        string key = ComputeCacheKey(asset);
        lock (_cacheLock)
        {
            return _cache.TryGetValue(key, out var feat) ? feat : null;
        }
    }

    public async Task<CharacterVisualFeature?> GetOrExtractAsync(AssetItem asset, CancellationToken ct = default)
    {
        string key = ComputeCacheKey(asset);
        lock (_cacheLock)
        {
            if (_cache.TryGetValue(key, out var cached))
                return cached;
        }

        var feat = await CharacterFeatureExtractor.ExtractFromFileAsync(asset.AbsolutePath, ct).ConfigureAwait(false);
        if (feat is null)
        {
            if (!string.Equals(asset.Format, "WEBP", StringComparison.OrdinalIgnoreCase))
            {
                feat = CharacterVisualFeature.Empty();
            }
            else
            {
                return null;
            }
        }

        lock (_cacheLock)
        {
            _cache[key] = feat;
            _cacheDirty = true;
        }
        SaveCacheToDiskIfDirty();
        return feat;
    }

    public void ScheduleIndexing(LibrarySnapshot snapshot, string? priorityProjectKey = null)
    {
        if (_disposed)
            return;

        List<AssetItem> uncached = [];
        lock (_cacheLock)
        {
            foreach (var asset in snapshot.Assets)
            {
                if (!_cache.ContainsKey(ComputeCacheKey(asset)))
                    uncached.Add(asset);
            }
        }

        CancellationTokenSource nextCts;
        lock (_runLock)
        {
            _runCts?.Cancel();
            _runCts?.Dispose();
            _runCts = null;

            _activeScanVersion = snapshot.ScanVersion;
            _totalCount = snapshot.Assets.Count;
            _indexedCount = _totalCount - uncached.Count;
            if (!string.IsNullOrWhiteSpace(priorityProjectKey))
                _priorityProjectKey = priorityProjectKey;

            if (uncached.Count == 0)
            {
                _isIndexing = false;
                return;
            }

            _isIndexing = true;
            nextCts = new CancellationTokenSource();
            _runCts = nextCts;
        }

        lock (_queueLock)
        {
            _pendingQueue.Clear();
            ReorderWithPriority(uncached, _priorityProjectKey);
            _pendingQueue.AddRange(uncached);
        }

        long scanVersion = snapshot.ScanVersion;
        _runTask = Task.Run(() => RunWorkersAsync(scanVersion, nextCts.Token));
    }

    public void PrioritizeProject(string? projectKey)
    {
        if (string.IsNullOrWhiteSpace(projectKey))
            return;

        lock (_runLock)
        {
            _priorityProjectKey = projectKey;
        }

        lock (_queueLock)
        {
            if (_pendingQueue.Count > 1)
                ReorderWithPriority(_pendingQueue, projectKey);
        }
    }

    private async Task RunWorkersAsync(long scanVersion, CancellationToken ct)
    {
        int workerCount = Math.Clamp(Environment.ProcessorCount / 3, 1, 2);
        long lastEmitTick = Environment.TickCount64;
        var emitLock = new object();

        void EmitStatus(bool force, bool isDone)
        {
            VisualIndexStatus? payload = null;
            lock (emitLock)
            {
                long now = Environment.TickCount64;
                if (!force && (now - lastEmitTick) < 600)
                    return;
                lastEmitTick = now;
            }

            lock (_runLock)
            {
                if (_activeScanVersion != scanVersion)
                    return;
                if (isDone)
                    _isIndexing = false;
                payload = new VisualIndexStatus
                {
                    Indexed = _indexedCount,
                    Total = _totalCount,
                    IsIndexing = _isIndexing,
                    ScanVersion = scanVersion
                };
            }

            StatusUpdated?.Invoke(payload);
        }

        async Task WorkerLoop()
        {
            while (!ct.IsCancellationRequested)
            {
                AssetItem? asset = null;
                lock (_queueLock)
                {
                    if (_pendingQueue.Count > 0)
                    {
                        asset = _pendingQueue[0];
                        _pendingQueue.RemoveAt(0);
                    }
                }

                if (asset is null)
                    break;

                string key = ComputeCacheKey(asset);
                bool hitCache;
                lock (_cacheLock)
                {
                    hitCache = _cache.ContainsKey(key);
                }

                if (!hitCache)
                {
                    CharacterVisualFeature? feat;
                    try
                    {
                        feat = await CharacterFeatureExtractor.ExtractFromFileAsync(asset.AbsolutePath, ct).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch
                    {
                        feat = null;
                    }

                    if (ct.IsCancellationRequested)
                        break;

                    if (feat is null && !string.Equals(asset.Format, "WEBP", StringComparison.OrdinalIgnoreCase))
                    {
                        feat = CharacterVisualFeature.Empty();
                    }

                    if (feat is not null)
                    {
                        bool shouldPersist = false;
                        lock (_cacheLock)
                        {
                            _cache[key] = feat;
                            _cacheDirty = true;
                            _itemsSinceLastSave++;
                            if (_itemsSinceLastSave >= PersistEveryItems)
                            {
                                _itemsSinceLastSave = 0;
                                shouldPersist = true;
                            }
                        }

                        if (shouldPersist)
                            SaveCacheToDiskIfDirty();
                    }
                }

                lock (_runLock)
                {
                    if (_activeScanVersion == scanVersion)
                        _indexedCount = Math.Min(_totalCount, _indexedCount + 1);
                }

                EmitStatus(force: false, isDone: false);
            }
        }

        try
        {
            var tasks = new Task[workerCount];
            for (int i = 0; i < workerCount; i++)
                tasks[i] = Task.Run(WorkerLoop, ct);
            await Task.WhenAll(tasks).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch
        {
            // Non-fatal
        }

        if (!ct.IsCancellationRequested)
        {
            SaveCacheToDiskIfDirty();
            EmitStatus(force: true, isDone: true);
        }
    }

    private static void ReorderWithPriority(List<AssetItem> list, string? projectKey)
    {
        if (string.IsNullOrWhiteSpace(projectKey) || projectKey == "__root__")
            return;

        string? rootPrefix = null;
        if (projectKey.StartsWith("__root__|", StringComparison.Ordinal))
            rootPrefix = projectKey["__root__|".Length..];

        var prioritized = new List<AssetItem>(list.Count);
        var rest = new List<AssetItem>(list.Count);

        foreach (var item in list)
        {
            bool match = rootPrefix is not null
                ? string.Equals(item.LibraryRoot, rootPrefix, StringComparison.OrdinalIgnoreCase)
                : string.Equals(item.ProjectKey, projectKey, StringComparison.OrdinalIgnoreCase)
                  || string.Equals(item.ProjectName, projectKey, StringComparison.OrdinalIgnoreCase);

            if (match) prioritized.Add(item);
            else rest.Add(item);
        }

        if (prioritized.Count == 0 || rest.Count == 0)
            return;

        list.Clear();
        list.AddRange(prioritized);
        list.AddRange(rest);
    }

    private void LoadCacheFromDisk()
    {
        try
        {
            if (!File.Exists(_cacheFilePath))
                return;

            string json = File.ReadAllText(_cacheFilePath);
            var payload = JsonSerializer.Deserialize<VisualCachePayload>(json, CacheJsonOptions);
            if (payload is null || payload.Version != CacheSchemaVersion || payload.Entries is null)
                return;

            lock (_cacheLock)
            {
                foreach (var kv in payload.Entries)
                {
                    if (!string.IsNullOrWhiteSpace(kv.Key) && kv.Value is not null)
                        _cache[kv.Key] = kv.Value;
                }
            }
        }
        catch
        {
            // Corrupted cache is non-fatal
        }
    }

    public void SaveCacheToDiskIfDirty()
    {
        Dictionary<string, CharacterVisualFeature> snapshot;
        lock (_cacheLock)
        {
            if (!_cacheDirty)
                return;
            snapshot = new Dictionary<string, CharacterVisualFeature>(_cache, StringComparer.Ordinal);
            _cacheDirty = false;
        }

        try
        {
            string? dir = Path.GetDirectoryName(_cacheFilePath);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            var payload = new VisualCachePayload
            {
                Version = CacheSchemaVersion,
                Entries = snapshot
            };

            string tmp = _cacheFilePath + ".tmp";
            string json = JsonSerializer.Serialize(payload, CacheJsonOptions);
            File.WriteAllText(tmp, json);
            File.Move(tmp, _cacheFilePath, overwrite: true);
        }
        catch
        {
            lock (_cacheLock)
            {
                _cacheDirty = true;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;

        CancellationTokenSource? cts;
        Task? task;
        lock (_runLock)
        {
            cts = _runCts;
            task = _runTask;
            _runCts = null;
        }

        try { cts?.Cancel(); } catch { }
        try { task?.Wait(400); } catch { }
        cts?.Dispose();

        SaveCacheToDiskIfDirty();
    }

    private sealed class VisualCachePayload
    {
        public int Version { get; set; } = CacheSchemaVersion;
        public Dictionary<string, CharacterVisualFeature> Entries { get; set; } = new(StringComparer.Ordinal);
    }
}
