using System.IO;
using System.Text;

namespace MeishuGuanli.Core;

public static class TextEncodingHelper
{
    private static readonly int[] RetryDelaysMs = [50, 150, 300];
    private static readonly UTF8Encoding StrictUtf8NoBom = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private static readonly Lazy<Encoding> Gb18030Encoding = new(() =>
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding("GB18030");
    });

    static TextEncodingHelper()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static (string Text, string EncodingName) DecodeBytes(byte[] bytes)
    {
        if (bytes.Length == 0)
            return (string.Empty, "UTF-8");

        bool hasUtf8Bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        int offset = hasUtf8Bom ? 3 : 0;
        string decoded;
        string encodingName;

        try
        {
            decoded = StrictUtf8NoBom.GetString(bytes, offset, bytes.Length - offset);
            encodingName = hasUtf8Bom ? "UTF-8-SIG" : "UTF-8";
        }
        catch (DecoderFallbackException)
        {
            decoded = Gb18030Encoding.Value.GetString(bytes);
            encodingName = "GB18030";
        }

        return (NormalizeLineEndings(decoded), encodingName);
    }

    public static string NormalizeLineEndings(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        return text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
    }

    public static byte[] ReadAllBytesWithRetry(string path)
    {
        Exception? lastError = null;
        for (int attempt = 0; attempt <= RetryDelaysMs.Length; attempt++)
        {
            try
            {
                using var fs = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete,
                    bufferSize: 65536,
                    useAsync: false);
                long length = fs.Length;
                if (length == 0)
                    return [];
                using var ms = new MemoryStream(length > int.MaxValue ? 65536 : (int)length);
                fs.CopyTo(ms);
                return ms.ToArray();
            }
            catch (IOException ex) when (attempt < RetryDelaysMs.Length)
            {
                lastError = ex;
                Thread.Sleep(RetryDelaysMs[attempt]);
            }
            catch (UnauthorizedAccessException ex) when (attempt < RetryDelaysMs.Length)
            {
                lastError = ex;
                Thread.Sleep(RetryDelaysMs[attempt]);
            }
        }

        throw lastError ?? new IOException($"Failed to read file: {path}");
    }

    public static async Task<byte[]> ReadAllBytesWithRetryAsync(string path, CancellationToken ct = default)
    {
        Exception? lastError = null;
        for (int attempt = 0; attempt <= RetryDelaysMs.Length; attempt++)
        {
            try
            {
                await using var fs = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete,
                    bufferSize: 65536,
                    useAsync: true);
                long length = fs.Length;
                if (length == 0)
                    return [];
                using var ms = new MemoryStream(length > int.MaxValue ? 65536 : (int)length);
                await fs.CopyToAsync(ms, ct).ConfigureAwait(false);
                return ms.ToArray();
            }
            catch (IOException ex) when (attempt < RetryDelaysMs.Length)
            {
                lastError = ex;
                await Task.Delay(RetryDelaysMs[attempt], ct).ConfigureAwait(false);
            }
            catch (UnauthorizedAccessException ex) when (attempt < RetryDelaysMs.Length)
            {
                lastError = ex;
                await Task.Delay(RetryDelaysMs[attempt], ct).ConfigureAwait(false);
            }
        }

        throw lastError ?? new IOException($"Failed to read file: {path}");
    }

    public static (string Text, string EncodingName) ReadAllTextWithRetry(string path)
    {
        var bytes = ReadAllBytesWithRetry(path);
        return DecodeBytes(bytes);
    }

    public static FileStream OpenReadSharedWithRetry(string path)
    {
        Exception? lastError = null;
        for (int attempt = 0; attempt <= RetryDelaysMs.Length; attempt++)
        {
            try
            {
                return new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete,
                    bufferSize: 16384,
                    useAsync: false);
            }
            catch (IOException ex) when (attempt < RetryDelaysMs.Length)
            {
                lastError = ex;
                Thread.Sleep(RetryDelaysMs[attempt]);
            }
            catch (UnauthorizedAccessException ex) when (attempt < RetryDelaysMs.Length)
            {
                lastError = ex;
                Thread.Sleep(RetryDelaysMs[attempt]);
            }
        }

        throw lastError ?? new IOException($"Failed to open file: {path}");
    }
}
