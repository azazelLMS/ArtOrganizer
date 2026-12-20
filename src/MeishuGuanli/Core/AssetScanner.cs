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
        return ScanMany([rootPath], showHiddenDirectories, ignoredDirectoryNames);
    }

    public LibrarySnapshot ScanMany(IReadOnlyList<string> rootPaths, bool showHiddenDirectories, IReadOnlyCollection<string> ignoredDirectoryNames)
    {
        var sw = Stopwatch.StartNew();
        long version = Interlocked.Increment(ref _scanCounter);

        var normalizedRoots = rootPaths
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => Path.GetFullPath(p).TrimEnd('\\', '/'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var snapshot = new LibrarySnapshot
        {
            RootPath = normalizedRoots.Count switch
            {
                0 => string.Empty,
                1 => normalizedRoots[0],
                _ => string.Join(" · ", normalizedRoots)
            },
            ScanVersion = version,
            ShowHiddenDirectories = showHiddenDirectories
        };

        foreach (var normalizedRoot in normalizedRoots)
        {
            ScanSingleRootIntoSnapshot(normalizedRoot, showHiddenDirectories, ignoredDirectoryNames, snapshot);
        }

        snapshot.Exists = snapshot.Libraries.Any(l => l.Exists);
        snapshot.HasRootDoc = snapshot.Libraries.Any(l => l.HasRootDoc);
        snapshot.RootDocPath = snapshot.Libraries.FirstOrDefault(l => l.HasRootDoc)?.RootDocPath;
        snapshot.ScanElapsedMs = sw.ElapsedMilliseconds;
        return snapshot;
    }

    private static string GetLibraryDisplayName(string normalizedRoot)
    {
        string name = Path.GetFileName(normalizedRoot);
        return string.IsNullOrEmpty(name) ? normalizedRoot : name;
    }

    private void ScanSingleRootIntoSnapshot(
        string normalizedRoot,
        bool showHiddenDirectories,
        IReadOnlyCollection<string> ignoredDirectoryNames,
        LibrarySnapshot snapshot)
    {
        string libraryName = GetLibraryDisplayName(normalizedRoot);
        var libSummary = new LibraryRootSummary
        {
            RootPath = normalizedRoot,
            Name = libraryName,
            Exists = Directory.Exists(normalizedRoot)
        };
        snapshot.Libraries.Add(libSummary);

        if (!libSummary.Exists)
            return;

        // Locate root doc (prefer 图片说明.md, fallback 图片说明.txt)
        string rootDocMd = Path.Combine(normalizedRoot, "图片说明.md");
        string rootDocTxt = Path.Combine(normalizedRoot, "图片说明.txt");
        if (File.Exists(rootDocMd))
        {
            libSummary.HasRootDoc = true;
            libSummary.RootDocPath = rootDocMd;
        }
        else if (File.Exists(rootDocTxt))
        {
            libSummary.HasRootDoc = true;
            libSummary.RootDocPath = rootDocTxt;
        }

        Dictionary<string, string>? localRootDescriptions = null;
        if (libSummary.RootDocPath is not null)
        {
            localRootDescriptions = ParseRootIndexDescriptions(libSummary.RootDocPath);
            foreach (var kv in localRootDescriptions)
            {
                snapshot.RootProjectDescriptions.TryAdd(kv.Key, kv.Value);
            }
        }

        // Index root-level files
        try
        {
            foreach (var filePath in Directory.EnumerateFiles(normalizedRoot))
            {
                string fileName = Path.GetFileName(filePath);
                snapshot.AllFilesByRelPath.TryAdd(fileName, filePath);
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (SupportedImageExtensions.Contains(ext))
                {
                    var asset = BuildAssetItem(normalizedRoot, libraryName, $"{normalizedRoot}|(根目录)", "(根目录)", filePath, fileName, fileName, string.Empty);
                    AddAssetToSnapshot(snapshot, libSummary, asset);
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

            string projectKey = $"{normalizedRoot}|{projectName}";
            var project = new ProjectSummary
            {
                Key = projectKey,
                LibraryRoot = normalizedRoot,
                LibraryName = libraryName,
                Name = projectName,
                AbsolutePath = projectDir,
                IsHiddenOrIgnored = isIgnored,
                RootDescription = localRootDescriptions is not null && localRootDescriptions.TryGetValue(projectName, out var desc) ? desc : string.Empty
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
                libraryName,
                projectKey,
                projectDir,
                projectName,
                projectDir,
                showHiddenDirectories,
                ignoredDirectoryNames,
                snapshot,
                libSummary,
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
                        libSummary.DocumentedCount++;
                        snapshot.TotalDocumented++;
                    }
                }
            }

            snapshot.Projects.Add(project);
            libSummary.ProjectCount++;
        }
    }

    private List<FolderNode> ScanDirectoryRecursive(
        string libraryRoot,
        string libraryName,
        string projectKey,
        string projectRoot,
        string projectName,
        string currentDir,
        bool showHiddenDirectories,
        IReadOnlyCollection<string> ignoredDirectoryNames,
        LibrarySnapshot snapshot,
        LibraryRootSummary libSummary,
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
            snapshot.AllFilesByRelPath.TryAdd(relFromRoot, filePath);

            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            if (!SupportedImageExtensions.Contains(ext))
                continue;

            string relFromProject = Path.GetRelativePath(projectRoot, filePath).Replace('\\', '/');
            var asset = BuildAssetItem(libraryRoot, libraryName, projectKey, projectName, filePath, relFromRoot, relFromProject, currentSubRel);
            AddAssetToSnapshot(snapshot, libSummary, asset);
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
                libraryName,
                projectKey,
                projectRoot,
                projectName,
                subDir,
                showHiddenDirectories,
                ignoredDirectoryNames,
                snapshot,
                libSummary,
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
        string libraryName,
        string projectKey,
        string projectName,
        string filePath,
        string relFromRoot,
        string relFromProject,
        string subfolder)
    {
        var fi = new FileInfo(filePath);
        var header = ImageHeaderReader.ReadFromFile(filePath);
        string ext = fi.Extension.ToLowerInvariant();
        string id = ComputeStableAssetId($"{libraryRoot}|{relFromRoot}");

        return new AssetItem
        {
            Id = id,
            LibraryRoot = libraryRoot,
            LibraryName = libraryName,
            ProjectKey = projectKey,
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

    private static void AddAssetToSnapshot(LibrarySnapshot snapshot, LibraryRootSummary libSummary, AssetItem asset)
    {
        snapshot.Assets.Add(asset);
        snapshot.AssetsById[asset.Id] = asset;
        snapshot.AssetsByAbsPath[asset.AbsolutePath] = asset;
        snapshot.TotalImages++;
        if (asset.IsAnimated) snapshot.TotalAnimated++;
        snapshot.FormatCounts[asset.Format] = snapshot.FormatCounts.GetValueOrDefault(asset.Format) + 1;

        libSummary.ImageCount++;
        if (asset.IsAnimated) libSummary.AnimatedCount++;
        libSummary.FormatCounts[asset.Format] = libSummary.FormatCounts.GetValueOrDefault(asset.Format) + 1;
    }
}
