using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Markdig;

namespace MeishuGuanli.Core;

public sealed record ExpandedPathCandidate(
    string DisplayText,
    string NormalizedPath,
    string AbsolutePath,
    bool Exists,
    bool IsDirectory,
    bool IsAbsoluteSource,
    bool IsImage);

public static partial class MarkdownService
{
    private const int MaxExpansionCount = 64;

    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UsePipeTables()
        .UseGridTables()
        .UseTaskLists()
        .UseAutoLinks()
        .UseEmphasisExtras()
        .Build();

    private static readonly HashSet<string> KnownFileExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".gif", ".jpg", ".jpeg", ".webp", ".bmp",
        ".py", ".txt", ".md", ".json", ".hex", ".mp4", ".mkv", ".wav", ".ogg",
        ".cs", ".shader", ".aseprite", ".ase", ".psd", ".svg", ".csv", ".yaml", ".yml", ".bat", ".ps1"
    };

    [GeneratedRegex(@"^\|?[\s:\-]+\|[\s:\-\|]+$", RegexOptions.Compiled)]
    private static partial Regex TableSeparatorRegex();

    [GeneratedRegex(@"^([^\s\\/:*?""<>|]+)[\\/]\s+(.+?)\s*$", RegexOptions.Compiled)]
    private static partial Regex RootFolderEntryRegex();

    [GeneratedRegex(@"\{([^{}]+)\}", RegexOptions.Compiled)]
    private static partial Regex BraceGroupRegex();

    [GeneratedRegex(@"(\d+)\.\.(\d+)", RegexOptions.Compiled)]
    private static partial Regex IntegerRangeRegex();

    [GeneratedRegex(@"^[A-Za-z]:[\\/]", RegexOptions.Compiled)]
    private static partial Regex WindowsAbsolutePathRegex();

    [GeneratedRegex(@"^(?<prefix>.*?)(?<start>\d+)~(?<end>\d+)(?<rest>.*)$", RegexOptions.Compiled)]
    private static partial Regex TildeRangeWildcardRegex();

    [GeneratedRegex(@"<thead\b[^>]*>\s*<tr\b[^>]*>(\s*<th\b[^>]*>\s*</th>\s*)+</tr>\s*</thead>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled)]
    private static partial Regex EmptyTheadRegex();

    [GeneratedRegex(@"<(tr|li|p|h[1-6]|blockquote)\b[^>]*>.*?</\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled)]
    private static partial Regex BlockSegmentRegex();

    [GeneratedRegex(@"<pre\b[^>]*>.*?</pre>|<img\b[^>]*>|<a\b[^>]*>.*?</a>|<code\b[^>]*>.*?</code>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled)]
    private static partial Regex InlineElementRegex();

    [GeneratedRegex(@"\bsrc\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex SrcAttrRegex();

    [GeneratedRegex(@"\balt\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex AltAttrRegex();

    [GeneratedRegex(@"\bhref\s*=\s*""([^""]*)""", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex HrefAttrRegex();

    [GeneratedRegex(@"`([^`]+)`", RegexOptions.Compiled)]
    private static partial Regex BacktickCodeRegex();

    [GeneratedRegex(@"!\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled)]
    private static partial Regex MarkdownImageRegex();

    public static string PreprocessMarkdown(string markdown, bool isRootDoc = false)
    {
        string normalized = TextEncodingHelper.NormalizeLineEndings(markdown);
        if (isRootDoc)
            normalized = PreprocessRootIndexMarkdown(normalized);

        return FixHeaderlessPipeTables(normalized);
    }

    private static string PreprocessRootIndexMarkdown(string text)
    {
        var lines = text.Split('\n');
        var sb = new StringBuilder(text.Length + 256);
        bool inProjectTable = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            var m = RootFolderEntryRegex().Match(line);
            if (m.Success)
            {
                if (!inProjectTable)
                {
                    sb.AppendLine();
                    sb.AppendLine("| 项目目录 | 说明摘要 |");
                    sb.AppendLine("|---|---|");
                    inProjectTable = true;
                }
                string folder = m.Groups[1].Value.Trim();
                string desc = m.Groups[2].Value.Trim().Replace("|", "\\|");
                // Make mentions of 图片说明.md / 图片说明.txt inside description clickable as code if needed
                sb.AppendLine($"| `{folder}/` | {desc} |");
            }
            else
            {
                if (inProjectTable)
                {
                    sb.AppendLine();
                    inProjectTable = false;
                }

                if (i == 0 && !line.TrimStart().StartsWith('#') && !string.IsNullOrWhiteSpace(line))
                {
                    sb.AppendLine($"# {line.Trim()}");
                }
                else
                {
                    // Wrap bare 图片位置清单.txt in backticks so it becomes a clickable chip
                    string enriched = line.Replace("图片位置清单.txt", "`图片位置清单.txt`", StringComparison.Ordinal);
                    sb.AppendLine(enriched);
                }
            }
        }

        return sb.ToString();
    }

    public static string FixHeaderlessPipeTables(string text)
    {
        var lines = text.Split('\n');
        var output = new List<string>(lines.Length + 16);
        bool inFence = false;
        int i = 0;

        while (i < lines.Length)
        {
            string trimmed = lines[i].Trim();
            if (trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                inFence = !inFence;
                output.Add(lines[i]);
                i++;
                continue;
            }

            if (!inFence && IsPipeTableLine(trimmed))
            {
                // Collect contiguous pipe lines
                int start = i;
                while (i < lines.Length && IsPipeTableLine(lines[i].Trim()))
                    i++;

                int count = i - start;
                bool hasSeparator = count >= 2 && TableSeparatorRegex().IsMatch(lines[start + 1].Trim());
                if (!hasSeparator)
                {
                    int cols = CountPipeColumns(lines[start].Trim());
                    if (cols >= 2)
                    {
                        if (output.Count > 0 && !string.IsNullOrWhiteSpace(output[^1]))
                            output.Add(string.Empty);

                        output.Add("|" + string.Concat(Enumerable.Repeat("  |", cols)));
                        output.Add("|" + string.Concat(Enumerable.Repeat("---|", cols)));
                    }
                }

                for (int k = start; k < i; k++)
                    output.Add(lines[k]);
                continue;
            }

            output.Add(lines[i]);
            i++;
        }

        return string.Join('\n', output);
    }

    private static bool IsPipeTableLine(string trimmed)
    {
        if (!trimmed.StartsWith('|') || !trimmed.EndsWith('|'))
            return false;
        int pipeCount = 0;
        foreach (char c in trimmed)
        {
            if (c == '|') pipeCount++;
        }
        return pipeCount >= 3;
    }

    private static int CountPipeColumns(string trimmed)
    {
        string inner = trimmed.Trim('|');
        return inner.Split('|').Length;
    }

    public static bool LooksLikePathToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        string t = token.Trim();
        if (t.Length < 2 || t.Length > 320)
            return false;

        if (t.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            t.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return false;

        // Ignore obvious code expressions / CLI flags / key=val / slash commands / bare extensions
        if (t.Contains('=') || t.Contains('(') || t.Contains(')') || t.Contains(" --") || t.StartsWith("--"))
            return false;

        // Ignore slash commands like "/image"
        if (t.StartsWith('/') && !t[1..].Contains('/') && !HasKnownFileExtension(t))
            return false;

        // Ignore bare extensions like ".mp4" or ".png"
        if (t.StartsWith('.') && !t.Contains('/') && !t.Contains('\\'))
            return false;

        // Ignore unit expressions with spaces around slash or Chinese units (e.g. "2.800 px/格", "75~80 ms/帧", "run.png / idle.png")
        if (!WindowsAbsolutePathRegex().IsMatch(t) && (t.Contains(" / ") || t.Contains("px/") || t.Contains("ms/") || t.Contains(" -> ") || t.Contains("→")))
            return false;

        if (WindowsAbsolutePathRegex().IsMatch(t))
            return true;

        // Suffix shorthand like -480x270.png, -512.png, -18c.png, -whitebg.png
        if (t.StartsWith('-') && HasKnownFileExtension(t))
            return true;

        if (t.EndsWith('/') || t.EndsWith('\\'))
            return !t.Contains(' ');

        if (HasKnownFileExtension(t))
            return !t.Contains(' ');

        // Contains path separator and no whitespace
        if ((t.Contains('/') || t.Contains('\\')) && !t.Contains(' '))
        {
            // Avoid ratios like 28/72 or 53/56 or 3/4/5
            if (Regex.IsMatch(t, @"^\d+(/\d+)+$"))
                return false;
            return true;
        }

        return false;
    }

    private static bool HasKnownFileExtension(string token)
    {
        // Strip trailing brace or check extension at end
        string cleaned = token.TrimEnd('/', '\\');
        int lastDot = cleaned.LastIndexOf('.');
        if (lastDot < 0 || lastDot == cleaned.Length - 1)
            return false;
        string ext = cleaned[lastDot..];
        return KnownFileExtensions.Contains(ext);
    }

    public static List<ExpandedPathCandidate> ExpandShorthandPaths(
        string rawToken,
        string baseDir,
        string? lastDirRel = null,
        string? lastFileRel = null)
    {
        var results = new List<ExpandedPathCandidate>();
        string token = rawToken.Trim();
        if (string.IsNullOrEmpty(token))
            return results;

        // Decode URI escapes if present (e.g. %20)
        string unescaped = SafeUnescape(token);
        bool isAbsSource = WindowsAbsolutePathRegex().IsMatch(unescaped);

        // 1) Suffix shorthand starting with '-' (e.g. "-480x270.png", "-512.png", "-game-54.png", "-18c.png", "-whitebg.png")
        if (!isAbsSource && unescaped.StartsWith('-') && !string.IsNullOrEmpty(lastFileRel))
        {
            var resolvedSuffix = ResolveSuffixShorthand(unescaped, baseDir, lastFileRel);
            results.Add(resolvedSuffix);
            return results;
        }

        // 2) Wildcard / tilde shorthand like "prompts/01~04-*.txt"
        if (!isAbsSource && (unescaped.Contains('*') || unescaped.Contains('~')))
        {
            var wildcardMatches = ResolveWildcardPattern(unescaped, baseDir, lastDirRel);
            if (wildcardMatches.Count > 0)
                return wildcardMatches;
        }

        // 3) Expand braces {a,b} (cartesian for multiple groups) and integer ranges 1..6
        var expandedStrings = ExpandBracesAndRanges(unescaped);

        foreach (string candidateRaw in expandedStrings)
        {
            var item = ResolveSingleCandidate(candidateRaw, baseDir, lastDirRel, isAbsSource);
            results.Add(item);
        }

        return results;
    }

    public static List<string> ExpandBracesAndRanges(string pattern)
    {
        var stage1 = ExpandBracesRecursive(pattern);
        var final = new List<string>();
        foreach (var s in stage1)
        {
            foreach (var r in ExpandIntegerRanges(s))
            {
                final.Add(r);
                if (final.Count >= MaxExpansionCount)
                    return final;
            }
        }
        return final;
    }

    private static List<string> ExpandBracesRecursive(string input)
    {
        var queue = new Queue<string>();
        queue.Enqueue(input);
        var result = new List<string>();

        while (queue.Count > 0 && result.Count < MaxExpansionCount)
        {
            string current = queue.Dequeue();
            var m = BraceGroupRegex().Match(current);
            if (!m.Success)
            {
                result.Add(current);
                continue;
            }

            string prefix = current[..m.Index];
            string suffix = current[(m.Index + m.Length)..];
            string[] options = m.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (options.Length == 0)
            {
                result.Add(current);
                continue;
            }

            foreach (var opt in options)
            {
                queue.Enqueue(prefix + opt + suffix);
                if (queue.Count + result.Count >= MaxExpansionCount * 2)
                    break;
            }
        }

        return result.Count > 0 ? result : [input];
    }

    private static List<string> ExpandIntegerRanges(string input)
    {
        var m = IntegerRangeRegex().Match(input);
        if (!m.Success)
            return [input];

        if (!int.TryParse(m.Groups[1].Value, out int start) || !int.TryParse(m.Groups[2].Value, out int end))
            return [input];

        if (end < start || end - start > MaxExpansionCount)
            return [input];

        string prefix = input[..m.Index];
        string suffix = input[(m.Index + m.Length)..];
        int padWidth = m.Groups[1].Value.Length > 1 && m.Groups[1].Value.StartsWith('0')
            ? m.Groups[1].Value.Length
            : 0;

        var list = new List<string>(end - start + 1);
        for (int n = start; n <= end; n++)
        {
            string numStr = padWidth > 0 ? n.ToString().PadLeft(padWidth, '0') : n.ToString();
            list.Add(prefix + numStr + suffix);
        }
        return list;
    }

    private static ExpandedPathCandidate ResolveSuffixShorthand(string suffix, string baseDir, string lastFileRel)
    {
        string normPrev = lastFileRel.Replace('\\', '/');
        int lastSlash = normPrev.LastIndexOf('/');
        string dirRel = lastSlash >= 0 ? normPrev[..lastSlash] : string.Empty;
        string fileName = lastSlash >= 0 ? normPrev[(lastSlash + 1)..] : normPrev;
        string stem = Path.GetFileNameWithoutExtension(fileName);

        // Try longest prefix first: stem + suffix, then progressively strip trailing "-segment"
        string probeStem = stem;
        while (!string.IsNullOrEmpty(probeStem))
        {
            string candidateRel = string.IsNullOrEmpty(dirRel)
                ? probeStem + suffix
                : $"{dirRel}/{probeStem}{suffix}";
            string candidateAbs = CombineNormalized(baseDir, candidateRel);
            if (File.Exists(candidateAbs))
            {
                return new ExpandedPathCandidate(
                    DisplayText: suffix,
                    NormalizedPath: candidateRel,
                    AbsolutePath: candidateAbs,
                    Exists: true,
                    IsDirectory: false,
                    IsAbsoluteSource: false,
                    IsImage: AssetScanner.IsSupportedImageExtension(Path.GetExtension(candidateAbs)));
            }

            int dashIdx = probeStem.LastIndexOf('-');
            if (dashIdx <= 0)
                break;
            probeStem = probeStem[..dashIdx];
        }

        // Fallback default when missing
        int fallbackDash = stem.LastIndexOf('-');
        string defaultStem = fallbackDash > 0 ? stem[..fallbackDash] : stem;
        string fallbackRel = string.IsNullOrEmpty(dirRel) ? defaultStem + suffix : $"{dirRel}/{defaultStem}{suffix}";
        string fallbackAbs = CombineNormalized(baseDir, fallbackRel);
        return new ExpandedPathCandidate(
            DisplayText: suffix,
            NormalizedPath: fallbackRel,
            AbsolutePath: fallbackAbs,
            Exists: File.Exists(fallbackAbs),
            IsDirectory: false,
            IsAbsoluteSource: false,
            IsImage: AssetScanner.IsSupportedImageExtension(Path.GetExtension(fallbackAbs)));
    }

    private static List<ExpandedPathCandidate> ResolveWildcardPattern(string pattern, string baseDir, string? lastDirRel)
    {
        var results = new List<ExpandedPathCandidate>();
        string norm = pattern.Replace('\\', '/');
        int slash = norm.LastIndexOf('/');
        string dirRel = slash >= 0 ? norm[..slash] : (lastDirRel ?? string.Empty);
        string filePattern = slash >= 0 ? norm[(slash + 1)..] : norm;

        string targetDir = string.IsNullOrEmpty(dirRel) ? baseDir : CombineNormalized(baseDir, dirRel);
        if (!Directory.Exists(targetDir))
            return results;

        // Convert e.g. "01~04-*.txt" into a regex
        var tildeMatch = TildeRangeWildcardRegex().Match(filePattern);
        Regex? matcher = null;
        if (tildeMatch.Success &&
            int.TryParse(tildeMatch.Groups["start"].Value, out int start) &&
            int.TryParse(tildeMatch.Groups["end"].Value, out int end) &&
            end >= start && end - start <= 30)
        {
            int pad = tildeMatch.Groups["start"].Value.Length;
            var alts = Enumerable.Range(start, end - start + 1)
                .Select(n => Regex.Escape(n.ToString().PadLeft(pad, '0')));
            string regexStr = "^" +
                              Regex.Escape(tildeMatch.Groups["prefix"].Value) +
                              "(" + string.Join('|', alts) + ")" +
                              Regex.Escape(tildeMatch.Groups["rest"].Value).Replace("\\*", ".*") +
                              "$";
            matcher = new Regex(regexStr, RegexOptions.IgnoreCase);
        }
        else if (filePattern.Contains('*'))
        {
            string regexStr = "^" + Regex.Escape(filePattern).Replace("\\*", ".*") + "$";
            matcher = new Regex(regexStr, RegexOptions.IgnoreCase);
        }

        if (matcher is null)
            return results;

        try
        {
            foreach (var file in Directory.EnumerateFiles(targetDir).OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase))
            {
                string name = Path.GetFileName(file);
                if (!matcher.IsMatch(name))
                    continue;
                string rel = string.IsNullOrEmpty(dirRel) ? name : $"{dirRel}/{name}";
                results.Add(new ExpandedPathCandidate(
                    DisplayText: rel,
                    NormalizedPath: rel,
                    AbsolutePath: file,
                    Exists: true,
                    IsDirectory: false,
                    IsAbsoluteSource: false,
                    IsImage: AssetScanner.IsSupportedImageExtension(Path.GetExtension(file))));
                if (results.Count >= MaxExpansionCount)
                    break;
            }
        }
        catch
        {
            // Ignore IO errors
        }

        return results;
    }

    private static ExpandedPathCandidate ResolveSingleCandidate(
        string candidateRaw,
        string baseDir,
        string? lastDirRel,
        bool isAbsSource)
    {
        if (isAbsSource)
        {
            string absClean = candidateRaw.TrimEnd();
            bool isDir = Directory.Exists(absClean);
            bool isFile = !isDir && File.Exists(absClean);
            string fullAbs = absClean;
            try { fullAbs = Path.GetFullPath(absClean); } catch { }
            return new ExpandedPathCandidate(
                DisplayText: candidateRaw,
                NormalizedPath: candidateRaw,
                AbsolutePath: fullAbs,
                Exists: isDir || isFile,
                IsDirectory: isDir || candidateRaw.EndsWith('\\') || candidateRaw.EndsWith('/'),
                IsAbsoluteSource: true,
                IsImage: isFile && AssetScanner.IsSupportedImageExtension(Path.GetExtension(fullAbs)));
        }

        string norm = candidateRaw.Replace('\\', '/').TrimStart('/');
        bool trailingSlash = norm.EndsWith('/');
        string trimmedNorm = norm.TrimEnd('/');

        // Direct path relative to baseDir
        string directAbs = CombineNormalized(baseDir, trimmedNorm);
        bool directDir = Directory.Exists(directAbs);
        bool directFile = !directDir && File.Exists(directAbs);

        if (directDir || directFile)
        {
            return new ExpandedPathCandidate(
                DisplayText: candidateRaw,
                NormalizedPath: trimmedNorm,
                AbsolutePath: directAbs,
                Exists: true,
                IsDirectory: directDir,
                IsAbsoluteSource: false,
                IsImage: directFile && AssetScanner.IsSupportedImageExtension(Path.GetExtension(directAbs)));
        }

        // If bare filename without slash and we have a preceding directory context in the same row/line, try inheriting it
        if (!trimmedNorm.Contains('/') && !string.IsNullOrEmpty(lastDirRel))
        {
            string inheritedRel = $"{lastDirRel.TrimEnd('/')}/{trimmedNorm}";
            string inheritedAbs = CombineNormalized(baseDir, inheritedRel);
            bool inhDir = Directory.Exists(inheritedAbs);
            bool inhFile = !inhDir && File.Exists(inheritedAbs);
            if (inhDir || inhFile)
            {
                return new ExpandedPathCandidate(
                    DisplayText: candidateRaw,
                    NormalizedPath: inheritedRel,
                    AbsolutePath: inheritedAbs,
                    Exists: true,
                    IsDirectory: inhDir,
                    IsAbsoluteSource: false,
                    IsImage: inhFile && AssetScanner.IsSupportedImageExtension(Path.GetExtension(inheritedAbs)));
            }
        }

        return new ExpandedPathCandidate(
            DisplayText: candidateRaw,
            NormalizedPath: trimmedNorm,
            AbsolutePath: directAbs,
            Exists: false,
            IsDirectory: trailingSlash,
            IsAbsoluteSource: false,
            IsImage: !trailingSlash && AssetScanner.IsSupportedImageExtension(Path.GetExtension(trimmedNorm)));
    }

    private static string CombineNormalized(string baseDir, string relPath)
    {
        string osRel = relPath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
        try
        {
            return Path.GetFullPath(Path.Combine(baseDir, osRel));
        }
        catch
        {
            return Path.Combine(baseDir, osRel);
        }
    }

    private static string SafeUnescape(string value)
    {
        try
        {
            return Uri.UnescapeDataString(value);
        }
        catch
        {
            return value;
        }
    }

    public static RenderedDocumentResult RenderDocument(
        string docPath,
        string targetKey,
        bool isRootDoc,
        LibrarySnapshot snapshot,
        string? projectName)
    {
        var result = new RenderedDocumentResult
        {
            TargetKey = targetKey,
            DocPath = docPath,
            DocFileName = Path.GetFileName(docPath)
        };

        if (!File.Exists(docPath))
        {
            result.HasDoc = false;
            return result;
        }

        result.HasDoc = true;
        var (rawText, encodingName) = TextEncodingHelper.ReadAllTextWithRetry(docPath);
        result.EncodingName = encodingName;

        string baseDir = Path.GetDirectoryName(docPath) ?? snapshot.RootPath;
        string? libraryRoot = ResolveLibraryRoot(docPath, snapshot);
        string preprocessed = PreprocessMarkdown(rawText, isRootDoc);
        string rawHtml = Markdown.ToHtml(preprocessed, Pipeline);

        // Remove empty <thead> rows generated by headerless pipe table fixer
        rawHtml = EmptyTheadRegex().Replace(rawHtml, string.Empty);

        int resolvedLinks = 0;
        int brokenLinks = 0;
        int embeddedImages = 0;

        // Post-process each semantic block so directory/file context stays scoped to the same table row or list item
        string processed = BlockSegmentRegex().Replace(rawHtml, blockMatch =>
        {
            string? lastDirRel = null;
            string? lastFileRel = null;

            return InlineElementRegex().Replace(blockMatch.Value, elemMatch =>
            {
                string tag = elemMatch.Value;

                if (tag.StartsWith("<pre", StringComparison.OrdinalIgnoreCase))
                    return tag;

                if (tag.StartsWith("<img", StringComparison.OrdinalIgnoreCase))
                {
                    return TransformImgTag(tag, baseDir, snapshot, ref embeddedImages, ref brokenLinks, ref lastDirRel, ref lastFileRel);
                }

                if (tag.StartsWith("<a", StringComparison.OrdinalIgnoreCase))
                {
                    return TransformAnchorTag(tag, baseDir, libraryRoot, snapshot, projectName, ref resolvedLinks, ref brokenLinks, ref lastDirRel, ref lastFileRel);
                }

                if (tag.StartsWith("<code", StringComparison.OrdinalIgnoreCase))
                {
                    return TransformCodeTag(tag, baseDir, libraryRoot, snapshot, projectName, isRootDoc, ref resolvedLinks, ref brokenLinks, ref lastDirRel, ref lastFileRel);
                }

                return tag;
            });
        });

        // Wrap tables for horizontal scroll
        processed = processed
            .Replace("<table>", "<div class=\"md-table-wrap\"><table>", StringComparison.OrdinalIgnoreCase)
            .Replace("</table>", "</table></div>", StringComparison.OrdinalIgnoreCase);

        result.Html = processed;
        result.ResolvedLinkCount = resolvedLinks;
        result.BrokenLinkCount = brokenLinks;
        result.EmbeddedImageCount = embeddedImages;
        return result;
    }

    private static string TransformImgTag(
        string imgHtml,
        string baseDir,
        LibrarySnapshot snapshot,
        ref int embeddedImages,
        ref int brokenLinks,
        ref string? lastDirRel,
        ref string? lastFileRel)
    {
        var srcMatch = SrcAttrRegex().Match(imgHtml);
        if (!srcMatch.Success)
            return imgHtml;

        string rawSrc = WebUtility.HtmlDecode(srcMatch.Groups[1].Value).Trim();
        string alt = AltAttrRegex().Match(imgHtml) is { Success: true } am
            ? WebUtility.HtmlDecode(am.Groups[1].Value)
            : string.Empty;

        if (rawSrc.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            rawSrc.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return imgHtml;
        }

        var candidates = ExpandShorthandPaths(rawSrc, baseDir, lastDirRel, lastFileRel);
        var item = candidates.FirstOrDefault();
        if (item is null || !item.Exists || item.IsDirectory)
        {
            brokenLinks++;
            string safePath = WebUtility.HtmlEncode(rawSrc);
            return $"<div class=\"md-broken-img\"><span class=\"md-broken-badge\">图片已移动或不存在（历史记录）</span><code>{safePath}</code></div>";
        }

        UpdateContext(item, ref lastDirRel, ref lastFileRel);
        embeddedImages++;

        if (snapshot.AssetsByAbsPath.TryGetValue(item.AbsolutePath, out var asset))
        {
            string url = $"/asset/raw?id={Uri.EscapeDataString(asset.Id)}&v={asset.LastWriteTicks}";
            string dimBadge = asset.Width > 0 && asset.Height > 0 ? $"{asset.Width}×{asset.Height}" : asset.Format;
            string animTag = asset.IsAnimated ? $"<span class=\"md-anim-pill\">{WebUtility.HtmlEncode(asset.Format)} {asset.FrameCount}帧</span>" : string.Empty;
            string caption = !string.IsNullOrEmpty(alt) ? alt : asset.ProjectRelativePath;
            string pixelClass = (asset.Width <= 512 && asset.Height <= 512) || asset.IsAnimated ? "pixel-crisp" : "smooth-img";

            return $"""
                <figure class="md-img-card" data-asset-id="{WebUtility.HtmlEncode(asset.Id)}" data-abs-path="{WebUtility.HtmlEncode(asset.AbsolutePath)}">
                  <div class="md-img-stage">
                    <img src="{url}" alt="{WebUtility.HtmlEncode(caption)}" class="{pixelClass}" loading="lazy" data-action="preview-asset" data-asset-id="{WebUtility.HtmlEncode(asset.Id)}" />
                    <div class="md-img-overlay">
                      <button type="button" class="md-img-btn" data-action="preview-asset" data-asset-id="{WebUtility.HtmlEncode(asset.Id)}" title="右侧放大预览">预览</button>
                      <button type="button" class="md-img-btn primary" data-action="locate-file" data-abs-path="{WebUtility.HtmlEncode(asset.AbsolutePath)}" title="在资源管理器中定位高亮">定位文件</button>
                    </div>
                  </div>
                  <figcaption class="md-img-caption">
                    <span class="md-img-name">{WebUtility.HtmlEncode(caption)}</span>
                    <span class="md-img-meta">{animTag}<span class="md-dim-pill">{WebUtility.HtmlEncode(dimBadge)}</span></span>
                  </figcaption>
                </figure>
                """;
        }

        // File exists on disk outside scanned assets (e.g. hidden dir when hidden is off)
        return $"""
            <div class="md-path-group">
              <span class="md-chip file-chip" data-action="locate-file" data-abs-path="{WebUtility.HtmlEncode(item.AbsolutePath)}" title="{WebUtility.HtmlEncode(item.AbsolutePath)}">
                <span class="chip-label">{WebUtility.HtmlEncode(rawSrc)}</span>
              </span>
            </div>
            """;
    }

    private static string? ResolveLibraryRoot(string docPath, LibrarySnapshot snapshot)
    {
        string? matched = null;
        foreach (var lib in snapshot.Libraries)
        {
            if (string.IsNullOrEmpty(lib.RootPath))
                continue;
            if (docPath.StartsWith(lib.RootPath, StringComparison.OrdinalIgnoreCase) &&
                (docPath.Length == lib.RootPath.Length || docPath[lib.RootPath.Length] == Path.DirectorySeparatorChar || docPath[lib.RootPath.Length] == Path.AltDirectorySeparatorChar))
            {
                if (matched is null || lib.RootPath.Length > matched.Length)
                    matched = lib.RootPath;
            }
        }
        return matched;
    }

    private static string TransformAnchorTag(
        string anchorHtml,
        string baseDir,
        string? libraryRoot,
        LibrarySnapshot snapshot,
        string? projectName,
        ref int resolvedLinks,
        ref int brokenLinks,
        ref string? lastDirRel,
        ref string? lastFileRel)
    {
        var hrefMatch = HrefAttrRegex().Match(anchorHtml);
        if (!hrefMatch.Success)
            return anchorHtml;

        string rawHref = WebUtility.HtmlDecode(hrefMatch.Groups[1].Value).Trim();
        int gt = anchorHtml.IndexOf('>');
        int endTag = anchorHtml.LastIndexOf("</a>", StringComparison.OrdinalIgnoreCase);
        string innerHtml = (gt >= 0 && endTag > gt) ? anchorHtml[(gt + 1)..endTag] : rawHref;

        if (rawHref.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            rawHref.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            resolvedLinks++;
            return $"<a href=\"#\" class=\"md-ext-link\" data-action=\"open-external\" data-url=\"{WebUtility.HtmlEncode(rawHref)}\" title=\"在默认浏览器打开：{WebUtility.HtmlEncode(rawHref)}\">{innerHtml} ↗</a>";
        }

        if (rawHref.StartsWith('#'))
            return anchorHtml;

        var candidates = ExpandShorthandPaths(rawHref, baseDir, lastDirRel, lastFileRel);
        var item = candidates.FirstOrDefault();
        if (item is null || !item.Exists)
        {
            brokenLinks++;
            return $"<span class=\"md-chip broken-chip\" title=\"文件已移动或不存在：{WebUtility.HtmlEncode(rawHref)}\">{innerHtml} <span class=\"broken-tag\">已失效</span></span>";
        }

        UpdateContext(item, ref lastDirRel, ref lastFileRel);
        resolvedLinks++;
        return RenderChipHtml(item, innerHtml, isRawHtmlLabel: true, snapshot, libraryRoot, projectName, isRootDoc: false);
    }

    private static string TransformCodeTag(
        string codeHtml,
        string baseDir,
        string? libraryRoot,
        LibrarySnapshot snapshot,
        string? projectName,
        bool isRootDoc,
        ref int resolvedLinks,
        ref int brokenLinks,
        ref string? lastDirRel,
        ref string? lastFileRel)
    {
        int gt = codeHtml.IndexOf('>');
        int endTag = codeHtml.LastIndexOf("</code>", StringComparison.OrdinalIgnoreCase);
        if (gt < 0 || endTag <= gt)
            return codeHtml;

        string rawText = WebUtility.HtmlDecode(codeHtml[(gt + 1)..endTag]).Trim();
        if (!LooksLikePathToken(rawText))
            return codeHtml;

        var candidates = ExpandShorthandPaths(rawText, baseDir, lastDirRel, lastFileRel);
        if (candidates.Count == 0)
            return codeHtml;

        // Secondary unique lookup inside current project or sibling project folders for bare references like
        // "03-platform-kit-raw.png", "sky-480x270-crisp/plate.png", or "small-mob\"
        for (int idx = 0; idx < candidates.Count; idx++)
        {
            var cand = candidates[idx];
            if (cand.Exists || cand.IsAbsoluteSource)
                continue;

            var resolved = TryUniqueProjectOrSiblingLookup(cand, snapshot, libraryRoot, projectName);
            if (resolved is not null)
                candidates[idx] = resolved;
        }

        // If none exist: only render broken-link chip for explicit paths (absolute drive path, suffix shorthand, or explicit multi-segment relative path)
        // Bare prose filenames like "run.png" or "hibit_plate.py" that don't exist in this project stay clean inline <code>.
        bool anyExists = candidates.Any(c => c.Exists);
        bool isExplicitBrokenPath = WindowsAbsolutePathRegex().IsMatch(rawText) ||
                                    rawText.Contains('/') || rawText.Contains('\\') ||
                                    rawText.StartsWith('-');

        if (!anyExists && !isExplicitBrokenPath)
            return codeHtml;

        var sb = new StringBuilder();
        bool multiple = candidates.Count > 1;
        if (multiple)
            sb.Append("<span class=\"md-chip-group\">");

        foreach (var item in candidates)
        {
            if (item.Exists)
            {
                UpdateContext(item, ref lastDirRel, ref lastFileRel);
                resolvedLinks++;
                string label = multiple ? Path.GetFileName(item.NormalizedPath.TrimEnd('/')) : item.DisplayText;
                if (string.IsNullOrEmpty(label)) label = item.DisplayText;
                sb.Append(RenderChipHtml(item, label, isRawHtmlLabel: false, snapshot, libraryRoot, projectName, isRootDoc));
            }
            else
            {
                brokenLinks++;
                string title = $"文件已移动或不存在（历史记录）：{item.AbsolutePath}";
                sb.Append($"<span class=\"md-chip broken-chip\" title=\"{WebUtility.HtmlEncode(title)}\"><span class=\"chip-text\">{WebUtility.HtmlEncode(item.DisplayText)}</span><span class=\"broken-tag\">已移动/不存在</span></span>");
            }
        }

        if (multiple)
            sb.Append("</span>");

        return sb.ToString();
    }

    private static ProjectSummary? FindProject(LibrarySnapshot snapshot, string? libraryRoot, string name)
    {
        if (!string.IsNullOrEmpty(libraryRoot))
        {
            var exact = snapshot.Projects.FirstOrDefault(p =>
                string.Equals(p.LibraryRoot, libraryRoot, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            if (exact is not null)
                return exact;
        }
        return snapshot.Projects.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private static ExpandedPathCandidate? TryUniqueProjectOrSiblingLookup(
        ExpandedPathCandidate cand,
        LibrarySnapshot snapshot,
        string? libraryRoot,
        string? projectName)
    {
        string norm = cand.NormalizedPath.Replace('\\', '/').Trim('/');
        if (string.IsNullOrEmpty(norm))
            return null;

        // Sibling project folder mention like `small-mob\`
        if (cand.IsDirectory && !norm.Contains('/'))
        {
            var sibling = FindProject(snapshot, libraryRoot, norm);
            if (sibling is not null)
            {
                return new ExpandedPathCandidate(
                    DisplayText: cand.DisplayText,
                    NormalizedPath: sibling.Name,
                    AbsolutePath: sibling.AbsolutePath,
                    Exists: true,
                    IsDirectory: true,
                    IsAbsoluteSource: false,
                    IsImage: false);
            }
        }

        if (!cand.IsDirectory && !string.IsNullOrEmpty(projectName))
        {
            string suffixWithSlash = "/" + norm;
            string prefix = projectName + "/";
            string? matchedAbs = null;
            string? matchedRel = null;
            int matchCount = 0;

            if (!string.IsNullOrEmpty(libraryRoot))
            {
                foreach (var a in snapshot.Assets)
                {
                    if (!string.Equals(a.LibraryRoot, libraryRoot, StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(a.ProjectName, projectName, StringComparison.OrdinalIgnoreCase))
                        continue;
                    string projRel = a.ProjectRelativePath;
                    if (projRel.Equals(norm, StringComparison.OrdinalIgnoreCase) ||
                        projRel.EndsWith(suffixWithSlash, StringComparison.OrdinalIgnoreCase))
                    {
                        matchedAbs = a.AbsolutePath;
                        matchedRel = projRel;
                        matchCount++;
                        if (matchCount > 1)
                            break;
                    }
                }
            }

            if (matchCount == 0)
            {
                foreach (var kv in snapshot.AllFilesByRelPath)
                {
                    if (!kv.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        continue;
                    string projRel = kv.Key[prefix.Length..];
                    if (projRel.Equals(norm, StringComparison.OrdinalIgnoreCase) ||
                        projRel.EndsWith(suffixWithSlash, StringComparison.OrdinalIgnoreCase))
                    {
                        matchedAbs = kv.Value;
                        matchedRel = projRel;
                        matchCount++;
                        if (matchCount > 1)
                            break;
                    }
                }
            }

            if (matchCount == 1 && matchedAbs is not null && matchedRel is not null)
            {
                return new ExpandedPathCandidate(
                    DisplayText: cand.DisplayText,
                    NormalizedPath: matchedRel,
                    AbsolutePath: matchedAbs,
                    Exists: true,
                    IsDirectory: false,
                    IsAbsoluteSource: false,
                    IsImage: AssetScanner.IsSupportedImageExtension(Path.GetExtension(matchedAbs)));
            }
        }

        return null;
    }

    private static string RenderChipHtml(
        ExpandedPathCandidate item,
        string label,
        bool isRawHtmlLabel,
        LibrarySnapshot snapshot,
        string? libraryRoot,
        string? projectName,
        bool isRootDoc)
    {
        string safeLabel = isRawHtmlLabel ? label : WebUtility.HtmlEncode(label);
        string safeAbs = WebUtility.HtmlEncode(item.AbsolutePath);

        if (item.IsDirectory)
        {
            // Check if this is a project folder in root doc or subfolder inside current project
            string navProject = projectName ?? string.Empty;
            string navProjectKey = string.Empty;
            string navSub = string.Empty;
            bool canNavigateInApp = false;

            if (isRootDoc)
            {
                string folderName = Path.GetFileName(item.AbsolutePath.TrimEnd('\\', '/'));
                var rootProj = FindProject(snapshot, libraryRoot, folderName);
                if (rootProj is not null)
                {
                    navProject = rootProj.Name;
                    navProjectKey = rootProj.Key;
                    canNavigateInApp = true;
                }
            }
            else if (!string.IsNullOrEmpty(projectName))
            {
                var proj = FindProject(snapshot, libraryRoot, projectName);
                if (proj is not null && item.AbsolutePath.StartsWith(proj.AbsolutePath, StringComparison.OrdinalIgnoreCase))
                {
                    navProject = proj.Name;
                    navProjectKey = proj.Key;
                    navSub = Path.GetRelativePath(proj.AbsolutePath, item.AbsolutePath).Replace('\\', '/');
                    if (navSub == ".") navSub = string.Empty;
                    canNavigateInApp = true;
                }
                else
                {
                    // Could be an absolute path pointing to another project in the library (e.g. D:\meishu max\small-mob\)
                    var otherProj = snapshot.Projects.FirstOrDefault(p =>
                        string.Equals(p.AbsolutePath.TrimEnd('\\'), item.AbsolutePath.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase));
                    if (otherProj is not null)
                    {
                        navProject = otherProj.Name;
                        navProjectKey = otherProj.Key;
                        navSub = string.Empty;
                        canNavigateInApp = true;
                    }
                }
            }

            if (canNavigateInApp)
            {
                string keyAttr = string.IsNullOrEmpty(navProjectKey) ? string.Empty : $" data-project-key=\"{WebUtility.HtmlEncode(navProjectKey)}\"";
                return $"""
                    <span class="md-chip dir-chip" title="点击进入目录视图：{safeAbs}">
                      <button type="button" class="chip-main" data-action="open-folder-view" data-project="{WebUtility.HtmlEncode(navProject)}"{keyAttr} data-subfolder="{WebUtility.HtmlEncode(navSub)}">📁 {safeLabel}</button>
                      <button type="button" class="chip-locate" data-action="open-folder" data-abs-path="{safeAbs}" title="在资源管理器中打开文件夹">↗</button>
                    </span>
                    """;
            }

            return $"""
                <span class="md-chip dir-chip" title="打开文件夹：{safeAbs}">
                  <button type="button" class="chip-main" data-action="open-folder" data-abs-path="{safeAbs}">📁 {safeLabel}</button>
                </span>
                """;
        }

        if (item.IsImage && snapshot.AssetsByAbsPath.TryGetValue(item.AbsolutePath, out var asset))
        {
            string safeId = WebUtility.HtmlEncode(asset.Id);
            string animTag = asset.IsAnimated ? " 🎞" : string.Empty;
            return $"""
                <span class="md-chip img-chip" data-asset-id="{safeId}" title="{safeAbs} ({asset.Width}×{asset.Height})">
                  <button type="button" class="chip-main" data-action="preview-asset" data-asset-id="{safeId}" data-hover-asset="{safeId}">🖼 {safeLabel}{animTag}</button>
                  <button type="button" class="chip-locate" data-action="locate-file" data-abs-path="{safeAbs}" title="在资源管理器中定位高亮">⌖</button>
                </span>
                """;
        }

        // Non-image file (e.g. .py, .txt, .mp4, .mkv, .json, .hex)
        return $"""
            <span class="md-chip file-chip" title="{safeAbs}">
              <button type="button" class="chip-main" data-action="locate-file" data-abs-path="{safeAbs}">📄 {safeLabel}</button>
              <button type="button" class="chip-locate" data-action="open-default" data-abs-path="{safeAbs}" title="使用默认程序打开">↗</button>
            </span>
            """;
    }

    private static void UpdateContext(ExpandedPathCandidate item, ref string? lastDirRel, ref string? lastFileRel)
    {
        if (item.IsAbsoluteSource)
            return;

        string norm = item.NormalizedPath.Replace('\\', '/').TrimEnd('/');
        if (item.IsDirectory)
        {
            lastDirRel = norm;
        }
        else
        {
            lastFileRel = norm;
            int slash = norm.LastIndexOf('/');
            if (slash > 0)
                lastDirRel = norm[..slash];
        }
    }

    public static Dictionary<string, DocAssetMetadata> ExtractAssetDescriptions(string docPath, string projectDir)
    {
        var map = new Dictionary<string, DocAssetMetadata>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(docPath))
            return map;

        try
        {
            var (text, _) = TextEncodingHelper.ReadAllTextWithRetry(docPath);
            var lines = text.Split('\n');
            bool inFence = false;

            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.StartsWith("```", StringComparison.Ordinal))
                {
                    inFence = !inFence;
                    continue;
                }
                if (inFence || string.IsNullOrWhiteSpace(line))
                    continue;

                // Case 1: Markdown table row
                if (IsPipeTableLine(line) && !TableSeparatorRegex().IsMatch(line))
                {
                    var cells = line.Trim('|').Split('|').Select(c => c.Trim()).ToArray();
                    if (cells.Length < 2)
                        continue;

                    // Skip obvious header rows
                    if (cells[0] is "文件" or "动作" or "变体目录 / slug")
                        continue;

                    string? lastDirRel = null;
                    string? lastFileRel = null;
                    var resolvedImages = new List<string>();

                    // Extract all backtick tokens across cells
                    foreach (var cell in cells)
                    {
                        foreach (Match m in BacktickCodeRegex().Matches(cell))
                        {
                            string tok = m.Groups[1].Value.Trim();
                            if (!LooksLikePathToken(tok))
                                continue;
                            var expanded = ExpandShorthandPaths(tok, projectDir, lastDirRel, lastFileRel);
                            foreach (var cand in expanded)
                            {
                                if (!cand.Exists) continue;
                                UpdateContext(cand, ref lastDirRel, ref lastFileRel);
                                if (!cand.IsDirectory && cand.IsImage && !cand.IsAbsoluteSource)
                                {
                                    resolvedImages.Add(cand.NormalizedPath);
                                }
                            }
                        }
                    }

                    if (resolvedImages.Count > 0)
                    {
                        // Pick best description cell (usually last non-QA cell or combine meaningful columns)
                        string dims = cells.Length >= 3 ? StripMarkdownFormatting(cells[1]) : string.Empty;
                        string desc = cells.Length >= 4
                            ? string.Join(" | ", cells.Skip(Math.Max(2, cells.Length - 2)).Select(StripMarkdownFormatting).Where(s => !string.IsNullOrWhiteSpace(s) && s is not ("RGBA" or "RGB" or "GIF" or "P" or "MP4")))
                            : StripMarkdownFormatting(cells[^1]);

                        if (string.IsNullOrWhiteSpace(desc))
                            desc = StripMarkdownFormatting(cells[^1]);

                        // If first column is action label (e.g. "① 齿轮滚动追击"), prepend it
                        if (!cells[0].Contains('`') && !string.IsNullOrWhiteSpace(cells[0]))
                        {
                            string actionLabel = StripMarkdownFormatting(cells[0]);
                            if (!desc.StartsWith(actionLabel, StringComparison.Ordinal))
                                desc = $"{actionLabel}：{desc}";
                        }

                        foreach (var relPath in resolvedImages)
                        {
                            if (!map.ContainsKey(relPath))
                            {
                                map[relPath] = new DocAssetMetadata
                                {
                                    Description = desc,
                                    DimensionsNote = dims
                                };
                            }
                        }
                    }
                    continue;
                }

                // Case 2: Bullet list line (- `path`：description)
                if (line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal))
                {
                    string? lastDirRel = null;
                    string? lastFileRel = null;
                    var resolvedImages = new List<string>();

                    foreach (Match m in BacktickCodeRegex().Matches(line))
                    {
                        string tok = m.Groups[1].Value.Trim();
                        if (!LooksLikePathToken(tok)) continue;
                        var expanded = ExpandShorthandPaths(tok, projectDir, lastDirRel, lastFileRel);
                        foreach (var cand in expanded)
                        {
                            if (!cand.Exists) continue;
                            UpdateContext(cand, ref lastDirRel, ref lastFileRel);
                            if (!cand.IsDirectory && cand.IsImage && !cand.IsAbsoluteSource)
                                resolvedImages.Add(cand.NormalizedPath);
                        }
                    }

                    if (resolvedImages.Count > 0)
                    {
                        string desc = StripMarkdownFormatting(line[2..]);
                        foreach (var relPath in resolvedImages)
                        {
                            if (!map.ContainsKey(relPath))
                                map[relPath] = new DocAssetMetadata { Description = desc };
                        }
                    }
                    continue;
                }

                // Case 3: Standalone embedded image ![alt](path)
                foreach (Match imgM in MarkdownImageRegex().Matches(line))
                {
                    string src = SafeUnescape(imgM.Groups[1].Value.Trim());
                    var expanded = ExpandShorthandPaths(src, projectDir);
                    foreach (var cand in expanded)
                    {
                        if (cand.Exists && cand.IsImage && !cand.IsAbsoluteSource && !map.ContainsKey(cand.NormalizedPath))
                        {
                            map[cand.NormalizedPath] = new DocAssetMetadata
                            {
                                Description = "已在 图片说明.md 中内嵌展示"
                            };
                        }
                    }
                }
            }
        }
        catch
        {
            // Strictly non-fatal
        }

        return map;
    }

    private static string StripMarkdownFormatting(string s)
    {
        return s.Replace("**", string.Empty, StringComparison.Ordinal)
                .Replace("`", string.Empty, StringComparison.Ordinal)
                .Trim();
    }
}
