using System.Text.RegularExpressions;

namespace MeishuGuanli.Core;

public sealed class RelatedCharacterMatch
{
    public string AssetId { get; set; } = string.Empty;
    public double Score { get; set; }
    public int MatchPct { get; set; }
    public List<string> Tags { get; set; } = [];
}

public sealed class RelatedCharacterResult
{
    public string SourceAssetId { get; set; } = string.Empty;
    public string Mode { get; set; } = "balanced";
    public string Scope { get; set; } = "all";
    public int ThresholdPct { get; set; }
    public int VisualIndexed { get; set; }
    public int VisualTotal { get; set; }
    public bool IsVisualIndexing { get; set; }
    public List<RelatedCharacterMatch> Matches { get; set; } = [];
}

public sealed class CharacterTokenProfile
{
    public HashSet<string> PrimaryTokens { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> StemPhrases { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> DocTokens { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}

public static partial class RelatedCharacterMatcher
{
    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        // Actions / states
        "idle", "walk", "walking", "run", "running", "jump", "jumping", "fall", "falling",
        "attack", "atk", "slash", "swing", "strike", "hit", "hurt", "damage", "die", "dead", "death",
        "roll", "dash", "dodge", "kick", "shoot", "cast", "charge", "block", "guard", "parry",
        "move", "turn", "climb", "swim", "fly", "hover", "stand", "sit", "sleep", "spawn", "stun",
        // Asset pipeline & layout
        "frame", "frames", "clip", "clips", "anim", "animation", "animations", "animated",
        "sprite", "sprites", "sheet", "sheets", "strip", "atlas", "grid", "seq", "sequence",
        "raw", "master", "final", "clean", "export", "exports", "exported", "preview", "previews",
        "process", "draft", "wip", "test", "demo", "old", "new", "copy", "bak", "backup",
        "tmp", "temp", "opt", "option", "options", "contrast", "layer", "layers",
        "transparent", "alpha", "cut", "cutout", "bg", "nobg", "key", "keyed",
        "left", "right", "up", "down", "front", "back", "top", "bottom", "side", "mid", "middle",
        "png", "gif", "webp", "jpg", "jpeg", "bmp", "svg", "psd", "ase", "aseprite",
        "gemini", "chatgpt", "openai", "mj", "midjourney", "sd", "ai", "gen", "generated",
        "img", "image", "pic", "photo", "art", "asset", "assets", "src", "out", "output", "exp",
        "var", "vars", "variant", "variants", "ver", "version", "px", "hd", "uhd", "hq",
        "small", "big", "large", "mini", "tiny", "bright", "dark", "light", "alt", "edit",
        "fixed", "fix", "seam", "check", "perfect", "fresh", "compare", "vs", "all",
        "color", "colors", "recolor", "size", "resize", "scale", "scaled", "native", "pp",
        "chunk", "tile", "tiles", "loop", "looping", "pose", "poses", "ref", "reference",
        "main", "sub", "pack", "set", "bundle", "part", "parts", "file", "files", "item",
        // Chinese stopwords
        "动作", "待机", "行走", "走路", "跑步", "攻击", "挥砍", "受击", "死亡", "翻滚", "冲刺", "跳跃",
        "动画", "动图", "精灵", "精灵表", "母图", "原图", "预览", "对比", "透明", "去底", "白底", "黑底",
        "深蓝", "最终", "版本", "备份", "草稿", "测试", "导出", "素材", "图片", "单帧", "序列", "合集",
        "全部", "高清", "重绘", "换色", "配色", "适配", "角色", "设计", "参考", "说明", "项目", "目录"
    };

    private static readonly HashSet<string> ColorVariantWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "red", "blue", "green", "yellow", "purple", "violet", "pink", "magenta", "orange", "cyan",
        "teal", "black", "white", "gray", "grey", "gold", "silver", "crimson", "ice", "fire", "flame",
        "dark", "shadow", "frost", "poison", "toxic", "holy", "void",
        "红", "红色", "蓝", "蓝色", "幽蓝", "冰蓝", "绿", "绿色", "黄", "黄色", "紫", "紫色", "粉", "粉色",
        "橙", "青", "黑", "白", "灰", "金", "银", "暗", "光", "冰", "火", "毒"
    };

    public static int GetDefaultThresholdPct(string mode) => NormalizeMode(mode) switch
    {
        "visual" => 52,
        "recolor" => 48,
        "strict" => 68,
        _ => 46
    };

    public static string NormalizeMode(string? mode) => (mode ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "visual" => "visual",
        "recolor" => "recolor",
        "strict" => "strict",
        _ => "balanced"
    };

    public static string NormalizeScope(string? scope) => (scope ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "project" => "project",
        "external" => "external",
        _ => "all"
    };

    public static List<RelatedCharacterMatch> FindRelated(
        LibrarySnapshot snapshot,
        AssetItem source,
        CharacterVisualFeature? sourceFeature,
        Func<AssetItem, CharacterVisualFeature?> getFeature,
        string? mode = "balanced",
        string? scope = "all",
        int? thresholdPctOverride = null,
        int limit = 300)
    {
        string normMode = NormalizeMode(mode);
        string normScope = NormalizeScope(scope);
        int thresholdPct = thresholdPctOverride.HasValue
            ? Math.Clamp(thresholdPctOverride.Value, 20, 95)
            : GetDefaultThresholdPct(normMode);
        double threshold = thresholdPct / 100.0;

        var srcTokens = ExtractTokenProfile(source, snapshot);
        var srcPalette = ConvertPaletteToOklab(source.Palette);
        bool srcHasVisual = sourceFeature is { HasContent: true };
        bool srcHasPalette = srcPalette.Count > 0;
        bool srcIsCutout = srcHasVisual && !sourceFeature!.IsFullBleedBg && sourceFeature.FgRatio < 0.88f;

        var (wPalBase, wVisBase, wTokBase, wCtxBase) = GetModeWeights(normMode);
        var matches = new List<RelatedCharacterMatch>();

        foreach (var cand in snapshot.Assets)
        {
            if (string.Equals(cand.Id, source.Id, StringComparison.Ordinal))
                continue;

            bool sameProject = string.Equals(cand.ProjectKey, source.ProjectKey, StringComparison.OrdinalIgnoreCase);
            if (normScope == "project" && !sameProject)
                continue;
            if (normScope == "external" && sameProject)
                continue;

            var candFeat = getFeature(cand);
            var candPalette = ConvertPaletteToOklab(cand.Palette);
            bool candHasVisual = candFeat is { HasContent: true };
            bool candHasPalette = candPalette.Count > 0;

            double palSim = (srcHasPalette && candHasPalette)
                ? ComputePaletteSimilarity(srcPalette, candPalette)
                : 0.0;

            double visSim = (srcHasVisual && candHasVisual)
                ? ComputeVisualSimilarity(sourceFeature!, candFeat!)
                : 0.0;

            var candTokens = ExtractTokenProfile(cand, snapshot);
            double tokSim = ComputeTokenSimilarity(srcTokens, candTokens, normMode == "recolor");
            double ctxSim = ComputeContextAffinity(source, cand, sameProject);

            // Redistribute weights cleanly when a modality is missing (e.g., WebP awaiting extraction)
            double wPal = (srcHasPalette && candHasPalette) ? wPalBase : 0.0;
            double wVis = (srcHasVisual && candHasVisual) ? wVisBase : 0.0;
            double wTok = wTokBase;
            double wCtx = wCtxBase;
            double wSum = wPal + wVis + wTok + wCtx;
            if (wSum <= 1e-6)
                continue;

            double score = (wPal * palSim + wVis * visSim + wTok * tokSim + wCtx * ctxSim) / wSum;

            // Anti-false-positive gating: penalize same-folder items that look completely unrelated
            if (sameProject && (srcHasVisual || srcHasPalette) && (candHasVisual || candHasPalette))
            {
                bool palWeak = !srcHasPalette || !candHasPalette || palSim < 0.30;
                bool visWeak = !srcHasVisual || !candHasVisual || visSim < 0.38;
                if (palWeak && visWeak && tokSim < 0.60)
                {
                    score *= 0.55;
                }
            }

            // Full-bleed background gate when searching from a transparent/cutout character sprite
            if (srcIsCutout && candHasVisual && candFeat!.IsFullBleedBg && candFeat.FgRatio > 0.96f)
            {
                score *= 0.72;
            }

            // Visual mode requires at least some visual or palette evidence
            if (normMode == "visual" && !(srcHasVisual && candHasVisual) && !(srcHasPalette && candHasPalette))
                continue;

            score = Math.Clamp(score, 0.0, 1.0);
            if (score < threshold)
                continue;

            var tags = BuildExplainTags(normMode, palSim, visSim, tokSim, sameProject, srcHasPalette && candHasPalette, srcHasVisual && candHasVisual);
            matches.Add(new RelatedCharacterMatch
            {
                AssetId = cand.Id,
                Score = Math.Round(score, 4),
                MatchPct = Math.Clamp((int)Math.Round(score * 100.0), 1, 99),
                Tags = tags
            });
        }

        matches.Sort((a, b) =>
        {
            int cmp = b.Score.CompareTo(a.Score);
            if (cmp != 0) return cmp;
            return string.Compare(a.AssetId, b.AssetId, StringComparison.Ordinal);
        });

        if (limit > 0 && matches.Count > limit)
            matches.RemoveRange(limit, matches.Count - limit);

        return matches;
    }

    private static (double Pal, double Vis, double Tok, double Ctx) GetModeWeights(string mode) => mode switch
    {
        "visual" => (0.46, 0.50, 0.00, 0.04),
        "recolor" => (0.08, 0.64, 0.22, 0.06),
        "strict" => (0.40, 0.34, 0.20, 0.06),
        _ => (0.34, 0.32, 0.26, 0.08) // balanced
    };

    private static List<string> BuildExplainTags(
        string mode,
        double palSim,
        double visSim,
        double tokSim,
        bool sameProject,
        bool hasPal,
        bool hasVis)
    {
        var tags = new List<string>(2);

        if (hasVis && visSim >= 0.66 && (mode == "recolor" || (hasPal && palSim < 0.45)))
            tags.Add("换色同型");
        else if (hasVis && visSim >= 0.68)
            tags.Add("同轮廓");

        if (hasPal && palSim >= 0.72)
            tags.Add("同配色");

        if (tokSim >= 0.62 && tags.Count < 2)
            tags.Add("同系列");

        if (tags.Count == 0)
        {
            if (hasVis && visSim >= palSim && visSim >= 0.48)
                tags.Add("轮廓相近");
            else if (hasPal && palSim >= 0.50)
                tags.Add("配色相近");
            else if (sameProject)
                tags.Add("同项目");
            else
                tags.Add("关联素材");
        }

        return tags.Take(2).ToList();
    }

    public static CharacterTokenProfile ExtractTokenProfile(AssetItem asset, LibrarySnapshot? snapshot = null)
    {
        var primary = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var phrases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var docTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddPathSegmentTokens(string? segment, bool createPhrase)
        {
            if (string.IsNullOrWhiteSpace(segment))
                return;

            var parts = TokenSplitRegex().Split(segment.ToLowerInvariant());
            var clean = new List<string>(parts.Length);

            foreach (var raw in parts)
            {
                string tok = NormalizeToken(raw);
                if (tok.Length < 2) continue;
                if (StopWords.Contains(tok)) continue;
                if (IsNoiseNumericOrVersion(tok)) continue;

                clean.Add(tok);
                primary.Add(tok);
            }

            if (createPhrase && clean.Count >= 2)
            {
                // Keep stem phrase without trailing color-variant word (e.g. "small-mob-blue" -> "small-mob")
                phrases.Add(string.Join("-", clean));
                var nonColor = clean.Where(t => !ColorVariantWords.Contains(t)).ToList();
                if (nonColor.Count >= 2)
                    phrases.Add(string.Join("-", nonColor));
            }
        }

        AddPathSegmentTokens(asset.ProjectName, createPhrase: true);

        if (!string.IsNullOrWhiteSpace(asset.Subfolder))
        {
            foreach (var sub in asset.Subfolder.Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                AddPathSegmentTokens(sub, createPhrase: true);
            }
        }

        string stem = System.IO.Path.GetFileNameWithoutExtension(asset.FileName);
        AddPathSegmentTokens(stem, createPhrase: true);

        return new CharacterTokenProfile
        {
            PrimaryTokens = primary,
            StemPhrases = phrases,
            DocTokens = docTokens
        };
    }

    private static string NormalizeToken(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        string t = raw.Trim();
        // Strip common trailing version markers attached to words like "knightv2"
        t = TrailingVersionRegex().Replace(t, string.Empty);
        return t;
    }

    private static bool IsNoiseNumericOrVersion(string tok)
    {
        if (PureNumberOrSizeRegex().IsMatch(tok))
            return true;
        if (VersionTagRegex().IsMatch(tok))
            return true;
        // Single-char Latin letter noise
        if (tok.Length == 1)
            return true;
        return false;
    }

    public static double ComputeTokenSimilarity(CharacterTokenProfile a, CharacterTokenProfile b, bool ignoreColorWords = false)
    {
        // Strong signal: exact shared multi-word character stem phrase (e.g., "red-knight", "small-mob")
        if (a.StemPhrases.Count > 0 && b.StemPhrases.Count > 0)
        {
            foreach (var phrase in a.StemPhrases)
            {
                if (b.StemPhrases.Contains(phrase))
                    return 0.94;
            }
        }

        var setA = ignoreColorWords
            ? a.PrimaryTokens.Where(t => !ColorVariantWords.Contains(t)).ToHashSet(StringComparer.OrdinalIgnoreCase)
            : a.PrimaryTokens;
        var setB = ignoreColorWords
            ? b.PrimaryTokens.Where(t => !ColorVariantWords.Contains(t)).ToHashSet(StringComparer.OrdinalIgnoreCase)
            : b.PrimaryTokens;

        double primarySim = 0.0;
        if (setA.Count > 0 && setB.Count > 0)
        {
            int overlap = 0;
            foreach (var tok in setA)
            {
                if (setB.Contains(tok)) overlap++;
            }
            if (overlap > 0)
            {
                int union = setA.Count + setB.Count - overlap;
                double jaccard = (double)overlap / union;
                double dice = (2.0 * overlap) / (setA.Count + setB.Count);
                primarySim = 0.45 * jaccard + 0.55 * dice;
            }
        }

        // Secondary boost from shared documentation entity tokens
        double docSim = 0.0;
        if (a.DocTokens.Count > 0 && b.DocTokens.Count > 0)
        {
            int overlap = 0;
            foreach (var tok in a.DocTokens)
            {
                if (b.DocTokens.Contains(tok)) overlap++;
            }
            if (overlap > 0)
            {
                int denom = Math.Min(a.DocTokens.Count, b.DocTokens.Count);
                docSim = Math.Min(1.0, (double)overlap / Math.Max(2, denom));
            }
        }

        return Math.Clamp(Math.Max(primarySim, 0.72 * primarySim + 0.28 * docSim), 0.0, 1.0);
    }

    public static double ComputePaletteSimilarity(List<LabSwatch> a, List<LabSwatch> b)
    {
        if (a.Count == 0 || b.Count == 0)
            return 0.0;

        double dirAB = WeightedBestMatch(a, b);
        double dirBA = WeightedBestMatch(b, a);
        return Math.Clamp(0.5 * (dirAB + dirBA), 0.0, 1.0);
    }

    private static double WeightedBestMatch(List<LabSwatch> from, List<LabSwatch> to)
    {
        bool fromHasVivid = from.Any(s => s.Chroma > 0.045);
        double weightedSum = 0.0;
        double totalWeight = 0.0;

        foreach (var s in from)
        {
            // Gently down-weight near-black neutral outline pixels so outlines don't falsely equate distinct sprites
            double effWeight = s.Weight;
            if (fromHasVivid && s.L < 0.16 && s.Chroma < 0.03)
                effWeight *= 0.42;

            double bestSim = 0.0;
            foreach (var t in to)
            {
                double dl = s.L - t.L;
                double da = s.A - t.A;
                double db = s.B - t.B;
                double dist = Math.Sqrt(dl * dl + da * da + db * db);

                // Smooth perceptual similarity curve in OKLab distance
                double sim = Math.Exp(-dist * 7.2);
                if (sim > bestSim)
                    bestSim = sim;
            }

            weightedSum += effWeight * bestSim;
            totalWeight += effWeight;
        }

        return totalWeight > 0 ? weightedSum / totalWeight : 0.0;
    }

    public static double ComputeVisualSimilarity(CharacterVisualFeature a, CharacterVisualFeature b)
    {
        if (!a.HasContent || !b.HasContent)
            return 0.0;

        double direct = CompareVisualOrientation(a, b, flipB: false);
        double flipped = CompareVisualOrientation(a, b, flipB: true);
        double bestShape = Math.Max(direct, flipped);

        double aspectLogDiff = Math.Abs(Math.Log(Math.Max(0.1, a.Aspect) / Math.Max(0.1, b.Aspect)));
        double aspectScale = (a.IsSpriteSheet || b.IsSpriteSheet) ? 0.95 : 1.55;
        double aspectSim = Math.Exp(-aspectLogDiff * aspectScale);

        return Math.Clamp(0.88 * bestShape + 0.12 * aspectSim, 0.0, 1.0);
    }

    private static double CompareVisualOrientation(CharacterVisualFeature a, CharacterVisualFeature b, bool flipB)
    {
        // 1. HOG edge orientation cosine similarity (4x4 cells x 4 unsigned bins)
        double dotH = 0, normAH = 0, normBH = 0;
        for (int cy = 0; cy < 4; cy++)
        {
            for (int cx = 0; cx < 4; cx++)
            {
                int bx = flipB ? (3 - cx) : cx;
                int baseA = (cy * 4 + cx) * 4;
                int baseB = (cy * 4 + bx) * 4;

                for (int bin = 0; bin < 4; bin++)
                {
                    // On horizontal mirror: 0°->0°, 45°<->135°, 90°->90°
                    int bBin = flipB && (bin == 1 || bin == 3) ? (4 - bin) : bin;
                    double va = a.Hog[baseA + bin];
                    double vb = b.Hog[baseB + bBin];
                    dotH += va * vb;
                    normAH += va * va;
                    normBH += vb * vb;
                }
            }
        }
        double hogSim = (normAH > 0 && normBH > 0) ? dotH / Math.Sqrt(normAH * normBH) : 0.0;

        // 2. 8x8 foreground silhouette cosine similarity
        double dotS = 0, normAS = 0, normBS = 0;
        for (int gy = 0; gy < 8; gy++)
        {
            for (int gx = 0; gx < 8; gx++)
            {
                int bx = flipB ? (7 - gx) : gx;
                double va = a.Sil[gy * 8 + gx];
                double vb = b.Sil[gy * 8 + bx];
                dotS += va * vb;
                normAS += va * va;
                normBS += vb * vb;
            }
        }
        double silSim = (normAS > 0 && normBS > 0) ? dotS / Math.Sqrt(normAS * normBS) : 0.0;

        // 3. 8x8 zero-mean internal luma pattern correlation (great for armor/head shading in recolor mode)
        double lumaSim = 0.0;
        if (a.Luma.Length == CharacterVisualFeature.GridLen && b.Luma.Length == CharacterVisualFeature.GridLen)
        {
            double meanA = 0, meanB = 0;
            int cnt = 0;
            for (int gy = 0; gy < 8; gy++)
            {
                for (int gx = 0; gx < 8; gx++)
                {
                    int bx = flipB ? (7 - gx) : gx;
                    int idxA = gy * 8 + gx;
                    int idxB = gy * 8 + bx;
                    if (a.Sil[idxA] > 16 || b.Sil[idxB] > 16)
                    {
                        meanA += a.Luma[idxA];
                        meanB += b.Luma[idxB];
                        cnt++;
                    }
                }
            }
            if (cnt > 0)
            {
                meanA /= cnt;
                meanB /= cnt;
                double dotL = 0, normAL = 0, normBL = 0;
                for (int gy = 0; gy < 8; gy++)
                {
                    for (int gx = 0; gx < 8; gx++)
                    {
                        int bx = flipB ? (7 - gx) : gx;
                        int idxA = gy * 8 + gx;
                        int idxB = gy * 8 + bx;
                        if (a.Sil[idxA] > 16 || b.Sil[idxB] > 16)
                        {
                            double va = a.Luma[idxA] - meanA;
                            double vb = b.Luma[idxB] - meanB;
                            dotL += va * vb;
                            normAL += va * va;
                            normBL += vb * vb;
                        }
                    }
                }
                if (normAL > 1e-3 && normBL > 1e-3)
                {
                    lumaSim = Math.Clamp((dotL / Math.Sqrt(normAL * normBL) + 1.0) * 0.5, 0.0, 1.0);
                }
            }
        }

        return Math.Clamp(0.48 * hogSim + 0.34 * silSim + 0.18 * lumaSim, 0.0, 1.0);
    }

    private static double ComputeContextAffinity(AssetItem source, AssetItem cand, bool sameProject)
    {
        double score = 0.0;
        if (sameProject)
        {
            score += 0.55;
            if (string.Equals(source.Subfolder, cand.Subfolder, StringComparison.OrdinalIgnoreCase))
                score += 0.25;
        }
        if (source.Width > 0 && source.Height > 0 && cand.Width > 0 && cand.Height > 0)
        {
            double ratioW = Math.Max(source.Width, cand.Width) / (double)Math.Min(source.Width, cand.Width);
            double ratioH = Math.Max(source.Height, cand.Height) / (double)Math.Min(source.Height, cand.Height);
            if (ratioW <= 1.25 && ratioH <= 1.25)
                score += 0.20;
        }
        return Math.Clamp(score, 0.0, 1.0);
    }

    private static List<LabSwatch> ConvertPaletteToOklab(uint[]? palette)
    {
        if (palette is null || palette.Length == 0)
            return [];

        var list = new List<LabSwatch>(palette.Length);
        foreach (uint packed in palette)
        {
            var (r, g, b, w) = ColorPaletteExtractor.UnpackSwatch(packed);
            var (l, a, bLab) = ColorPaletteExtractor.RgbToOklab(r, g, b);
            double chroma = Math.Sqrt(a * a + bLab * bLab);
            list.Add(new LabSwatch(l, a, bLab, chroma, Math.Max(1, (int)w)));
        }
        return list;
    }

    public readonly record struct LabSwatch(double L, double A, double B, double Chroma, int Weight);

    [GeneratedRegex(@"[\s\-_./\\,;:()\[\]{}]+", RegexOptions.Compiled)]
    private static partial Regex TokenSplitRegex();

    [GeneratedRegex(@"^\d+(x\d+)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex PureNumberOrSizeRegex();

    [GeneratedRegex(@"^(v|ver|r)\d+$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex VersionTagRegex();

    [GeneratedRegex(@"[-_]?v\d+$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex TrailingVersionRegex();
}
