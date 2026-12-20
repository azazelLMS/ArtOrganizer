using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MeishuGuanli.Core;

public sealed class ThumbnailService
{
    private const int SmallPixelArtThreshold = 256;
    private const int DefaultThumbMaxDim = 360;
    private readonly string _cacheDir;

    public ThumbnailService(string cacheDir)
    {
        _cacheDir = cacheDir;
        Directory.CreateDirectory(_cacheDir);
    }

    public async Task<(byte[] Data, string ContentType)> GetAssetOrThumbnailAsync(
        AssetItem asset,
        bool thumbnailRequested,
        CancellationToken ct = default)
    {
        string rawMime = GetMimeTypeFromFormat(asset.Format, asset.Extension);

        // Rule: Small pixel art (<= 256px), animated GIF/WebP, or WebP (no WIC decoder on machine) -> serve original bytes directly!
        bool bypassThumb = !thumbnailRequested
            || asset.IsAnimated
            || asset.Format.Equals("WEBP", StringComparison.OrdinalIgnoreCase)
            || asset.Format.Equals("GIF", StringComparison.OrdinalIgnoreCase)
            || (asset.Width > 0 && asset.Height > 0 && asset.Width <= SmallPixelArtThreshold && asset.Height <= SmallPixelArtThreshold);

        if (bypassThumb)
        {
            var raw = await TextEncodingHelper.ReadAllBytesWithRetryAsync(asset.AbsolutePath, ct).ConfigureAwait(false);
            return (raw, rawMime);
        }

        // Large static PNG/JPG/BMP -> check %LOCALAPPDATA% thumbnail cache
        string cacheKey = ComputeCacheKey(asset.AbsolutePath, asset.LastWriteTicks, asset.FileSize, DefaultThumbMaxDim);
        bool isJpg = asset.Format.Equals("JPG", StringComparison.OrdinalIgnoreCase);
        string cacheExt = isJpg ? ".jpg" : ".png";
        string cacheMime = isJpg ? "image/jpeg" : "image/png";
        string cachePath = Path.Combine(_cacheDir, cacheKey + cacheExt);

        if (File.Exists(cachePath))
        {
            try
            {
                var cachedBytes = await File.ReadAllBytesAsync(cachePath, ct).ConfigureAwait(false);
                if (cachedBytes.Length > 0)
                    return (cachedBytes, cacheMime);
            }
            catch
            {
                // Re-generate on cache read error
            }
        }

        var originalBytes = await TextEncodingHelper.ReadAllBytesWithRetryAsync(asset.AbsolutePath, ct).ConfigureAwait(false);

        try
        {
            var thumbBytes = GenerateThumbnailBytes(originalBytes, DefaultThumbMaxDim, isJpg);
            if (thumbBytes is { Length: > 0 })
            {
                try
                {
                    string tmp = cachePath + ".tmp";
                    await File.WriteAllBytesAsync(tmp, thumbBytes, ct).ConfigureAwait(false);
                    File.Move(tmp, cachePath, overwrite: true);
                }
                catch
                {
                    // Cache write failure is non-fatal
                }
                return (thumbBytes, cacheMime);
            }
        }
        catch
        {
            // Fallback to original bytes if WIC cannot decode
        }

        return (originalBytes, rawMime);
    }

    private static byte[]? GenerateThumbnailBytes(byte[] originalBytes, int maxDim, bool encodeAsJpeg)
    {
        using var inputMs = new MemoryStream(originalBytes, writable: false);
        var decoder = BitmapDecoder.Create(
            inputMs,
            BitmapCreateOptions.IgnoreColorProfile | BitmapCreateOptions.PreservePixelFormat,
            BitmapCacheOption.OnLoad);

        if (decoder.Frames.Count == 0)
            return null;

        BitmapFrame frame = decoder.Frames[0];
        int w = frame.PixelWidth;
        int h = frame.PixelHeight;
        if (w <= maxDim && h <= maxDim)
            return null;

        double scale = Math.Min((double)maxDim / w, (double)maxDim / h);
        var transformed = new TransformedBitmap(frame, new ScaleTransform(scale, scale));
        transformed.Freeze();

        BitmapEncoder encoder = encodeAsJpeg
            ? new JpegBitmapEncoder { QualityLevel = 88 }
            : new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(transformed));

        using var outMs = new MemoryStream();
        encoder.Save(outMs);
        return outMs.ToArray();
    }

    private static string ComputeCacheKey(string absPath, long mtimeTicks, long size, int maxDim)
    {
        string raw = $"{absPath.ToLowerInvariant()}|{mtimeTicks}|{size}|{maxDim}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash.AsSpan(0, 16)).ToLowerInvariant();
    }

    public static string GetMimeTypeFromFormat(string format, string extFallback)
    {
        return format.ToUpperInvariant() switch
        {
            "PNG" => "image/png",
            "GIF" => "image/gif",
            "JPG" or "JPEG" => "image/jpeg",
            "WEBP" => "image/webp",
            "BMP" => "image/bmp",
            _ => GetMimeType(extFallback)
        };
    }

    public static string GetMimeType(string ext)
    {
        return ext.ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            ".svg" => "image/svg+xml",
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "application/javascript; charset=utf-8",
            ".json" => "application/json; charset=utf-8",
            _ => "application/octet-stream"
        };
    }
}
