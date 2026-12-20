using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MeishuGuanli.Core;

public sealed class ColorIndexStatus
{
    public int Indexed { get; set; }
    public int Total { get; set; }
    public bool IsIndexing { get; set; }
    public long ScanVersion { get; set; }
}

public sealed class ColorIndexBatchUpdate
{
    public long ScanVersion { get; set; }
    public int Indexed { get; set; }
    public int Total { get; set; }
    public bool IsIndexing { get; set; }
    public Dictionary<string, uint[]> Palettes { get; set; } = new(StringComparer.Ordinal);
}

public sealed class ColorIndexService : IDisposable
{
    private const int CacheSchemaVersion = 1;
    private const int BatchEmitSize = 28;
    private const int PersistEveryItems = 120;

    private static readonly JsonSerializerOptions CacheJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private readonly string _cacheFilePath;
    private readonly object _cacheLock = new();
    private readonly Dictionary<string, uint[]> _cache = new(StringComparer.Ordinal);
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

    public event Action<ColorIndexBatchUpdate>? BatchUpdated;

    public ColorIndexService(string cacheFilePath)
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
        string raw = $"{absolutePath.ToLowerInvariant()}|{lastWriteTicks}|{fileSize}|v{CacheSchemaVersion}";
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash)[..24].ToLowerInvariant();
    }

    public ColorIndexStatus GetStatus()
    {
        lock (_runLock)
        {
            return new ColorIndexStatus
            {
                Indexed = _indexedCount,
                Total = _totalCount,
                IsIndexing = _isIndexing,
                ScanVersion = _activeScanVersion
            };
        }
    }

    public ColorIndexStatus HydrateSnapshot(LibrarySnapshot snapshot)
    {
        int indexed = 0;
        lock (_cacheLock)
        {
            foreach (var asset in snapshot.Assets)
            {
                string key = ComputeCacheKey(asset);
                if (_cache.TryGetValue(key, out var palette))
                {
                    asset.Palette = palette;
                    indexed++;
                }
            }
        }

        int total = snapshot.Assets.Count;
        lock (_runLock)
        {
            _activeScanVersion = snapshot.ScanVersion;
            _indexedCount = indexed;
            _totalCount = total;
            _isIndexing = indexed < total;
            return new ColorIndexStatus
            {
                Indexed = _indexedCount,
                Total = _totalCount,
                IsIndexing = _isIndexing,
                ScanVersion = _activeScanVersion
            };
        }
    }

    public void ScheduleIndexing(LibrarySnapshot snapshot, string? priorityProjectKey = null)
    {
        if (_disposed)
            return;

        CancellationTokenSource nextCts;
        List<AssetItem> uncached = [];

        foreach (var asset in snapshot.Assets)
        {
            if (asset.Palette is null)
                uncached.Add(asset);
        }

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
        _runTask = Task.Run(() => RunIndexingWorkersAsync(scanVersion, nextCts.Token));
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

    public ColorIndexStatus SaveExternalPalettes(
        LibrarySnapshot snapshot,
        IEnumerable<(string AssetId, uint[] Palette)> items)
    {
        var changed = new Dictionary<string, uint[]>(StringComparer.Ordinal);
        int newlyIndexed = 0;

        foreach (var (assetId, rawPalette) in items)
        {
            if (string.IsNullOrWhiteSpace(assetId))
                continue;
            if (!snapshot.AssetsById.TryGetValue(assetId, out var asset))
                continue;

            uint[] sanitized = SanitizePalette(rawPalette);
            bool wasUnindexed = asset.Palette is null;
            asset.Palette = sanitized;
            changed[asset.Id] = sanitized;
            if (wasUnindexed)
                newlyIndexed++;

            string key = ComputeCacheKey(asset);
            lock (_cacheLock)
            {
                _cache[key] = sanitized;
                _cacheDirty = true;
            }
        }

        ColorIndexStatus status;
        lock (_runLock)
        {
            if (snapshot.ScanVersion == _activeScanVersion && newlyIndexed > 0)
            {
                _indexedCount = Math.Min(_totalCount, _indexedCount + newlyIndexed);
            }
            status = new ColorIndexStatus
            {
                Indexed = _indexedCount,
                Total = _totalCount,
                IsIndexing = _isIndexing,
                ScanVersion = _activeScanVersion
            };
        }

        if (changed.Count > 0)
        {
            SaveCacheToDiskIfDirty();
            BatchUpdated?.Invoke(new ColorIndexBatchUpdate
            {
                ScanVersion = status.ScanVersion,
                Indexed = status.Indexed,
                Total = status.Total,
                IsIndexing = status.IsIndexing,
                Palettes = changed
            });
        }

        return status;
    }

    private async Task RunIndexingWorkersAsync(long scanVersion, CancellationToken ct)
    {
        int workerCount = Math.Clamp(Environment.ProcessorCount / 2, 1, 3);
        var batchLock = new object();
        var pendingEmit = new Dictionary<string, uint[]>(StringComparer.Ordinal);
        long lastEmitTick = Environment.TickCount64;

        void EmitBatch(bool force, bool isDone)
        {
            Dictionary<string, uint[]>? toEmit = null;
            lock (batchLock)
            {
                long now = Environment.TickCount64;
                if (!force && pendingEmit.Count < BatchEmitSize && (now - lastEmitTick) < 350)
                    return;

                if (pendingEmit.Count > 0 || isDone)
                {
                    toEmit = new Dictionary<string, uint[]>(pendingEmit, StringComparer.Ordinal);
                    pendingEmit.Clear();
                    lastEmitTick = now;
                }
            }

            if (toEmit is null)
                return;

            int indexed, total;
            bool stillIndexing;
            lock (_runLock)
            {
                if (_activeScanVersion != scanVersion)
                    return;
                if (isDone)
                    _isIndexing = false;
                indexed = _indexedCount;
                total = _totalCount;
                stillIndexing = _isIndexing;
            }

            BatchUpdated?.Invoke(new ColorIndexBatchUpdate
            {
                ScanVersion = scanVersion,
                Indexed = indexed,
                Total = total,
                IsIndexing = stillIndexing,
                Palettes = toEmit
            });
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

                string cacheKey = ComputeCacheKey(asset);
                uint[]? palette = null;
                bool hitCache = false;
                lock (_cacheLock)
                {
                    if (_cache.TryGetValue(cacheKey, out var cached))
                    {
                        palette = cached;
                        hitCache = true;
                    }
                }

                if (!hitCache)
                {
                    try
                    {
                        palette = await ColorPaletteExtractor.ExtractFromFileAsync(asset.AbsolutePath, ct).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch
                    {
                        palette = null;
                    }
                }

                if (ct.IsCancellationRequested)
                    break;

                if (palette is not null)
                {
                    asset.Palette = palette;
                    if (!hitCache)
                    {
                        bool shouldPersist = false;
                        lock (_cacheLock)
                        {
                            _cache[cacheKey] = palette;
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

                    lock (_runLock)
                    {
                        if (_activeScanVersion == scanVersion)
                            _indexedCount = Math.Min(_totalCount, _indexedCount + 1);
                    }

                    lock (batchLock)
                    {
                        pendingEmit[asset.Id] = palette;
                    }

                    EmitBatch(force: false, isDone: false);
                }
                else
                {
                    // If WIC couldn't decode a non-WebP file, mark empty to avoid endless retry;
                    // for WebP, leave null so the WebView2 frontend canvas fallback can extract it.
                    if (!string.Equals(asset.Format, "WEBP", StringComparison.OrdinalIgnoreCase))
                    {
                        uint[] empty = [];
                        asset.Palette = empty;
                        lock (_cacheLock)
                        {
                            _cache[cacheKey] = empty;
                            _cacheDirty = true;
                        }
                        lock (_runLock)
                        {
                            if (_activeScanVersion == scanVersion)
                                _indexedCount = Math.Min(_totalCount, _indexedCount + 1);
                        }
                        lock (batchLock)
                        {
                            pendingEmit[asset.Id] = empty;
                        }
                        EmitBatch(force: false, isDone: false);
                    }
                }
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
            // Non-fatal background indexing error
        }

        if (!ct.IsCancellationRequested)
        {
            SaveCacheToDiskIfDirty();
            EmitBatch(force: true, isDone: true);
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

            if (match)
                prioritized.Add(item);
            else
                rest.Add(item);
        }

        if (prioritized.Count == 0 || rest.Count == 0)
            return;

        list.Clear();
        list.AddRange(prioritized);
        list.AddRange(rest);
    }

    private static uint[] SanitizePalette(uint[]? raw)
    {
        if (raw is null || raw.Length == 0)
            return [];

        int count = Math.Min(ColorPaletteExtractor.MaxSwatches, raw.Length);
        var clean = new uint[count];
        for (int i = 0; i < count; i++)
        {
            var (r, g, b, w) = ColorPaletteExtractor.UnpackSwatch(raw[i]);
            byte clampedW = (byte)Math.Clamp((int)w, 1, 100);
            clean[i] = ColorPaletteExtractor.PackSwatch(r, g, b, clampedW);
        }
        return clean;
    }

    private void LoadCacheFromDisk()
    {
        try
        {
            if (!File.Exists(_cacheFilePath))
                return;

            string json = File.ReadAllText(_cacheFilePath);
            var payload = JsonSerializer.Deserialize<ColorCachePayload>(json, CacheJsonOptions);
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
            // Corrupted cache is non-fatal; rebuild automatically
        }
    }

    public void SaveCacheToDiskIfDirty()
    {
        Dictionary<string, uint[]> snapshot;
        lock (_cacheLock)
        {
            if (!_cacheDirty)
                return;
            snapshot = new Dictionary<string, uint[]>(_cache, StringComparer.Ordinal);
            _cacheDirty = false;
        }

        try
        {
            string? dir = Path.GetDirectoryName(_cacheFilePath);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            var payload = new ColorCachePayload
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

    private sealed class ColorCachePayload
    {
        public int Version { get; set; } = CacheSchemaVersion;
        public Dictionary<string, uint[]> Entries { get; set; } = new(StringComparer.Ordinal);
    }
}
