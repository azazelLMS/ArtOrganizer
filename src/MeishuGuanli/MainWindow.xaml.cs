using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MeishuGuanli.Core;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;

namespace MeishuGuanli;

public partial class MainWindow : Window
{
    private const string VirtualOrigin = "https://app.local/";

    private const int WM_GETMINMAXINFO = 0x0024;
    private const int WM_NCLBUTTONDOWN = 0x00A1;

    private const int HTCAPTION = 2;
    private const int HTLEFT = 10;
    private const int HTRIGHT = 11;
    private const int HTTOP = 12;
    private const int HTTOPLEFT = 13;
    private const int HTTOPRIGHT = 14;
    private const int HTBOTTOM = 15;
    private const int HTBOTTOMLEFT = 16;
    private const int HTBOTTOMRIGHT = 17;

    private const uint MONITOR_DEFAULTTONEAREST = 0x00000002;

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWA_BORDER_COLOR = 34;

    private const int DWMWCP_DONOTROUND = 1;
    private const int DWMWCP_ROUND = 2;

    // COLORREF (0x00BBGGRR) for subtle dark graphite border #262930
    private const int DarkGraphiteBorderColorRef = 0x00302926;

    private readonly AssetAppController _controller;
    private CoreWebView2Environment? _webViewEnv;
    private FallbackHttpServer? _fallbackServer;
    private HwndSource? _hwndSource;
    private bool _isDisposed;

    public MainWindow()
    {
        InitializeComponent();

        _controller = new AssetAppController();
        _controller.StaInvoker = action =>
        {
            if (Dispatcher.CheckAccess())
                action();
            else
                Dispatcher.Invoke(action);
        };
        _controller.CopyTextCallback = text =>
        {
            try { Clipboard.SetText(text); } catch { }
        };
        _controller.FolderPickerCallback = () =>
        {
            var dlg = new OpenFolderDialog
            {
                Title = "选择美术资产库根目录",
                Multiselect = false
            };
            if (Directory.Exists(_controller.Settings.ActiveLibraryPath))
                dlg.InitialDirectory = _controller.Settings.ActiveLibraryPath;

            return dlg.ShowDialog(this) == true ? dlg.FolderName : null;
        };

        ApplySavedWindowBounds(_controller.Settings);

        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
        StateChanged += MainWindow_StateChanged;
        PreviewKeyDown += MainWindow_PreviewKeyDown;
        _controller.SnapshotUpdated += OnControllerSnapshotUpdated;
        _controller.ColorIndexUpdated += OnControllerColorIndexUpdated;
        _controller.VisualIndexUpdated += OnControllerVisualIndexUpdated;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        IntPtr hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero)
            return;

        _hwndSource = HwndSource.FromHwnd(hwnd);
        _hwndSource?.AddHook(WndProc);

        ApplyWin11DwmAttributes(hwnd);
    }

    private void ApplyWin11DwmAttributes(IntPtr hwnd)
    {
        try
        {
            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            {
                int darkMode = 1;
                _ = DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));
            }
        }
        catch { }

        try
        {
            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
            {
                int cornerPref = WindowState == WindowState.Maximized ? DWMWCP_DONOTROUND : DWMWCP_ROUND;
                _ = DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPref, sizeof(int));

                int borderColor = DarkGraphiteBorderColorRef;
                _ = DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
            }
        }
        catch { }
    }

    private void UpdateWindowCornerPreference()
    {
        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
                return;

            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero)
                return;

            int cornerPref = WindowState == WindowState.Maximized ? DWMWCP_DONOTROUND : DWMWCP_ROUND;
            _ = DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPref, sizeof(int));
        }
        catch { }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_GETMINMAXINFO)
        {
            HandleGetMinMaxInfo(hwnd, lParam);
            handled = true;
            return IntPtr.Zero;
        }
        return IntPtr.Zero;
    }

    private void HandleGetMinMaxInfo(IntPtr hwnd, IntPtr lParam)
    {
        IntPtr monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
        if (monitor == IntPtr.Zero)
            return;

        var monitorInfo = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
        if (!GetMonitorInfo(monitor, ref monitorInfo))
            return;

        RECT work = monitorInfo.rcWork;
        RECT area = monitorInfo.rcMonitor;

        var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);
        mmi.ptMaxPosition.X = work.Left - area.Left;
        mmi.ptMaxPosition.Y = work.Top - area.Top;
        mmi.ptMaxSize.X = work.Right - work.Left;
        mmi.ptMaxSize.Y = work.Bottom - work.Top;

        var dpi = VisualTreeHelper.GetDpi(this);
        if (MinWidth > 0)
            mmi.ptMinTrackSize.X = (int)Math.Ceiling(MinWidth * dpi.DpiScaleX);
        if (MinHeight > 0)
            mmi.ptMinTrackSize.Y = (int)Math.Ceiling(MinHeight * dpi.DpiScaleY);

        Marshal.StructureToPtr(mmi, lParam, true);
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        UpdateWindowCornerPreference();
        NotifyWindowStateChanged();
    }

    private void NotifyWindowStateChanged()
    {
        if (_isDisposed || WebView.CoreWebView2 is null)
            return;

        string payload = JsonSerializer.Serialize(new
        {
            @event = "windowStateChanged",
            isMaximized = WindowState == WindowState.Maximized
        }, AssetAppController.JsonOptions);

        try
        {
            WebView.CoreWebView2.PostWebMessageAsJson(payload);
        }
        catch { }
    }

    private void StartNativeWindowHitAction(int hitTest)
    {
        IntPtr hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero)
            return;

        try
        {
            ReleaseCapture();
            SendMessage(hwnd, WM_NCLBUTTONDOWN, (IntPtr)hitTest, IntPtr.Zero);
        }
        catch { }
    }

    private void ApplySavedWindowBounds(AppSettings s)
    {
        Width = s.WindowWidth;
        Height = s.WindowHeight;
        if (s.WindowLeft.HasValue && s.WindowTop.HasValue)
        {
            double virtualLeft = SystemParameters.VirtualScreenLeft;
            double virtualTop = SystemParameters.VirtualScreenTop;
            double virtualRight = virtualLeft + SystemParameters.VirtualScreenWidth;
            double virtualBottom = virtualTop + SystemParameters.VirtualScreenHeight;
            if (s.WindowLeft.Value >= virtualLeft - 100 && s.WindowLeft.Value < virtualRight - 100 &&
                s.WindowTop.Value >= virtualTop - 50 && s.WindowTop.Value < virtualBottom - 100)
            {
                WindowStartupLocation = WindowStartupLocation.Manual;
                Left = s.WindowLeft.Value;
                Top = s.WindowTop.Value;
            }
        }
        if (s.WindowMaximized)
            WindowState = WindowState.Maximized;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            LoadingStatusText.Text = "正在扫描资产目录...";
            await Task.Run(() => _controller.InitializeAndScan());

            LoadingStatusText.Text = "正在初始化 WebView2 渲染内核...";
            bool webViewReady = await TryInitializeWebView2Async();
            if (!webViewReady)
            {
                ActivateFallbackBrowserMode("未检测到 WebView2 Runtime 或初始化失败，已自动降级为本地浏览器离线模式。");
            }
        }
        catch (Exception ex)
        {
            ActivateFallbackBrowserMode($"WebView2 初始化异常（{ex.Message}），已自动降级为本地浏览器离线模式。");
        }
    }

    private async Task<bool> TryInitializeWebView2Async()
    {
        try
        {
            string version = CoreWebView2Environment.GetAvailableBrowserVersionString();
            if (string.IsNullOrWhiteSpace(version))
                return false;
        }
        catch
        {
            return false;
        }

        var options = new CoreWebView2EnvironmentOptions();
        _webViewEnv = await CoreWebView2Environment.CreateAsync(
            browserExecutableFolder: null,
            userDataFolder: _controller.SettingsStore.WebView2UserDataFolder,
            options: options);

        await WebView.EnsureCoreWebView2Async(_webViewEnv);

        var core = WebView.CoreWebView2;
        core.Settings.AreDevToolsEnabled = true;
        core.Settings.IsStatusBarEnabled = false;
        core.Settings.AreDefaultContextMenusEnabled = false;
        core.Settings.IsZoomControlEnabled = false;
        core.Settings.AreBrowserAcceleratorKeysEnabled = true;

        core.AddWebResourceRequestedFilter(VirtualOrigin + "*", CoreWebView2WebResourceContext.All);
        core.WebResourceRequested += CoreWebView2_WebResourceRequested;
        core.WebMessageReceived += CoreWebView2_WebMessageReceived;
        core.NavigationStarting += CoreWebView2_NavigationStarting;
        core.NewWindowRequested += CoreWebView2_NewWindowRequested;

        core.NavigationCompleted += (_, _) =>
        {
            LoadingOverlay.Visibility = Visibility.Collapsed;
            WebView.Visibility = Visibility.Visible;
            NotifyWindowStateChanged();
        };

        core.Navigate(VirtualOrigin + "index.html");
        return true;
    }

    private void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Uri))
            return;

        if (!e.Uri.StartsWith(VirtualOrigin, StringComparison.OrdinalIgnoreCase))
        {
            e.Cancel = true;
            if (e.Uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                e.Uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                ShellLauncher.OpenExternalUrl(e.Uri);
            }
        }
    }

    private void CoreWebView2_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        e.Handled = true;
        if (!string.IsNullOrEmpty(e.Uri) &&
            (e.Uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
             e.Uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
        {
            ShellLauncher.OpenExternalUrl(e.Uri);
        }
    }

    private void CoreWebView2_WebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
    {
        if (_webViewEnv is null || !Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out var uri))
            return;

        string path = uri.AbsolutePath;

        // Serve /asset/* asynchronously off UI thread with deferral so 600+ images never stall UI
        if (path.StartsWith("/asset/", StringComparison.OrdinalIgnoreCase))
        {
            string? assetId = ExtractQueryParam(uri.Query, "id");
            var deferral = e.GetDeferral();
            _ = Task.Run(async () =>
            {
                try
                {
                    var (status, data, mime) = await _controller.HandleAssetRequestAsync(path, assetId);
                    await Dispatcher.InvokeAsync(() =>
                    {
                        try
                        {
                            if (!_isDisposed && _webViewEnv is not null)
                            {
                                string reason = status == 200 ? "OK" : status == 404 ? "Not Found" : "Error";
                                string headers = $"Content-Type: {mime}\r\nCache-Control: private, max-age=3600\r\nAccess-Control-Allow-Origin: https://app.local";
                                e.Response = _webViewEnv.CreateWebResourceResponse(
                                    new MemoryStream(data, writable: false),
                                    status,
                                    reason,
                                    headers);
                            }
                        }
                        finally
                        {
                            deferral.Complete();
                        }
                    });
                }
                catch
                {
                    await Dispatcher.InvokeAsync(() => deferral.Complete());
                }
            });
            return;
        }

        // Serve embedded UI files synchronously (in-memory assembly manifest resources)
        var uiBytes = _controller.TryGetEmbeddedUiResource(path, out string contentType);
        if (uiBytes is not null)
        {
            string headers = $"Content-Type: {contentType}\r\nCache-Control: no-cache";
            e.Response = _webViewEnv.CreateWebResourceResponse(
                new MemoryStream(uiBytes, writable: false),
                200,
                "OK",
                headers);
        }
        else
        {
            e.Response = _webViewEnv.CreateWebResourceResponse(
                new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Not Found"), writable: false),
                404,
                "Not Found",
                "Content-Type: text/plain; charset=utf-8");
        }
    }

    private void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        string rawJson = e.WebMessageAsJson;
        if (string.IsNullOrWhiteSpace(rawJson))
            return;

        if (TryHandleWindowRpc(rawJson))
            return;

        _ = Task.Run(async () =>
        {
            string replyJson = await _controller.HandleRpcJsonAsync(rawJson);
            await Dispatcher.InvokeAsync(() =>
            {
                if (!_isDisposed && WebView.CoreWebView2 is not null)
                {
                    WebView.CoreWebView2.PostWebMessageAsJson(replyJson);
                }
            });
        });
    }

    private bool TryHandleWindowRpc(string rawJson)
    {
        string id = string.Empty;
        string method;
        string? resizeEdge = null;
        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            var root = doc.RootElement;
            if (root.TryGetProperty("id", out var idEl))
                id = idEl.ValueKind == JsonValueKind.String ? (idEl.GetString() ?? string.Empty) : idEl.GetRawText();

            if (!root.TryGetProperty("method", out var methodEl) || methodEl.ValueKind != JsonValueKind.String)
                return false;

            method = methodEl.GetString() ?? string.Empty;
            if (method == "windowResize" &&
                root.TryGetProperty("params", out var paramsEl) &&
                paramsEl.ValueKind == JsonValueKind.Object &&
                paramsEl.TryGetProperty("edge", out var edgeEl) &&
                edgeEl.ValueKind == JsonValueKind.String)
            {
                resizeEdge = edgeEl.GetString();
            }
        }
        catch
        {
            return false;
        }

        switch (method)
        {
            case "windowDrag":
                PostRpcResult(id, new { ok = true });
                StartNativeWindowHitAction(HTCAPTION);
                return true;

            case "windowResize":
            {
                int ht = resizeEdge switch
                {
                    "left" => HTLEFT,
                    "right" => HTRIGHT,
                    "top" => HTTOP,
                    "top-left" => HTTOPLEFT,
                    "top-right" => HTTOPRIGHT,
                    "bottom" => HTBOTTOM,
                    "bottom-left" => HTBOTTOMLEFT,
                    "bottom-right" => HTBOTTOMRIGHT,
                    _ => 0
                };
                PostRpcResult(id, new { ok = ht != 0 });
                if (ht != 0 && WindowState == WindowState.Normal)
                    StartNativeWindowHitAction(ht);
                return true;
            }

            case "windowMinimize":
                WindowState = WindowState.Minimized;
                PostRpcResult(id, new { isMaximized = false });
                return true;

            case "windowToggleMaximize":
                WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
                PostRpcResult(id, new { isMaximized = WindowState == WindowState.Maximized });
                return true;

            case "windowClose":
                PostRpcResult(id, new { closing = true });
                Dispatcher.BeginInvoke(Close);
                return true;

            case "getWindowState":
                PostRpcResult(id, new { isMaximized = WindowState == WindowState.Maximized });
                return true;

            default:
                return false;
        }
    }

    private void PostRpcResult(string id, object result)
    {
        if (_isDisposed || WebView.CoreWebView2 is null)
            return;

        string replyJson = JsonSerializer.Serialize(new { id, ok = true, result }, AssetAppController.JsonOptions);
        try
        {
            WebView.CoreWebView2.PostWebMessageAsJson(replyJson);
        }
        catch { }
    }

    private void OnControllerSnapshotUpdated(LibrarySnapshot snapshot)
    {
        string payload = JsonSerializer.Serialize(new
        {
            @event = "libraryUpdated",
            snapshot
        }, AssetAppController.JsonOptions);

        Dispatcher.InvokeAsync(() =>
        {
            if (!_isDisposed && WebView.CoreWebView2 is not null)
            {
                WebView.CoreWebView2.PostWebMessageAsJson(payload);
            }
        });
    }

    private void OnControllerColorIndexUpdated(ColorIndexBatchUpdate update)
    {
        string payload = JsonSerializer.Serialize(new
        {
            @event = "colorIndexUpdated",
            scanVersion = update.ScanVersion,
            indexed = update.Indexed,
            total = update.Total,
            isIndexing = update.IsIndexing,
            palettes = update.Palettes
        }, AssetAppController.JsonOptions);

        Dispatcher.InvokeAsync(() =>
        {
            if (!_isDisposed && WebView.CoreWebView2 is not null)
            {
                WebView.CoreWebView2.PostWebMessageAsJson(payload);
            }
        });
    }

    private void OnControllerVisualIndexUpdated(VisualIndexStatus status)
    {
        string payload = JsonSerializer.Serialize(new
        {
            @event = "visualIndexUpdated",
            scanVersion = status.ScanVersion,
            indexed = status.Indexed,
            total = status.Total,
            isIndexing = status.IsIndexing
        }, AssetAppController.JsonOptions);

        Dispatcher.InvokeAsync(() =>
        {
            if (!_isDisposed && WebView.CoreWebView2 is not null)
            {
                WebView.CoreWebView2.PostWebMessageAsJson(payload);
            }
        });
    }

    private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5)
        {
            e.Handled = true;
            _ = Task.Run(() =>
            {
                var snap = _controller.ScanActiveLibrary();
                OnControllerSnapshotUpdated(snap);
            });
        }
    }

    private void ActivateFallbackBrowserMode(string detail)
    {
        if (_fallbackServer is null)
        {
            _fallbackServer = new FallbackHttpServer(_controller);
            _fallbackServer.Start();
        }

        LoadingOverlay.Visibility = Visibility.Collapsed;
        WebView.Visibility = Visibility.Collapsed;
        FallbackPanel.Visibility = Visibility.Visible;
        FallbackDetailText.Text = detail;
        FallbackUrlText.Text = _fallbackServer.LaunchUrl;
    }

    private void OpenFallbackBrowserButton_Click(object sender, RoutedEventArgs e)
    {
        if (_fallbackServer is not null)
            ShellLauncher.OpenExternalUrl(_fallbackServer.LaunchUrl);
    }

    private void FallbackCloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ChromeSurface_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            StartNativeWindowHitAction(HTCAPTION);
    }

    private static string? ExtractQueryParam(string query, string key)
    {
        if (string.IsNullOrEmpty(query))
            return null;
        string trimmed = query.TrimStart('?');
        foreach (string part in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int eq = part.IndexOf('=');
            if (eq <= 0) continue;
            string k = Uri.UnescapeDataString(part[..eq]);
            if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
                return Uri.UnescapeDataString(part[(eq + 1)..]);
        }
        return null;
    }

    private void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        _isDisposed = true;
        try
        {
            bool isMax = WindowState == WindowState.Maximized;
            var bounds = isMax ? RestoreBounds : new Rect(Left, Top, Width, Height);
            _controller.SaveWindowBounds(bounds.Width, bounds.Height, bounds.Left, bounds.Top, isMax);
        }
        catch { }

        _controller.SnapshotUpdated -= OnControllerSnapshotUpdated;
        _controller.ColorIndexUpdated -= OnControllerColorIndexUpdated;
        _controller.VisualIndexUpdated -= OnControllerVisualIndexUpdated;
        StateChanged -= MainWindow_StateChanged;
        _hwndSource?.RemoveHook(WndProc);
        _hwndSource = null;
        _fallbackServer?.Dispose();
        _controller.Dispose();
        try { WebView.Dispose(); } catch { }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MINMAXINFO
    {
        public POINT ptReserved;
        public POINT ptMaxSize;
        public POINT ptMaxPosition;
        public POINT ptMinTrackSize;
        public POINT ptMaxTrackSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
