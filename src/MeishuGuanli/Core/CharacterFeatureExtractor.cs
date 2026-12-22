using System.IO;
using System.Text.Json.Serialization;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MeishuGuanli.Core;

public sealed class CharacterVisualFeature
{
    public const int HogLen = 64;       // 4x4 cells * 4 unsigned orientation bins (0, 45, 90, 135 deg)
    public const int GridLen = 64;      // 8x8 foreground silhouette & internal luma grid

    // Bit flags stored compactly
    public const byte FlagBgRemoved = 1 << 0;
    public const byte FlagSpriteSheet = 1 << 1;
    public const byte FlagHasContent = 1 << 2;
    public const byte FlagFullBleedBg = 1 << 3;

    public byte Flags { get; set; }
    public float FgRatio { get; set; }
    public float Aspect { get; set; } = 1f;
    public byte[] Hog { get; set; } = [];
    public byte[] Sil { get; set; } = [];
    public byte[] Luma { get; set; } = [];

    [JsonIgnore]
    public bool BgRemovedByFloodFill => (Flags & FlagBgRemoved) != 0;

    [JsonIgnore]
    public bool IsSpriteSheet => (Flags & FlagSpriteSheet) != 0;

    [JsonIgnore]
    public bool HasContent => (Flags & FlagHasContent) != 0 && Hog.Length == HogLen && Sil.Length == GridLen;

    [JsonIgnore]
    public bool IsFullBleedBg => (Flags & FlagFullBleedBg) != 0;

    public static CharacterVisualFeature Empty() => new() { Flags = 0, FgRatio = 0f, Aspect = 1f };
}

public static class CharacterFeatureExtractor
{
    private const int DecodeMaxDim = 384;
    private const int NormSize = 32;
    private const int AlphaThreshold = 128;
    private const int FloodFillTolerance = 36;
    private const int CornerMatchTolerance = 40;

    public static async Task<CharacterVisualFeature?> ExtractFromFileAsync(string absolutePath, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(absolutePath) || !File.Exists(absolutePath))
            return null;

        byte[] rawBytes;
        try
        {
            rawBytes = await TextEncodingHelper.ReadAllBytesWithRetryAsync(absolutePath, ct).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null;
        }

        ct.ThrowIfCancellationRequested();
        return ExtractFromBytes(rawBytes);
    }

    public static CharacterVisualFeature? ExtractFromBytes(byte[] rawBytes)
    {
        if (rawBytes is null || rawBytes.Length == 0)
            return null;

        try
        {
            using var ms = new MemoryStream(rawBytes, writable: false);
            var decoder = BitmapDecoder.Create(
                ms,
                BitmapCreateOptions.IgnoreColorProfile | BitmapCreateOptions.PreservePixelFormat,
                BitmapCacheOption.OnLoad);

            if (decoder.Frames.Count == 0)
                return null;

            BitmapSource source = decoder.Frames[0];
            var feat = ExtractFromBitmapSource(source);

            // If frame 0 of an animated GIF is blank/nearly empty, try middle frame
            if (!feat.HasContent && decoder.Frames.Count > 1)
            {
                feat = ExtractFromBitmapSource(decoder.Frames[decoder.Frames.Count / 2]);
            }

            return feat;
        }
        catch
        {
            // WIC cannot decode this file (e.g. WebP without system codec)
            return null;
        }
    }

    private static CharacterVisualFeature ExtractFromBitmapSource(BitmapSource source)
    {
        int origW = source.PixelWidth;
        int origH = source.PixelHeight;
        if (origW <= 0 || origH <= 0)
            return CharacterVisualFeature.Empty();

        if (origW > DecodeMaxDim || origH > DecodeMaxDim)
        {
            double scale = Math.Min((double)DecodeMaxDim / origW, (double)DecodeMaxDim / origH);
            if (scale < 1.0)
            {
                var scaled = new TransformedBitmap(source, new ScaleTransform(scale, scale));
                scaled.Freeze();
                source = scaled;
            }
        }

        if (source.Format != PixelFormats.Bgra32)
        {
            var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            converted.Freeze();
            source = converted;
        }

        int w = source.PixelWidth;
        int h = source.PixelHeight;
        int stride = w * 4;
        byte[] pixels = new byte[stride * h];
        source.CopyPixels(pixels, stride, 0);

        return ExtractFromBgraPixels(pixels, w, h, stride);
    }

    public static CharacterVisualFeature ExtractFromBgraPixels(byte[] bgra, int width, int height, int stride)
    {
        if (bgra is null || width <= 0 || height <= 0 || stride < width * 4)
            return CharacterVisualFeature.Empty();

        int total = width * height;
        var fg = new bool[total];
        int transparentCount = 0;

        for (int y = 0; y < height; y++)
        {
            int rowOff = y * stride;
            int fgRow = y * width;
            for (int x = 0; x < width; x++)
            {
                byte a = bgra[rowOff + x * 4 + 3];
                if (a >= AlphaThreshold)
                {
                    fg[fgRow + x] = true;
                }
                else
                {
                    transparentCount++;
                }
            }
        }

        byte flags = 0;
        bool hasNativeTransparency = transparentCount > Math.Max(4, (int)(total * 0.03));

        if (!hasNativeTransparency)
        {
            if (TryFloodFillRemoveBackground(bgra, width, height, stride, fg))
            {
                flags |= CharacterVisualFeature.FlagBgRemoved;
            }
            else
            {
                flags |= CharacterVisualFeature.FlagFullBleedBg;
            }
        }

        int fgCount = 0;
        for (int i = 0; i < total; i++)
        {
            if (fg[i]) fgCount++;
        }

        if (fgCount == 0)
            return CharacterVisualFeature.Empty();

        float fgRatio = (float)fgCount / total;

        // Detect sprite sheet & choose representative single cell if multi-cell
        var (rx0, ry0, rx1, ry1, isSheet) = SelectRepresentativeRegion(fg, width, height);
        if (isSheet)
            flags |= CharacterVisualFeature.FlagSpriteSheet;

        // Tight foreground bounding box inside the selected region
        int minX = rx1, minY = ry1, maxX = rx0 - 1, maxY = ry0 - 1;
        for (int y = ry0; y < ry1; y++)
        {
            int rowOff = y * width;
            for (int x = rx0; x < rx1; x++)
            {
                if (!fg[rowOff + x]) continue;
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
        }

        if (maxX < minX || maxY < minY)
            return CharacterVisualFeature.Empty();

        int cropW = maxX - minX + 1;
        int cropH = maxY - minY + 1;
        float aspect = Math.Clamp((float)cropW / Math.Max(1, cropH), 0.1f, 10.0f);

        // Normalize foreground into 32x32 centered canvas (nearest-neighbor preserves crisp pixel contours)
        var normFg = new float[NormSize * NormSize];
        var normLuma = new float[NormSize * NormSize];

        const int inner = NormSize - 2; // 1px margin prevents boundary gradient clipping
        double fitScale = Math.Min((double)inner / cropW, (double)inner / cropH);
        int drawW = Math.Max(1, (int)Math.Round(cropW * fitScale));
        int drawH = Math.Max(1, (int)Math.Round(cropH * fitScale));
        int offX = (NormSize - drawW) / 2;
        int offY = (NormSize - drawH) / 2;

        double lumaMin = double.PositiveInfinity;
        double lumaMax = double.NegativeInfinity;
        bool anyFgInNorm = false;

        for (int dy = 0; dy < drawH; dy++)
        {
            int sy = minY + Math.Clamp((int)((dy + 0.5) * cropH / drawH), 0, cropH - 1);
            int srcRow = sy * width;
            int bgraRow = sy * stride;
            int dstRow = (offY + dy) * NormSize;

            for (int dx = 0; dx < drawW; dx++)
            {
                int sx = minX + Math.Clamp((int)((dx + 0.5) * cropW / drawW), 0, cropW - 1);
                if (!fg[srcRow + sx]) continue;

                int pIdx = bgraRow + sx * 4;
                double lum = (0.299 * bgra[pIdx + 2] + 0.587 * bgra[pIdx + 1] + 0.114 * bgra[pIdx]) / 255.0;
                int dstIdx = dstRow + offX + dx;
                normFg[dstIdx] = 1f;
                normLuma[dstIdx] = (float)lum;
                anyFgInNorm = true;
                if (lum < lumaMin) lumaMin = lum;
                if (lum > lumaMax) lumaMax = lum;
            }
        }

        if (!anyFgInNorm)
            return CharacterVisualFeature.Empty();

        // Build combined contrast signal map (foreground mask weighted + normalized internal shading)
        var signal = new float[NormSize * NormSize];
        double lumaSpan = Math.Max(0.08, lumaMax - lumaMin);
        for (int i = 0; i < signal.Length; i++)
        {
            if (normFg[i] > 0.5f)
            {
                float relLum = (float)Math.Clamp((normLuma[i] - lumaMin) / lumaSpan, 0.0, 1.0);
                // Keep silhouette clearly above 0 background even for very dark armor outlines
                signal[i] = 0.58f + 0.42f * relLum;
            }
        }

        // 8x8 silhouette density & internal luma grid
        var sil = new byte[CharacterVisualFeature.GridLen];
        var lumaGrid = new byte[CharacterVisualFeature.GridLen];
        for (int gy = 0; gy < 8; gy++)
        {
            for (int gx = 0; gx < 8; gx++)
            {
                float sumFg = 0f;
                float sumLum = 0f;
                for (int y = gy * 4; y < gy * 4 + 4; y++)
                {
                    int rowOff = y * NormSize;
                    for (int x = gx * 4; x < gx * 4 + 4; x++)
                    {
                        float f = normFg[rowOff + x];
                        sumFg += f;
                        sumLum += normLuma[rowOff + x] * f;
                    }
                }
                int gIdx = gy * 8 + gx;
                sil[gIdx] = (byte)Math.Clamp((int)Math.Round(sumFg / 16f * 255f), 0, 255);
                lumaGrid[gIdx] = sumFg > 0.01f
                    ? (byte)Math.Clamp((int)Math.Round((sumLum / sumFg) * 255f), 0, 255)
                    : (byte)0;
            }
        }

        // 4x4 spatial cells x 4 unsigned edge orientation bins (0°, 45°, 90°, 135°)
        var hog = new float[CharacterVisualFeature.HogLen];
        for (int y = 1; y < NormSize - 1; y++)
        {
            int cy = Math.Clamp(y / 8, 0, 3);
            for (int x = 1; x < NormSize - 1; x++)
            {
                int cx = Math.Clamp(x / 8, 0, 3);
                float gxVal =
                    -signal[(y - 1) * NormSize + (x - 1)] + signal[(y - 1) * NormSize + (x + 1)]
                    - 2f * signal[y * NormSize + (x - 1)] + 2f * signal[y * NormSize + (x + 1)]
                    - signal[(y + 1) * NormSize + (x - 1)] + signal[(y + 1) * NormSize + (x + 1)];

                float gyVal =
                    -signal[(y - 1) * NormSize + (x - 1)] - 2f * signal[(y - 1) * NormSize + x] - signal[(y - 1) * NormSize + (x + 1)]
                    + signal[(y + 1) * NormSize + (x - 1)] + 2f * signal[(y + 1) * NormSize + x] + signal[(y + 1) * NormSize + (x + 1)];

                float mag = MathF.Sqrt(gxVal * gxVal + gyVal * gyVal);
                if (mag < 0.04f) continue;

                // Map angle into [0, PI) and quantize into 4 bins: 0 (0°), 1 (45°), 2 (90°), 3 (135°)
                double angle = Math.Atan2(gyVal, gxVal);
                if (angle < 0) angle += Math.PI;
                int bin = (int)Math.Floor((angle + Math.PI / 8.0) / (Math.PI / 4.0)) & 3;
                int baseIdx = (cy * 4 + cx) * 4;
                hog[baseIdx + bin] += mag;
            }
        }

        double normSq = 0.0;
        for (int i = 0; i < hog.Length; i++)
            normSq += hog[i] * hog[i];

        var hogQ = new byte[CharacterVisualFeature.HogLen];
        if (normSq > 1e-8)
        {
            double invNorm = 1.0 / Math.Sqrt(normSq);
            for (int i = 0; i < hog.Length; i++)
            {
                // Clamp high single-bin spikes before quantization (mild L2-hys feel)
                double v = Math.Min(0.45, hog[i] * invNorm) / 0.45;
                hogQ[i] = (byte)Math.Clamp((int)Math.Round(v * 255.0), 0, 255);
            }
        }

        flags |= CharacterVisualFeature.FlagHasContent;
        return new CharacterVisualFeature
        {
            Flags = flags,
            FgRatio = fgRatio,
            Aspect = aspect,
            Hog = hogQ,
            Sil = sil,
            Luma = lumaGrid
        };
    }

    private static bool TryFloodFillRemoveBackground(byte[] bgra, int width, int height, int stride, bool[] fg)
    {
        if (width < 4 || height < 4)
            return false;

        (byte R, byte G, byte B) Sample(int x, int y)
        {
            int idx = y * stride + x * 4;
            return (bgra[idx + 2], bgra[idx + 1], bgra[idx]);
        }

        var corners = new[]
        {
            Sample(0, 0),
            Sample(width - 1, 0),
            Sample(0, height - 1),
            Sample(width - 1, height - 1)
        };

        // Pick a corner color supported by at least 3 corners
        (byte R, byte G, byte B) bgColor = corners[0];
        int bestSupport = 0;
        for (int i = 0; i < 4; i++)
        {
            int support = 0;
            for (int j = 0; j < 4; j++)
            {
                int dist = Math.Abs(corners[i].R - corners[j].R)
                         + Math.Abs(corners[i].G - corners[j].G)
                         + Math.Abs(corners[i].B - corners[j].B);
                if (dist <= CornerMatchTolerance) support++;
            }
            if (support > bestSupport)
            {
                bestSupport = support;
                bgColor = corners[i];
            }
        }

        if (bestSupport < 3)
            return false;

        bool MatchesBg(int x, int y)
        {
            int idx = y * stride + x * 4;
            int dist = Math.Abs(bgra[idx + 2] - bgColor.R)
                     + Math.Abs(bgra[idx + 1] - bgColor.G)
                     + Math.Abs(bgra[idx] - bgColor.B);
            return dist <= FloodFillTolerance;
        }

        int total = width * height;
        var visited = new bool[total];
        var queue = new Queue<int>(width * 2 + height * 2);

        void TrySeed(int x, int y)
        {
            int p = y * width + x;
            if (visited[p]) return;
            visited[p] = true;
            if (MatchesBg(x, y))
            {
                fg[p] = false;
                queue.Enqueue(p);
            }
        }

        for (int x = 0; x < width; x++)
        {
            TrySeed(x, 0);
            TrySeed(x, height - 1);
        }
        for (int y = 1; y < height - 1; y++)
        {
            TrySeed(0, y);
            TrySeed(width - 1, y);
        }

        int removed = queue.Count;
        while (queue.Count > 0)
        {
            int p = queue.Dequeue();
            int x = p % width;
            int y = p / width;

            if (x > 0) { int n = p - 1; if (!visited[n]) { visited[n] = true; if (MatchesBg(x - 1, y)) { fg[n] = false; removed++; queue.Enqueue(n); } } }
            if (x + 1 < width) { int n = p + 1; if (!visited[n]) { visited[n] = true; if (MatchesBg(x + 1, y)) { fg[n] = false; removed++; queue.Enqueue(n); } } }
            if (y > 0) { int n = p - width; if (!visited[n]) { visited[n] = true; if (MatchesBg(x, y - 1)) { fg[n] = false; removed++; queue.Enqueue(n); } } }
            if (y + 1 < height) { int n = p + width; if (!visited[n]) { visited[n] = true; if (MatchesBg(x, y + 1)) { fg[n] = false; removed++; queue.Enqueue(n); } } }
        }

        // Reject trivial edge bleed or near-empty solid-color swatches
        if (removed < total * 0.08 || removed > total * 0.992)
        {
            Array.Fill(fg, true);
            return false;
        }

        return true;
    }

    private static (int X0, int Y0, int X1, int Y1, bool IsSheet) SelectRepresentativeRegion(bool[] fg, int width, int height)
    {
        var colCounts = new int[width];
        var rowCounts = new int[height];

        for (int y = 0; y < height; y++)
        {
            int off = y * width;
            for (int x = 0; x < width; x++)
            {
                if (fg[off + x])
                {
                    colCounts[x]++;
                    rowCounts[y]++;
                }
            }
        }

        var colRuns = FindSubstantiveRuns(colCounts, minLen: Math.Max(6, width / 40), maxGap: Math.Max(2, width / 160));
        var rowRuns = FindSubstantiveRuns(rowCounts, minLen: Math.Max(6, height / 40), maxGap: Math.Max(2, height / 160));

        // Filter out tiny stray noise specks relative to largest run
        colRuns = FilterRelativeRuns(colRuns, 0.25);
        rowRuns = FilterRelativeRuns(rowRuns, 0.25);

        bool isSheet = colRuns.Count >= 2 || rowRuns.Count >= 2;
        if (!isSheet)
            return (0, 0, width, height, false);

        int bestX0 = 0, bestY0 = 0, bestX1 = width, bestY1 = height;
        double bestScore = -1.0;

        foreach (var (cx0, cx1) in colRuns)
        {
            foreach (var (ry0, ry1) in rowRuns)
            {
                int area = (cx1 - cx0) * (ry1 - ry0);
                int count = 0;
                for (int y = ry0; y < ry1; y++)
                {
                    int off = y * width;
                    for (int x = cx0; x < cx1; x++)
                    {
                        if (fg[off + x]) count++;
                    }
                }
                if (count < 12) continue;

                // Favor substantial, dense cells (skip empty grid corners)
                double fill = (double)count / Math.Max(1, area);
                double score = count * (0.65 + 0.35 * fill);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestX0 = cx0;
                    bestY0 = ry0;
                    bestX1 = cx1;
                    bestY1 = ry1;
                }
            }
        }

        if (bestScore <= 0)
            return (0, 0, width, height, false);

        return (bestX0, bestY0, bestX1, bestY1, true);
    }

    private static List<(int Start, int End)> FindSubstantiveRuns(int[] proj, int minLen, int maxGap)
    {
        var raw = new List<(int Start, int End)>();
        int start = -1;
        for (int i = 0; i < proj.Length; i++)
        {
            if (proj[i] > 0)
            {
                if (start < 0) start = i;
            }
            else if (start >= 0)
            {
                raw.Add((start, i));
                start = -1;
            }
        }
        if (start >= 0)
            raw.Add((start, proj.Length));

        // Merge tiny internal gaps (e.g., thin flying pixel sparks next to a sword)
        var merged = new List<(int Start, int End)>();
        foreach (var run in raw)
        {
            if (merged.Count > 0 && run.Start - merged[^1].End <= maxGap)
            {
                merged[^1] = (merged[^1].Start, run.End);
            }
            else
            {
                merged.Add(run);
            }
        }

        return merged.Where(r => r.End - r.Start >= minLen).ToList();
    }

    private static List<(int Start, int End)> FilterRelativeRuns(List<(int Start, int End)> runs, double minRatioToMax)
    {
        if (runs.Count <= 1) return runs;
        int maxLen = runs.Max(r => r.End - r.Start);
        int threshold = Math.Max(4, (int)Math.Round(maxLen * minRatioToMax));
        return runs.Where(r => (r.End - r.Start) >= threshold).ToList();
    }
}
