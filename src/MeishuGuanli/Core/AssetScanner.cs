using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace MeishuGuanli.Core;

public sealed partial class AssetScanner
{
    private static readonly HashSet<string> SupportedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".gif", ".jpg", ".jpeg", ".webp", ".bmp"
    };

    private long _scanCounter;

    [GeneratedRegex(@"^\s*([^\s\\/:*?""<>|]+)[\\/]\s+(.+?)\s*$", RegexOptions.Compiled)]
    private static partial Regex RootIndexLineRegex();

    public static bool IsSupportedImageExtension(string ext) => SupportedImageExtensions.Contains(ext);

    public static bool ShouldIgnoreDirectory(string dirName, bool showHiddenDirectories, IReadOnlyCollection<string> ignoredNames)
    {
        if (showHiddenDirectories)
            return false;

        if (string.IsNullOrEmpty(dirName))
            return true;

        if (dirName.StartsWith('.'))
            return true;

        foreach (var ignored in ignoredNames)
        {
            if (string.Equals(dirName, ignored, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    public static string ComputeStableAssetId(string normalizedRelPath)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalizedRelPath.ToLowerInvariant()));
        return Convert.ToHexString(bytes.AsSpan(0, 10)).ToLowerInvariant();
    }

    public static Dictionary<string, string> ParseRootIndexDescriptions(string rootDocPath)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(rootDocPath))
            return map;

        try
        {
            var (text, _) = TextEncodingHelper.ReadAllTextWithRetry(rootDocPath);
            foreach (var rawLine in text.Split('\n'))
            {
                var m = RootIndexLineRegex().Match(rawLine);
                if (m.Success)
                {
                    string folder = m.Groups[1].Value.Trim();
                    string desc = m.Groups[2].Value.Trim();
                    if (!string.IsNullOrEmpty(folder) && !string.IsNullOrEmpty(desc))
                        map[folder] = desc;
                }
            }
        }
        catch
        {
            // Strictly non-fatal
        }

        return map;
    }

    public LibrarySnapshot Scan(string rootPath, bool showHiddenDirectories, IReadOnlyCollection<string> ignoredDirectoryNames)
    {
        var sw = Stopwatch.StartNew();
        long version = Interlocked.Increment(ref _scanCounter);
        string normalizedRoot = Path.GetFullPath(rootPath).TrimEnd('\\', '/');

        var snapshot = new LibrarySnapshot
        {
            RootPath = normalizedRoot,
            Exists = Directory.Exists(normalizedRoot),
            ScanVersion = version,
            ShowHiddenDirectories = showHiddenDirectories
        };

        if (!snapshot.Exists)
        {
            snapshot.ScanElapsedMs = sw.ElapsedMilliseconds;
            return snapshot;
        }

        // Locate root doc (prefer 图片说明.md, fallback 图片说明.txt)
        string rootDocMd = Path.Combine(normalizedRoot, "图片说明.md");
        string rootDocTxt = Path.Combine(normalizedRoot, "图片说明.txt");
        if (File.Exists(rootDocMd))
        {
            snapshot.HasRootDoc = true;
            snapshot.RootDocPath = rootDocMd;
        }
        else if (File.Exists(rootDocTxt))
        {
            snapshot.HasRootDoc = true;
            snapshot.RootDocPath = rootDocTxt;
        }

        if (snapshot.RootDocPath is not null)
        {
            snapshot.RootProjectDescriptions = ParseRootIndexDescriptions(snapshot.RootDocPath);
        }

        // Index root-level files
        try
        {
            foreach (var filePath in Directory.EnumerateFiles(normalizedRoot))
            {
                string fileName = Path.GetFileName(filePath);
                snapshot.AllFilesByRelPath[fileName] = filePath;
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (SupportedImageExtensions.Contains(ext))
                {
                    var asset = BuildAssetItem(normalizedRoot, "(根目录)", filePath, fileName, fileName, string.Empty);
                    AddAssetToSnapshot(snapshot, asset);
                }
            }
        }
        catch
        {
            // Ignore unreadable root files
        }

        // Enumerate top-level project directories
        IEnumerable<string> topDirs;
        try
        {
            topDirs = Directory.EnumerateDirectories(normalizedRoot)
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            topDirs = [];
        }

        foreach (var projectDir in topDirs)
        {
            string projectName = Path.GetFileName(projectDir);
            bool isIgnored = ShouldIgnoreDirectory(projectName, showHiddenDirectories: false, ignoredDirectoryNames);
            if (!showHiddenDirectories && isIgnored)
                continue;

            var project = new ProjectSummary
            {
                Name = projectName,
                AbsolutePath = projectDir,
                IsHiddenOrIgnored = isIgnored,
                RootDescription = snapshot.RootProjectDescriptions.TryGetValue(projectName, out var desc) ? desc : string.Empty
            };

            string docMd = Path.Combine(projectDir, "图片说明.md");
            string docTxt = Path.Combine(projectDir, "图片说明.txt");
            if (File.Exists(docMd))
            {
                project.HasDoc = true;
                project.DocPath = docMd;
                project.DocFileName = "图片说明.md";
            }
            else if (File.Exists(docTxt))
            {
                project.HasDoc = true;
                project.DocPath = docTxt;
                project.DocFileName = "图片说明.txt";
            }

            // Recursively scan project directory
            var projectAssets = new List<AssetItem>();
            project.Subfolders = ScanDirectoryRecursive(
                normalizedRoot,
                projectDir,
                projectName,
                projectDir,
                showHiddenDirectories,
                ignoredDirectoryNames,
                snapshot,
                project,
                projectAssets);

            // Reverse-lookup documentation descriptions from project's 图片说明.md
            if (project.HasDoc && project.DocPath is not null)
            {
                var docMeta = MarkdownService.ExtractAssetDescriptions(project.DocPath, projectDir);
                foreach (var asset in projectAssets)
                {
                    if (docMeta.TryGetValue(asset.ProjectRelativePath, out var meta))
                    {
                        asset.IsDocumented = true;
                        asset.DocDescription = meta.Description;
                        asset.DocDimensionsNote = meta.DimensionsNote;
                        project.DocumentedCount++;
                        snapshot.TotalDocumented++;
                    }
                }
            }

            snapshot.Projects.Add(project);
        }

        // Sort projects: documented projects with images first? Better: alphabetical, or keep clean alphabetical order
        snapshot.ScanElapsedMs = sw.ElapsedMilliseconds;
        return snapshot;
    }

    private List<FolderNode> ScanDirectoryRecursive(
        string libraryRoot,
        string projectRoot,
        string projectName,
        string currentDir,
        bool showHiddenDirectories,
        IReadOnlyCollection<string> ignoredDirectoryNames,
        LibrarySnapshot snapshot,
        ProjectSummary project,
        List<AssetItem> projectAssets)
    {
        var childNodes = new List<FolderNode>();

        // Enumerate files in currentDir
        IEnumerable<string> files;
        try
        {
            files = Directory.EnumerateFiles(currentDir)
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            files = [];
        }

        string currentSubRel = currentDir.Length <= projectRoot.Length
            ? string.Empty
            : Path.GetRelativePath(projectRoot, currentDir).Replace('\\', '/');

        foreach (var filePath in files)
        {
            string relFromRoot = Path.GetRelativePath(libraryRoot, filePath).Replace('\\', '/');
            snapshot.AllFilesByRelPath[relFromRoot] = filePath;

            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            if (!SupportedImageExtensions.Contains(ext))
                continue;

            string relFromProject = Path.GetRelativePath(projectRoot, filePath).Replace('\\', '/');
            var asset = BuildAssetItem(libraryRoot, projectName, filePath, relFromRoot, relFromProject, currentSubRel);
            AddAssetToSnapshot(snapshot, asset);
            projectAssets.Add(asset);

            project.ImageCount++;
            if (asset.IsAnimated) project.AnimatedCount++;
            project.FormatCounts[asset.Format] = project.FormatCounts.GetValueOrDefault(asset.Format) + 1;
        }

        // Enumerate child directories
        IEnumerable<string> subDirs;
        try
        {
            subDirs = Directory.EnumerateDirectories(currentDir)
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            subDirs = [];
        }

        foreach (var subDir in subDirs)
        {
            string dirName = Path.GetFileName(subDir);
            if (ShouldIgnoreDirectory(dirName, showHiddenDirectories, ignoredDirectoryNames))
                continue;

            int beforeCount = project.ImageCount;
            var grandChildren = ScanDirectoryRecursive(
                libraryRoot,
                projectRoot,
                projectName,
                subDir,
                showHiddenDirectories,
                ignoredDirectoryNames,
                snapshot,
                project,
                projectAssets);
            int subTotal = project.ImageCount - beforeCount;

            string subRelPath = Path.GetRelativePath(projectRoot, subDir).Replace('\\', '/');
            int directCount = subTotal - grandChildren.Sum(c => c.ImageCount);

            // Include subfolder if it contains images (directly or nested) or any known asset folders
            if (subTotal > 0 || grandChildren.Count > 0)
            {
                childNodes.Add(new FolderNode
                {
                    Name = dirName,
                    RelativePath = subRelPath,
                    AbsolutePath = subDir,
                    ImageCount = subTotal,
                    DirectImageCount = directCount,
                    Children = grandChildren
                });
            }
        }

        return childNodes;
    }

    private static AssetItem BuildAssetItem(
        string libraryRoot,
        string projectName,
        string filePath,
        string relFromRoot,
        string relFromProject,
        string subfolder)
    {
        var fi = new FileInfo(filePath);
        var header = ImageHeaderReader.ReadFromFile(filePath);
        string ext = fi.Extension.ToLowerInvariant();
        string id = ComputeStableAssetId(relFromRoot);

        return new AssetItem
        {
            Id = id,
            ProjectName = projectName,
            FileName = fi.Name,
            RelativePath = relFromRoot,
            ProjectRelativePath = relFromProject,
            Subfolder = subfolder,
            AbsolutePath = filePath,
            Extension = ext,
            Format = header.Format,
            Width = header.Width,
            Height = header.Height,
            ColorType = header.ColorType,
            IsAnimated = header.IsAnimated,
            FrameCount = header.FrameCount,
            FrameDelaysMs = header.FrameDelaysMs,
            TotalDurationMs = header.TotalDurationMs,
            FileSize = fi.Exists ? fi.Length : 0,
            LastWriteTicks = fi.Exists ? fi.LastWriteTimeUtc.Ticks : 0,
            LastWriteIso = fi.Exists ? fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty,
            DecodeError = header.DecodeError
        };
    }

    private static void AddAssetToSnapshot(LibrarySnapshot snapshot, AssetItem asset)
    {
        snapshot.Assets.Add(asset);
        snapshot.AssetsById[asset.Id] = asset;
        snapshot.AssetsByAbsPath[asset.AbsolutePath] = asset;
        snapshot.TotalImages++;
        if (asset.IsAnimated) snapshot.TotalAnimated++;
        snapshot.FormatCounts[asset.Format] = snapshot.FormatCounts.GetValueOrDefault(asset.Format) + 1;
    }
}
