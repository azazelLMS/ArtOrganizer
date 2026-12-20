using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace MeishuGuanli.Core;

public sealed class FallbackHttpServer : IDisposable
{
    private readonly AssetAppController _controller;
    private readonly string _token;
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _loopTask;

    public int Port { get; private set; }
    public string LaunchUrl => $"http://127.0.0.1:{Port}/?token={_token}";

    public FallbackHttpServer(AssetAppController controller)
    {
        _controller = controller;
        _token = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
    }

    public void Start()
    {
        Port = FindFreeTcpPort();
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
        _listener.Start();

        _cts = new CancellationTokenSource();
        _loopTask = Task.Run(() => ServeLoopAsync(_cts.Token));
    }

    private static int FindFreeTcpPort()
    {
        using var tcp = new TcpListener(IPAddress.Loopback, 0);
        tcp.Start();
        return ((IPEndPoint)tcp.LocalEndpoint).Port;
    }

    private async Task ServeLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _listener is { IsListening: true })
        {
            HttpListenerContext ctx;
            try
            {
                ctx = await _listener.GetContextAsync().WaitAsync(ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch
            {
                continue;
            }

            _ = Task.Run(() => HandleContextAsync(ctx, ct), ct);
        }
    }

    private async Task HandleContextAsync(HttpListenerContext ctx, CancellationToken ct)
    {
        try
        {
            var req = ctx.Request;
            var res = ctx.Response;
            string path = req.Url?.AbsolutePath ?? "/";

            // Token validation via query param or cookie or header
            string? reqToken = req.QueryString["token"]
                ?? req.Headers["X-Meishu-Token"]
                ?? req.Cookies["meishu_token"]?.Value;

            if (!string.Equals(reqToken, _token, StringComparison.Ordinal))
            {
                res.StatusCode = 403;
                await WriteBytesAsync(res, Encoding.UTF8.GetBytes("Forbidden: invalid session token"), "text/plain; charset=utf-8");
                return;
            }

            // Set HttpOnly session cookie on initial root page load so subsequent /asset/* and /api/* requests carry it automatically
            if (req.QueryString["token"] is not null)
            {
                res.AppendCookie(new Cookie("meishu_token", _token, "/") { HttpOnly = true });
            }

            if (path.Equals("/api/rpc", StringComparison.OrdinalIgnoreCase) &&
                req.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
            {
                using var reader = new StreamReader(req.InputStream, Encoding.UTF8);
                string body = await reader.ReadToEndAsync(ct).ConfigureAwait(false);
                string reply = await _controller.HandleRpcJsonAsync(body).ConfigureAwait(false);
                res.StatusCode = 200;
                await WriteBytesAsync(res, Encoding.UTF8.GetBytes(reply), "application/json; charset=utf-8");
                return;
            }

            if (path.StartsWith("/asset/", StringComparison.OrdinalIgnoreCase))
            {
                string? assetId = req.QueryString["id"];
                var (status, data, mime) = await _controller.HandleAssetRequestAsync(path, assetId, ct).ConfigureAwait(false);
                res.StatusCode = status;
                res.Headers["Cache-Control"] = "private, max-age=3600";
                await WriteBytesAsync(res, data, mime);
                return;
            }

            var uiBytes = _controller.TryGetEmbeddedUiResource(path, out string uiMime);
            if (uiBytes is not null)
            {
                res.StatusCode = 200;
                await WriteBytesAsync(res, uiBytes, uiMime);
                return;
            }

            res.StatusCode = 404;
            await WriteBytesAsync(res, Encoding.UTF8.GetBytes("Not found"), "text/plain; charset=utf-8");
        }
        catch
        {
            try { ctx.Response.Abort(); } catch { }
        }
    }

    private static async Task WriteBytesAsync(HttpListenerResponse res, byte[] data, string contentType)
    {
        res.ContentType = contentType;
        res.ContentLength64 = data.Length;
        await res.OutputStream.WriteAsync(data).ConfigureAwait(false);
        res.OutputStream.Close();
    }

    public void Dispose()
    {
        _cts?.Cancel();
        try { _listener?.Stop(); } catch { }
        try { _listener?.Close(); } catch { }
        _cts?.Dispose();
    }
}
