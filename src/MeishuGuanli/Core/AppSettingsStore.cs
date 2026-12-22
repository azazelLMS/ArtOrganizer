using System.IO;
using System.Text.Json;

namespace MeishuGuanli.Core;

public sealed class AppSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public string DataDirectory { get; }
    public string SettingsFilePath { get; }
    public string WebView2UserDataFolder { get; }
    public string ThumbnailCacheDirectory { get; }
    public string ColorCacheFilePath { get; }
    public string VisualCacheFilePath { get; }
    public bool IsPortableMode { get; }

    public AppSettingsStore(string? customDataDir = null)
    {
        if (!string.IsNullOrWhiteSpace(customDataDir))
        {
            DataDirectory = customDataDir;
            IsPortableMode = false;
        }
        else
        {
            string exeDir = AppContext.BaseDirectory;
            string portableFlag = Path.Combine(exeDir, "portable.flag");
            if (File.Exists(portableFlag))
            {
                DataDirectory = Path.Combine(exeDir, "Data");
                IsPortableMode = true;
            }
            else
            {
                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                DataDirectory = Path.Combine(localAppData, "MeishuGuanli");
                IsPortableMode = false;
            }
        }

        Directory.CreateDirectory(DataDirectory);
        SettingsFilePath = Path.Combine(DataDirectory, "settings.json");
        WebView2UserDataFolder = Path.Combine(DataDirectory, "WebView2");
        ThumbnailCacheDirectory = Path.Combine(DataDirectory, "cache", "thumbs");
        ColorCacheFilePath = Path.Combine(DataDirectory, "cache", "color-index-v1.json");
        VisualCacheFilePath = Path.Combine(DataDirectory, "cache", "visual-index-v1.json");
        Directory.CreateDirectory(WebView2UserDataFolder);
        Directory.CreateDirectory(ThumbnailCacheDirectory);
    }

    public AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                string json = File.ReadAllText(SettingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (loaded is not null)
                {
                    Normalize(loaded);
                    return loaded;
                }
            }
        }
        catch
        {
            // Fall back to default settings if corrupted
        }

        var defaults = new AppSettings();
        Normalize(defaults);
        return defaults;
    }

    public void Save(AppSettings settings)
    {
        Normalize(settings);
        Directory.CreateDirectory(DataDirectory);
        string tempPath = SettingsFilePath + ".tmp";
        string json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, SettingsFilePath, overwrite: true);
    }

    private static void Normalize(AppSettings s)
    {
        s.Libraries ??= [];
        s.Libraries = s.Libraries
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim().TrimEnd('\\', '/'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (s.Libraries.Count == 0)
            s.Libraries.Add(@"D:\meishu max");

        if (string.IsNullOrWhiteSpace(s.ActiveLibraryPath))
            s.ActiveLibraryPath = s.Libraries[0];
        else
            s.ActiveLibraryPath = s.ActiveLibraryPath.Trim().TrimEnd('\\', '/');

        if (!s.Libraries.Contains(s.ActiveLibraryPath, StringComparer.OrdinalIgnoreCase))
            s.Libraries.Insert(0, s.ActiveLibraryPath);

        s.ActiveLibraries ??= [];
        s.ActiveLibraries = s.ActiveLibraries
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim().TrimEnd('\\', '/'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var activeLib in s.ActiveLibraries)
        {
            if (!s.Libraries.Contains(activeLib, StringComparer.OrdinalIgnoreCase))
                s.Libraries.Add(activeLib);
        }

        if (s.ActiveLibraries.Count == 0)
            s.ActiveLibraries.Add(s.ActiveLibraryPath);
        else
            s.ActiveLibraryPath = s.ActiveLibraries[0];

        if (s.IgnoredDirectoryNames is null || s.IgnoredDirectoryNames.Count == 0)
        {
            s.IgnoredDirectoryNames =
            [
                "游戏动画-长期记忆",
                "__pycache__",
                ".git",
                "node_modules"
            ];
        }

        s.WindowWidth = Math.Clamp(s.WindowWidth, 800, 3840);
        s.WindowHeight = Math.Clamp(s.WindowHeight, 560, 2160);
        s.PreviewPanelWidth = Math.Clamp(s.PreviewPanelWidth, 280, 900);
    }
}
