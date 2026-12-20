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
    public AppSettings Settings { get; private set; }
    public LibrarySnapshot CurrentSnapshot { get; private set; }

    public Func<string?>? FolderPickerCallback { get; set; }
    public Action<string>? CopyTextCallback { get; set; }
    public Action<Action>? StaInvoker { get; set; }

    public event Action<LibrarySnapshot>? SnapshotUpdated;
    public event Action<ColorIndexBatchUpdate>? ColorIndexUpdated;

    public AssetAppController(string? customDataDir = null)
    {
        SettingsStore = new AppSettingsStore(customDataDir);
        Thumbnails = new ThumbnailService(SettingsStore.ThumbnailCacheDirectory);
        ColorIndex = new ColorIndexService(SettingsStore.ColorCacheFilePath);
        Settings = SettingsStore.Load();
        CurrentSnapshot = new LibrarySnapshot { RootPath = Settings.ActiveLibraryPath };

        _watcher.LibraryChanged += OnWatcherLibraryChanged;
        ColorIndex.BatchUpdated += OnColorIndexBatchUpdated;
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

            case "getDocument":
            {
                string targetKey = GetStringArg(args, "targetKey");
                return await Task.Run(() => RenderDocumentForTarget(targetKey)).ConfigureAwait(false);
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
                return new { ok = true };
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

    private RenderedDocumentResult RenderDocumentForTarget(string targetKey)
    {
        LibrarySnapshot snap;
        lock (_stateLock)
        {
            snap = CurrentSnapshot;
        }

        if (string.Equals(targetKey, "__root__", StringComparison.Ordinal))
        {
            if (snap.Libraries.Count <= 1)
            {
                if (snap.HasRootDoc && snap.RootDocPath is not null)
                    return MarkdownService.RenderDocument(snap.RootDocPath, "__root__", isRootDoc: true, snap, projectName: null);
                return new RenderedDocumentResult { TargetKey = "__root__", HasDoc = false };
            }

            // Combined multi-root view: render each root library's section separated cleanly
            var documentedLibs = snap.Libraries.Where(l => l.HasRootDoc && l.RootDocPath is not null).ToList();
            if (documentedLibs.Count == 0)
                return new RenderedDocumentResult { TargetKey = "__root__", HasDoc = false };

            var sb = new StringBuilder();
            int resolved = 0, broken = 0, embedded = 0;
            RenderedDocumentResult? firstDoc = null;

            foreach (var lib in snap.Libraries)
            {
                string safeName = System.Net.WebUtility.HtmlEncode(lib.Name);
                string safeRoot = System.Net.WebUtility.HtmlEncode(lib.RootPath);
                string rootKey = System.Net.WebUtility.HtmlEncode($"__root__|{lib.RootPath}");

                sb.AppendLine($"<section class=\"multi-root-doc-section\">");
                sb.AppendLine($"<div class=\"multi-root-doc-header\">");
                sb.AppendLine($"  <div class=\"multi-root-doc-title\"><strong>{safeName}</strong><span class=\"mono\">{safeRoot}</span></div>");
                sb.AppendLine($"  <div class=\"multi-root-doc-actions\">");
                sb.AppendLine($"    <span class=\"meta-pill tabular\">{lib.ImageCount} 张</span>");
                if (lib.HasRootDoc && lib.RootDocPath is not null)
                {
                    string safeDocPath = System.Net.WebUtility.HtmlEncode(lib.RootDocPath);
                    sb.AppendLine($"    <button type=\"button\" class=\"mini-btn\" data-action=\"locate-file\" data-abs-path=\"{safeDocPath}\">定位说明</button>");
                }
                sb.AppendLine($"    <button type=\"button\" class=\"mini-btn\" data-action=\"open-folder\" data-abs-path=\"{safeRoot}\">打开目录</button>");
                sb.AppendLine($"  </div>");
                sb.AppendLine($"</div>");

                if (lib.HasRootDoc && lib.RootDocPath is not null)
                {
                    var doc = MarkdownService.RenderDocument(lib.RootDocPath, $"__root__|{lib.RootPath}", isRootDoc: true, snap, projectName: null);
                    firstDoc ??= doc;
                    resolved += doc.ResolvedLinkCount;
                    broken += doc.BrokenLinkCount;
                    embedded += doc.EmbeddedImageCount;
                    sb.AppendLine(doc.Html);
                }
                else
                {
                    sb.AppendLine($"<p class=\"multi-root-nodoc\">该根目录暂无 图片说明.md（已自动扫描 {lib.ProjectCount} 个项目、{lib.ImageCount} 张图片）。</p>");
                }

                sb.AppendLine("</section>");
            }

            return new RenderedDocumentResult
            {
                TargetKey = "__root__",
                HasDoc = true,
                DocPath = null,
                DocFileName = $"联合总索引 ({snap.Libraries.Count} 个目录)",
                EncodingName = firstDoc?.EncodingName ?? "UTF-8",
                Html = sb.ToString(),
                ResolvedLinkCount = resolved,
                BrokenLinkCount = broken,
                EmbeddedImageCount = embedded
            };
        }

        const string rootPrefix = "__root__|";
        if (targetKey.StartsWith(rootPrefix, StringComparison.Ordinal))
        {
            string rootPath = targetKey[rootPrefix.Length..];
            var lib = snap.Libraries.FirstOrDefault(l => string.Equals(l.RootPath, rootPath, StringComparison.OrdinalIgnoreCase));
            if (lib is null || !lib.HasRootDoc || lib.RootDocPath is null)
                return new RenderedDocumentResult { TargetKey = targetKey, HasDoc = false };

            return MarkdownService.RenderDocument(lib.RootDocPath, targetKey, isRootDoc: true, snap, projectName: null);
        }

        var proj = snap.Projects.FirstOrDefault(p => string.Equals(p.Key, targetKey, StringComparison.OrdinalIgnoreCase))
                   ?? snap.Projects.FirstOrDefault(p => string.Equals(p.Name, targetKey, StringComparison.OrdinalIgnoreCase));
        if (proj is null || !proj.HasDoc || proj.DocPath is null)
            return new RenderedDocumentResult { TargetKey = targetKey, HasDoc = false };

        return MarkdownService.RenderDocument(proj.DocPath, proj.Key, isRootDoc: false, snap, proj.Name);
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
    }
}
