using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace MeishuGuanli.Core;

public static class ShellLauncher
{
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr ILCreateFromPathW(string pszPath);

    [DllImport("shell32.dll")]
    private static extern int SHOpenFolderAndSelectItems(
        IntPtr pidlFolder,
        uint cidl,
        IntPtr apidl,
        uint dwFlags);

    [DllImport("shell32.dll")]
    private static extern void ILFree(IntPtr pidl);

    public static (bool Ok, string Message) LocateAndSelect(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return (false, "路径为空");

        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(path);
        }
        catch (Exception ex)
        {
            return (false, $"无效路径：{ex.Message}");
        }

        bool isFile = File.Exists(fullPath);
        bool isDir = !isFile && Directory.Exists(fullPath);
        if (!isFile && !isDir)
            return (false, $"文件或目录不存在：{fullPath}");

        // For paths > 250 chars, SHOpenFolderAndSelectItems can fail on Win11 without LongPathsEnabled;
        // try native API first, then fallback to explorer.exe /select, or opening parent folder.
        try
        {
            IntPtr pidl = ILCreateFromPathW(fullPath);
            if (pidl != IntPtr.Zero)
            {
                try
                {
                    int hr = SHOpenFolderAndSelectItems(pidl, 0, IntPtr.Zero, 0);
                    if (hr == 0)
                        return (true, "已在资源管理器中定位并高亮选中");
                }
                finally
                {
                    ILFree(pidl);
                }
            }
        }
        catch
        {
            // Fall through to explorer.exe fallback
        }

        // Fallback: explorer.exe /select,"<path>"
        try
        {
            string escaped = fullPath.Replace("\"", "\\\"");
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"/select,\"{escaped}\"",
                UseShellExecute = true
            });
            return (true, "已通过资源管理器定位文件");
        }
        catch (Exception ex)
        {
            return (false, $"定位失败：{ex.Message}");
        }
    }

    public static (bool Ok, string Message) OpenFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return (false, "路径为空");

        try
        {
            string fullPath = Path.GetFullPath(path);
            string targetDir = Directory.Exists(fullPath)
                ? fullPath
                : (Path.GetDirectoryName(fullPath) ?? string.Empty);

            if (string.IsNullOrEmpty(targetDir) || !Directory.Exists(targetDir))
                return (false, $"目录不存在：{targetDir}");

            Process.Start(new ProcessStartInfo
            {
                FileName = targetDir,
                UseShellExecute = true
            });
            return (true, "已打开文件夹");
        }
        catch (Exception ex)
        {
            return (false, $"打开文件夹失败：{ex.Message}");
        }
    }

    public static (bool Ok, string Message) OpenWithDefaultApp(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return (false, "路径为空");

        try
        {
            string fullPath = Path.GetFullPath(path);
            if (!File.Exists(fullPath) && !Directory.Exists(fullPath))
                return (false, $"文件不存在：{fullPath}");

            Process.Start(new ProcessStartInfo
            {
                FileName = fullPath,
                UseShellExecute = true
            });
            return (true, "已调用系统默认程序打开");
        }
        catch (Exception ex)
        {
            return (false, $"打开失败：{ex.Message}");
        }
    }

    public static (bool Ok, string Message) OpenExternalUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return (false, "URL 为空");

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return (false, "仅允许打开 http/https 外部链接");
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = uri.AbsoluteUri,
                UseShellExecute = true
            });
            return (true, "已在默认浏览器打开链接");
        }
        catch (Exception ex)
        {
            return (false, $"打开浏览器失败：{ex.Message}");
        }
    }
}
