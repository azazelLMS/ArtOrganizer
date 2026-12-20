using System.Text.Json.Serialization;

namespace MeishuGuanli.Core;

public sealed class AppSettings
{
    public List<string> Libraries { get; set; } = [@"D:\meishu max"];
    public string ActiveLibraryPath { get; set; } = @"D:\meishu max";
    public List<string> ActiveLibraries { get; set; } = [];
    public bool ShowHiddenDirectories { get; set; } = false;
    public List<string> IgnoredDirectoryNames { get; set; } =
    [
        "游戏动画-长期记忆",
        "__pycache__",
        ".git",
        "node_modules"
    ];
    public double WindowWidth { get; set; } = 1480;
    public double WindowHeight { get; set; } = 920;
    public double? WindowLeft { get; set; }
    public double? WindowTop { get; set; }
    public bool WindowMaximized { get; set; } = false;
    public int PreviewPanelWidth { get; set; } = 430;
    public string PreviewBackground { get; set; } = "deep-blue";
    public bool ShowPixelGrid { get; set; } = false;
    public bool PhysicalDprAlign { get; set; } = true;
}

public sealed class ImageHeaderInfo
{
    public string Format { get; set; } = "UNKNOWN"; // PNG, GIF, JPG, WEBP, BMP
    public int Width { get; set; }
    public int Height { get; set; }
    public string ColorType { get; set; } = string.Empty; // RGBA, RGB, Indexed, Grayscale, etc.
    public bool IsAnimated { get; set; }
    public int FrameCount { get; set; } = 1;
    public int[] FrameDelaysMs { get; set; } = [];
    public int TotalDurationMs { get; set; }
    public string? DecodeError { get; set; }
}

public sealed class AssetItem
{
    public string Id { get; set; } = string.Empty;
    public string LibraryRoot { get; set; } = string.Empty;
    public string LibraryName { get; set; } = string.Empty;
    public string ProjectKey { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty; // relative to library root, '/' separated
    public string ProjectRelativePath { get; set; } = string.Empty; // relative to project root, '/' separated
    public string Subfolder { get; set; } = string.Empty; // relative to project root, '/' separated, "" if at project root
    public string AbsolutePath { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty; // lowercase e.g. ".png"
    public string Format { get; set; } = string.Empty; // PNG, GIF, JPG, WEBP, BMP
    public int Width { get; set; }
    public int Height { get; set; }
    public string ColorType { get; set; } = string.Empty;
    public bool IsAnimated { get; set; }
    public int FrameCount { get; set; } = 1;
    public int[] FrameDelaysMs { get; set; } = [];
    public int TotalDurationMs { get; set; }
    public long FileSize { get; set; }
    public long LastWriteTicks { get; set; }
    public string LastWriteIso { get; set; } = string.Empty;
    public bool IsDocumented { get; set; }
    public string DocDescription { get; set; } = string.Empty;
    public string DocDimensionsNote { get; set; } = string.Empty;
    public string? DecodeError { get; set; }
    // Packed 0xRRGGBBWW swatches (WW = weight 1..100). null = not yet indexed; empty = indexed with no opaque pixels.
    public uint[]? Palette { get; set; }
}

public sealed class FolderNode
{
    public string Name { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty; // relative to project root, '/' separated
    public string AbsolutePath { get; set; } = string.Empty;
    public int ImageCount { get; set; }
    public int DirectImageCount { get; set; }
    public List<FolderNode> Children { get; set; } = [];
}

public sealed class ProjectSummary
{
    public string Key { get; set; } = string.Empty;
    public string LibraryRoot { get; set; } = string.Empty;
    public string LibraryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AbsolutePath { get; set; } = string.Empty;
    public string RootDescription { get; set; } = string.Empty;
    public bool HasDoc { get; set; }
    public string? DocPath { get; set; }
    public string? DocFileName { get; set; }
    public int ImageCount { get; set; }
    public int AnimatedCount { get; set; }
    public int DocumentedCount { get; set; }
    public Dictionary<string, int> FormatCounts { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<FolderNode> Subfolders { get; set; } = [];
    public bool IsHiddenOrIgnored { get; set; }
}

public sealed class LibraryRootSummary
{
    public string RootPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Exists { get; set; }
    public bool HasRootDoc { get; set; }
    public string? RootDocPath { get; set; }
    public int ImageCount { get; set; }
    public int AnimatedCount { get; set; }
    public int DocumentedCount { get; set; }
    public int ProjectCount { get; set; }
    public Dictionary<string, int> FormatCounts { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class LibrarySnapshot
{
    public string RootPath { get; set; } = string.Empty;
    public bool Exists { get; set; }
    public long ScanVersion { get; set; }
    public long ScanElapsedMs { get; set; }
    public bool ShowHiddenDirectories { get; set; }
    public bool HasRootDoc { get; set; }
    public string? RootDocPath { get; set; }
    public int TotalImages { get; set; }
    public int TotalAnimated { get; set; }
    public int TotalDocumented { get; set; }
    public Dictionary<string, int> FormatCounts { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<LibraryRootSummary> Libraries { get; set; } = [];
    public List<ProjectSummary> Projects { get; set; } = [];
    public List<AssetItem> Assets { get; set; } = [];

    [JsonIgnore]
    public Dictionary<string, AssetItem> AssetsById { get; set; } = new(StringComparer.Ordinal);

    [JsonIgnore]
    public Dictionary<string, AssetItem> AssetsByAbsPath { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [JsonIgnore]
    public Dictionary<string, string> AllFilesByRelPath { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [JsonIgnore]
    public Dictionary<string, string> RootProjectDescriptions { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class RenderedDocumentResult
{
    public string TargetKey { get; set; } = string.Empty; // "__root__" or projectName
    public bool HasDoc { get; set; }
    public string? DocPath { get; set; }
    public string? DocFileName { get; set; }
    public string EncodingName { get; set; } = "UTF-8";
    public string Html { get; set; } = string.Empty;
    public int ResolvedLinkCount { get; set; }
    public int BrokenLinkCount { get; set; }
    public int EmbeddedImageCount { get; set; }
}

public sealed class DocAssetMetadata
{
    public string Description { get; set; } = string.Empty;
    public string DimensionsNote { get; set; } = string.Empty;
}
