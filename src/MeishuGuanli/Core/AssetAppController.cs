using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace MeishuGuanli.Core;

public sealed class AssetAppController : IDisposable
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly object _stateLock = new();
    private readonly AssetScanner _scanner = new();
    private readonly FileWatcherService _watcher = new(debounceMs: 400);

    public AppSettingsStore SettingsStore { get; }
    public ThumbnailService Thumbnails { get; }
    public ColorIndexService ColorIndex { get; }
    public VisualIndexService VisualIndex { get; }
    public AppSettings Settings { get; private set; }
    public LibrarySnapshot CurrentSnapshot { get; private set; }

    public Func<string?>? FolderPickerCallback { get; set; }
    public Action<string>? CopyTextCallback { get; set; }
    public Action<Action>? StaInvoker { get; set; }

    public event Action<LibrarySnapshot>? SnapshotUpdated;
    public event Action<ColorIndexBatchUpdate>? ColorIndexUpdated;
    public event Action<VisualIndexStatus>? VisualIndexUpdated;

    public AssetAppController(string? customDataDir = null)
    {
        SettingsStore = new AppSettingsStore(customDataDir);
        Thumbnails = new ThumbnailService(SettingsStore.ThumbnailCacheDirectory);
        ColorIndex = new ColorIndexService(SettingsStore.ColorCacheFilePath);
        VisualIndex = new VisualIndexService(SettingsStore.VisualCacheFilePath);
        Settings = SettingsStore.Load();
        CurrentSnapshot = new LibrarySnapshot { RootPath = Settings.ActiveLibraryPath };

        _watcher.LibraryChanged += OnWatcherLibraryChanged;
        ColorIndex.BatchUpdated += OnColorIndexBatchUpdated;
        VisualIndex.StatusUpdated += OnVisualIndexStatusUpdated;
    }

    public LibrarySnapshot InitializeAndScan()
    {
        var snap = ScanActiveLibrary();
        RestartWatcher();
        return snap;
    }

    public LibrarySnapshot ScanActiveLibrary()
    {
        AppSettings s;
        lock (_stateLock)
        {
            s = Settings;
        }

        var roots = s.ActiveLibraries.Count > 0 ? s.ActiveLibraries : [s.ActiveLibraryPath];
        var snapshot = _scanner.ScanMany(roots, s.ShowHiddenDirectories, s.IgnoredDirectoryNames);
        ColorIndex.HydrateSnapshot(snapshot);
        lock (_stateLock)
        {
            CurrentSnapshot = snapshot;
        }
        ColorIndex.ScheduleIndexing(snapshot);
        VisualIndex.ScheduleIndexing(snapshot);
        return snapshot;
    }

    private void RestartWatcher()
    {
        AppSettings s;
        lock (_stateLock)
        {
            s = Settings;
        }
        var roots = s.ActiveLibraries.Count > 0 ? s.ActiveLibraries : [s.ActiveLibraryPath];
        _watcher.WatchMany(roots, s.ShowHiddenDirectories, s.IgnoredDirectoryNames);
    }

    private void OnWatcherLibraryChanged(string watchedRoot)
    {
        try
        {
            var snap = ScanActiveLibrary();
            SnapshotUpdated?.Invoke(snap);
        }
        catch
        {
            // Non-fatal
        }
    }

    private void OnColorIndexBatchUpdated(ColorIndexBatchUpdate update)
    {
        try
        {
            ColorIndexUpdated?.Invoke(update);
        }
        catch
        {
            // Non-fatal
        }
    }

    private void OnVisualIndexStatusUpdated(VisualIndexStatus status)
    {
        try
        {
            VisualIndexUpdated?.Invoke(status);
        }
        catch
        {
            // Non-fatal
        }
    }

    public byte[]? TryGetEmbeddedUiResource(string requestPath, out string contentType)
    {
        string clean = requestPath.TrimStart('/');
        if (string.IsNullOrEmpty(clean) || clean.Equals("ui", StringComparison.OrdinalIgnoreCase) || clean.Equals("ui/", StringComparison.OrdinalIgnoreCase))
            clean = "index.html";
        else if (clean.StartsWith("ui/", StringComparison.OrdinalIgnoreCase))
            clean = clean[3..];

        string resourceName = "MeishuGuanli.wwwroot." + clean.Replace('/', '.').Replace('\\', '.');
        var asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            contentType = "text/plain; charset=utf-8";
            return null;
        }

        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        contentType = ThumbnailService.GetMimeType(Path.GetExtension(clean));
        return ms.ToArray();
    }

    public async Task<(int StatusCode, byte[] Data, string ContentType)> HandleAssetRequestAsync(
        string path,
        string? assetId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(assetId))
            return (400, Encoding.UTF8.GetBytes("Missing asset id"), "text/plain; charset=utf-8");

        AssetItem? asset;
        lock (_stateLock)
        {
            CurrentSnapshot.AssetsById.TryGetValue(assetId, out asset);
        }

        if (asset is null || !File.Exists(asset.AbsolutePath))
            return (404, Encoding.UTF8.GetBytes("Asset not found"), "text/plain; charset=utf-8");

        bool isThumb = path.Contains("/thumb", StringComparison.OrdinalIgnoreCase);
        try
        {
            var (bytes, mime) = await Thumbnails.GetAssetOrThumbnailAsync(asset, isThumb, ct).ConfigureAwait(false);
            return (200, bytes, mime);
        }
        catch (Exception ex)
        {
            return (500, Encoding.UTF8.GetBytes(ex.Message), "text/plain; charset=utf-8");
        }
    }

    public async Task<string> HandleRpcJsonAsync(string requestJson)
    {
        string id = string.Empty;
        try
        {
            using var doc = JsonDocument.Parse(requestJson);
            var root = doc.RootElement;
            if (root.TryGetProperty("id", out var idEl))
                id = idEl.ValueKind == JsonValueKind.String ? (idEl.GetString() ?? string.Empty) : idEl.GetRawText();

            string method = root.GetProperty("method").GetString() ?? string.Empty;
            JsonElement args = root.TryGetProperty("params", out var pEl) ? pEl : default;

            object? result = await DispatchRpcAsync(method, args).ConfigureAwait(false);
            return JsonSerializer.Serialize(new { id, ok = true, result }, JsonOptions);
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new { id, ok = false, error = ex.Message }, JsonOptions);
        }
    }

    private async Task<object?> DispatchRpcAsync(string method, JsonElement args)
    {
        switch (method)
        {
            case "getState":
                lock (_stateLock)
                {
                    return new
                    {
                        settings = Settings,
                        snapshot = CurrentSnapshot,
                        colorIndexStatus = ColorIndex.GetStatus(),
                        visualIndexStatus = VisualIndex.GetStatus(),
                        dataDirectory = SettingsStore.DataDirectory,
                        isPortableMode = SettingsStore.IsPortableMode
                    };
                }

            case "refresh":
            {
                var snap = await Task.Run(ScanActiveLibrary).ConfigureAwait(false);
                return new { snapshot = snap };
            }

            case "switchLibrary":
            {
                string target = GetStringArg(args, "path");
                if (string.IsNullOrWhiteSpace(target))
                    throw new ArgumentException("目录路径不能为空");
                string normalized = target.Trim().TrimEnd('\\', '/');
                lock (_stateLock)
                {
                    if (!Settings.Libraries.Contains(normalized, StringComparer.OrdinalIgnoreCase))
                        Settings.Libraries.Add(normalized);
                    Settings.ActiveLibraries = [normalized];
                    Settings.ActiveLibraryPath = normalized;
                    SettingsStore.Save(Settings);
                }
                var snap = await Task.Run(ScanActiveLibrary).ConfigureAwait(false);
                RestartWatcher();
                return new { settings = Settings, snapshot = snap };
            }

            case "setActiveLibraries":
            {
                if (!args.TryGetProperty("paths", out var pathsEl) || pathsEl.ValueKind != JsonValueKind.Array)
                    throw new ArgumentException("缺少参数：paths");

                var nextActive = new List<string>();
                foreach (var item in pathsEl.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.String) continue;
                    string? raw = item.GetString();
                    if (string.IsNullOrWhiteSpace(raw)) continue;
                    string norm = raw.Trim().TrimEnd('\\', '/');
                    if (!nextActive.Contains(norm, StringComparer.OrdinalIgnoreCase))
                        nextActive.Add(norm);
                }

                if (nextActive.Count == 0)
                    throw new InvalidOperationException("至少选择一个显示目录");

                lock (_stateLock)
                {
                    foreach (var p in nextActive)
                    {
                        if (!Settings.Libraries.Contains(p, StringComparer.OrdinalIgnoreCase))
                            Settings.Libraries.Add(p);
                    }
                    Settings.ActiveLibraries = nextActive;
                    Settings.ActiveLibraryPath = nextActive[0];
                    SettingsStore.Save(Settings);
                }
                var snap = await Task.Run(ScanActiveLibrary).ConfigureAwait(false);
                RestartWatcher();
                return new { settings = Settings, snapshot = snap };
            }

            case "addLibrary":
            {
                string? chosen = GetOptionalStringArg(args, "path");
                if (string.IsNullOrWhiteSpace(chosen) && FolderPickerCallback is not null)
                {
                    chosen = InvokeOnSta(() => FolderPickerCallback());
                }
                if (string.IsNullOrWhiteSpace(chosen))
                    return new { cancelled = true };

                string normalized = chosen.Trim().TrimEnd('\\', '/');
                if (!Directory.Exists(normalized))
                    throw new DirectoryNotFoundException($"目录不存在：{normalized}");

                lock (_stateLock)
                {
                    if (!Settings.Libraries.Contains(normalized, StringComparer.OrdinalIgnoreCase))
                        Settings.Libraries.Add(normalized);
                    if (!Settings.ActiveLibraries.Contains(normalized, StringComparer.OrdinalIgnoreCase))
                        Settings.ActiveLibraries.Add(normalized);
                    Settings.ActiveLibraryPath = Settings.ActiveLibraries[0];
                    SettingsStore.Save(Settings);
                }
                var snap = await Task.Run(ScanActiveLibrary).ConfigureAwait(false);
                RestartWatcher();
                return new { cancelled = false, settings = Settings, snapshot = snap };
            }

            case "removeLibrary":
            {
                string target = GetStringArg(args, "path").Trim().TrimEnd('\\', '/');
                lock (_stateLock)
                {
                    if (Settings.Libraries.Count <= 1)
                        throw new InvalidOperationException("至少保留一个资产目录");
                    Settings.Libraries.RemoveAll(p => string.Equals(p, target, StringComparison.OrdinalIgnoreCase));
                    Settings.ActiveLibraries.RemoveAll(p => string.Equals(p, target, StringComparison.OrdinalIgnoreCase));
                    if (Settings.ActiveLibraries.Count == 0)
                        Settings.ActiveLibraries.Add(Settings.Libraries[0]);
                    Settings.ActiveLibraryPath = Settings.ActiveLibraries[0];
                    SettingsStore.Save(Settings);
                }
                var snap = await Task.Run(ScanActiveLibrary).ConfigureAwait(false);
                RestartWatcher();
                return new { settings = Settings, snapshot = snap };
            }

            case "setShowHidden":
            {
                bool show = args.TryGetProperty("show", out var shEl) && shEl.GetBoolean();
                lock (_stateLock)
                {
                    Settings.ShowHiddenDirectories = show;
                    SettingsStore.Save(Settings);
                }
                var snap = await Task.Run(ScanActiveLibrary).ConfigureAwait(false);
                RestartWatcher();
                return new { settings = Settings, snapshot = snap };
            }

            case "updateUiPrefs":
            {
                lock (_stateLock)
                {
                    if (args.TryGetProperty("previewPanelWidth", out var pw) && pw.TryGetInt32(out int pwVal))
                        Settings.PreviewPanelWidth = Math.Clamp(pwVal, 280, 900);
                    if (args.TryGetProperty("previewBackground", out var bg) && bg.ValueKind == JsonValueKind.String)
                        Settings.PreviewBackground = bg.GetString() ?? "deep-blue";
                    if (args.TryGetProperty("showPixelGrid", out var pg) && pg.ValueKind is JsonValueKind.True or JsonValueKind.False)
                        Settings.ShowPixelGrid = pg.GetBoolean();
                    if (args.TryGetProperty("physicalDprAlign", out var dpr) && dpr.ValueKind is JsonValueKind.True or JsonValueKind.False)
                        Settings.PhysicalDprAlign = dpr.GetBoolean();
                    SettingsStore.Save(Settings);
                }
                return new { ok = true };
            }

            case "locateFile":
            {
                string path = ResolvePathArg(args);
                var (ok, msg) = InvokeOnSta(() => ShellLauncher.LocateAndSelect(path));
                return new { ok, message = msg, path };
            }

            case "openFolder":
            {
                string path = ResolvePathArg(args);
                var (ok, msg) = ShellLauncher.OpenFolder(path);
                return new { ok, message = msg, path };
            }

            case "openDefault":
            {
                string path = ResolvePathArg(args);
                var (ok, msg) = ShellLauncher.OpenWithDefaultApp(path);
                return new { ok, message = msg, path };
            }

            case "openExternal":
            {
                string url = GetStringArg(args, "url");
                var (ok, msg) = ShellLauncher.OpenExternalUrl(url);
                return new { ok, message = msg };
            }

            case "copyText":
            {
                string text = GetStringArg(args, "text");
                if (CopyTextCallback is not null)
                    InvokeOnSta(() => { CopyTextCallback(text); return true; });
                return new { ok = true };
            }

            case "prioritizeColorIndex":
            {
                string? projectKey = GetOptionalStringArg(args, "projectKey");
                ColorIndex.PrioritizeProject(projectKey);
                VisualIndex.PrioritizeProject(projectKey);
                return new { ok = true };
            }

            case "getVisualIndexStatus":
            {
                return new { status = VisualIndex.GetStatus() };
            }

            case "findRelatedCharacters":
            {
                string assetId = GetStringArg(args, "assetId");
                string mode = RelatedCharacterMatcher.NormalizeMode(GetOptionalStringArg(args, "mode"));
                string scope = RelatedCharacterMatcher.NormalizeScope(GetOptionalStringArg(args, "scope"));
                int? thresholdPct = null;
                if (args.ValueKind == JsonValueKind.Object && args.TryGetProperty("threshold", out var thEl) && thEl.TryGetInt32(out int thVal))
                    thresholdPct = Math.Clamp(thVal, 20, 95);
                int limit = 300;
                if (args.ValueKind == JsonValueKind.Object && args.TryGetProperty("limit", out var limEl) && limEl.TryGetInt32(out int limVal))
                    limit = Math.Clamp(limVal, 10, 2000);

                LibrarySnapshot snap;
                AssetItem? source;
                lock (_stateLock)
                {
                    snap = CurrentSnapshot;
                    snap.AssetsById.TryGetValue(assetId, out source);
                }
                if (source is null)
                    throw new KeyNotFoundException("未找到源图片资产");

                // Ensure the source asset has visual features (and palette if missing) right away
                var srcFeat = await VisualIndex.GetOrExtractAsync(source).ConfigureAwait(false);
                if (source.Palette is null && !string.Equals(source.Format, "WEBP", StringComparison.OrdinalIgnoreCase))
                {
                    var extractedPal = await ColorPaletteExtractor.ExtractFromFileAsync(source.AbsolutePath).ConfigureAwait(false);
                    if (extractedPal is not null)
                        ColorIndex.SaveExternalPalettes(snap, [(source.Id, extractedPal)]);
                }

                // Prioritize source project for remaining background visual indexing
                VisualIndex.PrioritizeProject(source.ProjectKey);
                ColorIndex.PrioritizeProject(source.ProjectKey);

                var matches = await Task.Run(() =>
                    RelatedCharacterMatcher.FindRelated(
                        snap,
                        source,
                        srcFeat,
                        a => VisualIndex.TryGetCached(a),
                        mode,
                        scope,
                        thresholdPct,
                        limit)).ConfigureAwait(false);

                var vStatus = VisualIndex.GetStatus();
                return new RelatedCharacterResult
                {
                    SourceAssetId = source.Id,
                    Mode = mode,
                    Scope = scope,
                    ThresholdPct = thresholdPct ?? RelatedCharacterMatcher.GetDefaultThresholdPct(mode),
                    VisualIndexed = vStatus.Indexed,
                    VisualTotal = vStatus.Total,
                    IsVisualIndexing = vStatus.IsIndexing,
                    Matches = matches
                };
            }

            case "getColorIndexStatus":
            {
                bool includePalettes = args.ValueKind == JsonValueKind.Object
                    && args.TryGetProperty("includePalettes", out var incEl)
                    && incEl.ValueKind == JsonValueKind.True;
                var status = ColorIndex.GetStatus();
                if (!includePalettes)
                    return new { status };

                var palettes = new Dictionary<string, uint[]>(StringComparer.Ordinal);
                lock (_stateLock)
                {
                    foreach (var asset in CurrentSnapshot.Assets)
                    {
                        if (asset.Palette is not null)
                            palettes[asset.Id] = asset.Palette;
                    }
                }
                return new { status, palettes };
            }

            case "saveAssetPalettes":
            {
                if (args.ValueKind != JsonValueKind.Object ||
                    !args.TryGetProperty("items", out var itemsEl) ||
                    itemsEl.ValueKind != JsonValueKind.Array)
                {
                    throw new ArgumentException("缺少参数：items");
                }

                var parsed = new List<(string AssetId, uint[] Palette)>();
                foreach (var entry in itemsEl.EnumerateArray())
                {
                    if (entry.ValueKind != JsonValueKind.Object)
                        continue;
                    if (!entry.TryGetProperty("assetId", out var idEl) || idEl.ValueKind != JsonValueKind.String)
                        continue;
                    string assetId = idEl.GetString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(assetId))
                        continue;

                    var swatchList = new List<uint>(ColorPaletteExtractor.MaxSwatches);
                    if (entry.TryGetProperty("palette", out var palEl) && palEl.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var numEl in palEl.EnumerateArray())
                        {
                            if (numEl.ValueKind == JsonValueKind.Number && numEl.TryGetUInt32(out uint packed))
                                swatchList.Add(packed);
                        }
                    }

                    parsed.Add((assetId, swatchList.ToArray()));
                }

                LibrarySnapshot snap;
                lock (_stateLock)
                {
                    snap = CurrentSnapshot;
                }

                var status = ColorIndex.SaveExternalPalettes(snap, parsed);
                return new { ok = true, status };
            }

            default:
                throw new InvalidOperationException($"未知 RPC 方法：{method}");
        }
    }

    private string ResolvePathArg(JsonElement args)
    {
        string? assetId = GetOptionalStringArg(args, "assetId");
        if (!string.IsNullOrWhiteSpace(assetId))
        {
            lock (_stateLock)
            {
                if (CurrentSnapshot.AssetsById.TryGetValue(assetId, out var asset))
                    return asset.AbsolutePath;
            }
        }
        return GetStringArg(args, "path");
    }

    private static string GetStringArg(JsonElement args, string name)
    {
        if (args.ValueKind == JsonValueKind.Object && args.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String)
            return el.GetString() ?? string.Empty;
        throw new ArgumentException($"缺少参数：{name}");
    }

    private static string? GetOptionalStringArg(JsonElement args, string name)
    {
        if (args.ValueKind == JsonValueKind.Object && args.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String)
            return el.GetString();
        return null;
    }

    private T InvokeOnSta<T>(Func<T> func)
    {
        if (StaInvoker is null)
            return func();
        T result = default!;
        Exception? error = null;
        StaInvoker(() =>
        {
            try { result = func(); }
            catch (Exception ex) { error = ex; }
        });
        if (error is not null)
            throw error;
        return result;
    }

    public void SaveWindowBounds(double width, double height, double left, double top, bool maximized)
    {
        lock (_stateLock)
        {
            Settings.WindowWidth = width;
            Settings.WindowHeight = height;
            Settings.WindowLeft = left;
            Settings.WindowTop = top;
            Settings.WindowMaximized = maximized;
            SettingsStore.Save(Settings);
        }
    }

    public void Dispose()
    {
        _watcher.LibraryChanged -= OnWatcherLibraryChanged;
        _watcher.Dispose();
        ColorIndex.BatchUpdated -= OnColorIndexBatchUpdated;
        ColorIndex.Dispose();
        VisualIndex.StatusUpdated -= OnVisualIndexStatusUpdated;
        VisualIndex.Dispose();
    }
}
