using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MeishuGuanli.Core;

public static class ColorPaletteExtractor
{
    public const int MaxSwatches = 6;
    private const int SmallPixelArtThreshold = 256;
    private const int SampleMaxDim = 96;
    private const int QuantizeShift = 3; // 5 bits per channel -> 32x32x32 buckets
    private const int KMeansTargetClusters = 8;
    private const int KMeansMaxIterations = 14;
    private const double MergeDistanceThreshold = 0.042;

    public static uint PackSwatch(byte r, byte g, byte b, byte weightPercent)
    {
        return ((uint)r << 24) | ((uint)g << 16) | ((uint)b << 8) | weightPercent;
    }

    public static (byte R, byte G, byte B, byte Weight) UnpackSwatch(uint packed)
    {
        return (
            (byte)((packed >> 24) & 0xFF),
            (byte)((packed >> 16) & 0xFF),
            (byte)((packed >> 8) & 0xFF),
            (byte)(packed & 0xFF));
    }

    public static async Task<uint[]?> ExtractFromFileAsync(string absolutePath, CancellationToken ct = default)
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

    public static uint[]? ExtractFromBytes(byte[] rawBytes)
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
            int origW = source.PixelWidth;
            int origH = source.PixelHeight;
            if (origW <= 0 || origH <= 0)
                return [];

            bool isSmallPixelArt = origW <= SmallPixelArtThreshold && origH <= SmallPixelArtThreshold;
            int sampleStep = 1;

            if (!isSmallPixelArt)
            {
                double scale = Math.Min((double)SampleMaxDim / origW, (double)SampleMaxDim / origH);
                if (scale < 1.0)
                {
                    var scaled = new TransformedBitmap(source, new ScaleTransform(scale, scale));
                    scaled.Freeze();
                    source = scaled;
                }
            }
            else if (origW > SampleMaxDim || origH > SampleMaxDim)
            {
                // Integer stride keeps pixel-art colors crisp with zero bilinear blending artifacts
                sampleStep = Math.Max(1, Math.Max(origW, origH) / SampleMaxDim);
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

            return ExtractFromBgraPixels(pixels, w, h, stride, sampleStep);
        }
        catch
        {
            // WIC cannot decode this file (e.g. WebP without system codec, or corrupt file)
            return null;
        }
    }

    public static uint[] ExtractFromBgraPixels(byte[] bgra, int width, int height, int stride, int sampleStep = 1)
    {
        if (bgra is null || width <= 0 || height <= 0 || stride < width * 4)
            return [];

        int step = Math.Max(1, sampleStep);
        var buckets = new Dictionary<int, BucketAccum>(256);
        long totalOpaque = 0;

        for (int y = 0; y < height; y += step)
        {
            int rowOffset = y * stride;
            for (int x = 0; x < width; x += step)
            {
                int idx = rowOffset + x * 4;
                if (idx + 3 >= bgra.Length)
                    continue;

                byte a = bgra[idx + 3];
                if (a < 128)
                    continue;

                byte b = bgra[idx];
                byte g = bgra[idx + 1];
                byte r = bgra[idx + 2];

                int key = ((r >> QuantizeShift) << 10) | ((g >> QuantizeShift) << 5) | (b >> QuantizeShift);
                if (buckets.TryGetValue(key, out var acc))
                {
                    acc.SumR += r;
                    acc.SumG += g;
                    acc.SumB += b;
                    acc.Count++;
                    buckets[key] = acc;
                }
                else
                {
                    buckets[key] = new BucketAccum
                    {
                        SumR = r,
                        SumG = g,
                        SumB = b,
                        Count = 1
                    };
                }

                totalOpaque++;
            }
        }

        if (totalOpaque == 0 || buckets.Count == 0)
            return [];

        var points = new List<ColorPoint>(buckets.Count);
        foreach (var kv in buckets)
        {
            var acc = kv.Value;
            double mr = (double)acc.SumR / acc.Count;
            double mg = (double)acc.SumG / acc.Count;
            double mb = (double)acc.SumB / acc.Count;
            var (l, aLab, bLab) = RgbToOklab(mr, mg, mb);
            points.Add(new ColorPoint(mr, mg, mb, l, aLab, bLab, acc.Count));
        }

        // Exact palette fast-path for small pixel-art sprites with <= MaxSwatches distinct color buckets
        if (points.Count <= MaxSwatches)
        {
            points.Sort((x, y) => y.Count.CompareTo(x.Count));
            return PackClusterResults(points, totalOpaque);
        }

        var clusters = ClusterOklabKMeans(points, Math.Min(KMeansTargetClusters, points.Count));
        clusters = MergeNearbyClusters(clusters, MergeDistanceThreshold);

        // Filter negligible noise (< 0.5%) unless that would leave nothing
        var significant = clusters
            .Where(c => c.Count * 200L >= totalOpaque)
            .ToList();
        if (significant.Count == 0)
            significant = clusters;

        // Preserve vivid visual focal accents while still prioritizing dominant coverage
        var selected = significant
            .OrderByDescending(c =>
            {
                double share = (double)c.Count / totalOpaque;
                double chroma = Math.Sqrt(c.A * c.A + c.B * c.B);
                return share * (1.0 + 0.65 * chroma * 3.0);
            })
            .Take(MaxSwatches)
            .OrderByDescending(c => c.Count)
            .ToList();

        return PackClusterResults(selected, totalOpaque);
    }

    private static List<ColorPoint> ClusterOklabKMeans(List<ColorPoint> points, int k)
    {
        int n = points.Count;
        var centersL = new double[k];
        var centersA = new double[k];
        var centersB = new double[k];

        // Deterministic K-Means++ initialization: seed 0 = highest-count bucket
        int firstIdx = 0;
        long maxCount = -1;
        for (int i = 0; i < n; i++)
        {
            if (points[i].Count > maxCount)
            {
                maxCount = points[i].Count;
                firstIdx = i;
            }
        }

        centersL[0] = points[firstIdx].L;
        centersA[0] = points[firstIdx].A;
        centersB[0] = points[firstIdx].B;

        var minDistSq = new double[n];
        for (int i = 0; i < n; i++)
            minDistSq[i] = double.PositiveInfinity;

        for (int c = 1; c < k; c++)
        {
            int prev = c - 1;
            double bestScore = -1.0;
            int bestIdx = 0;

            for (int i = 0; i < n; i++)
            {
                double dl = points[i].L - centersL[prev];
                double da = points[i].A - centersA[prev];
                double db = points[i].B - centersB[prev];
                double d2 = dl * dl + da * da + db * db;
                if (d2 < minDistSq[i])
                    minDistSq[i] = d2;

                double score = minDistSq[i] * points[i].Count;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestIdx = i;
                }
            }

            centersL[c] = points[bestIdx].L;
            centersA[c] = points[bestIdx].A;
            centersB[c] = points[bestIdx].B;
        }

        var assignments = new int[n];
        var sumL = new double[k];
        var sumA = new double[k];
        var sumB = new double[k];
        var sumR = new double[k];
        var sumG = new double[k];
        var sumBlue = new double[k];
        var counts = new long[k];

        for (int iter = 0; iter < KMeansMaxIterations; iter++)
        {
            bool changed = false;

            for (int i = 0; i < n; i++)
            {
                double pL = points[i].L;
                double pA = points[i].A;
                double pB = points[i].B;

                int bestC = 0;
                double bestD2 = double.PositiveInfinity;
                for (int c = 0; c < k; c++)
                {
                    double dl = pL - centersL[c];
                    double da = pA - centersA[c];
                    double db = pB - centersB[c];
                    double d2 = dl * dl + da * da + db * db;
                    if (d2 < bestD2)
                    {
                        bestD2 = d2;
                        bestC = c;
                    }
                }

                if (assignments[i] != bestC)
                {
                    assignments[i] = bestC;
                    changed = true;
                }
            }

            Array.Clear(sumL);
            Array.Clear(sumA);
            Array.Clear(sumB);
            Array.Clear(sumR);
            Array.Clear(sumG);
            Array.Clear(sumBlue);
            Array.Clear(counts);

            for (int i = 0; i < n; i++)
            {
                int c = assignments[i];
                long w = points[i].Count;
                counts[c] += w;
                sumL[c] += points[i].L * w;
                sumA[c] += points[i].A * w;
                sumB[c] += points[i].B * w;
                sumR[c] += points[i].R * w;
                sumG[c] += points[i].G * w;
                sumBlue[c] += points[i].BChan * w;
            }

            for (int c = 0; c < k; c++)
            {
                if (counts[c] > 0)
                {
                    centersL[c] = sumL[c] / counts[c];
                    centersA[c] = sumA[c] / counts[c];
                    centersB[c] = sumB[c] / counts[c];
                }
            }

            if (!changed && iter > 0)
                break;
        }

        var result = new List<ColorPoint>(k);
        for (int c = 0; c < k; c++)
        {
            if (counts[c] <= 0)
                continue;

            double r = sumR[c] / counts[c];
            double g = sumG[c] / counts[c];
            double b = sumBlue[c] / counts[c];
            var (l, aLab, bLab) = RgbToOklab(r, g, b);
            result.Add(new ColorPoint(r, g, b, l, aLab, bLab, counts[c]));
        }

        return result;
    }

    private static List<ColorPoint> MergeNearbyClusters(List<ColorPoint> clusters, double threshold)
    {
        if (clusters.Count <= 1)
            return clusters;

        double threshSq = threshold * threshold;
        var sorted = clusters.OrderByDescending(c => c.Count).ToList();
        var merged = new List<ColorPoint>(sorted.Count);

        foreach (var cand in sorted)
        {
            int mergeIdx = -1;
            double bestD2 = threshSq;
            for (int i = 0; i < merged.Count; i++)
            {
                var ex = merged[i];
                double dl = cand.L - ex.L;
                double da = cand.A - ex.A;
                double db = cand.B - ex.B;
                double d2 = dl * dl + da * da + db * db;
                if (d2 < bestD2)
                {
                    bestD2 = d2;
                    mergeIdx = i;
                }
            }

            if (mergeIdx >= 0)
            {
                var ex = merged[mergeIdx];
                long total = ex.Count + cand.Count;
                double r = (ex.R * ex.Count + cand.R * cand.Count) / total;
                double g = (ex.G * ex.Count + cand.G * cand.Count) / total;
                double b = (ex.BChan * ex.Count + cand.BChan * cand.Count) / total;
                var (l, aLab, bLab) = RgbToOklab(r, g, b);
                merged[mergeIdx] = new ColorPoint(r, g, b, l, aLab, bLab, total);
            }
            else
            {
                merged.Add(cand);
            }
        }

        return merged;
    }

    private static uint[] PackClusterResults(List<ColorPoint> clusters, long totalOpaque)
    {
        var result = new uint[clusters.Count];
        for (int i = 0; i < clusters.Count; i++)
        {
            var c = clusters[i];
            byte r = (byte)Math.Clamp((int)Math.Round(c.R), 0, 255);
            byte g = (byte)Math.Clamp((int)Math.Round(c.G), 0, 255);
            byte b = (byte)Math.Clamp((int)Math.Round(c.BChan), 0, 255);
            int pct = (int)Math.Round(c.Count * 100.0 / Math.Max(1, totalOpaque));
            byte w = (byte)Math.Clamp(pct, 1, 100);
            result[i] = PackSwatch(r, g, b, w);
        }
        return result;
    }

    // Standard Björn Ottosson sRGB (0..255) -> OKLab conversion
    public static (double L, double A, double B) RgbToOklab(double r255, double g255, double b255)
    {
        double lr = SrgbToLinear(r255 / 255.0);
        double lg = SrgbToLinear(g255 / 255.0);
        double lb = SrgbToLinear(b255 / 255.0);

        double l = 0.4122214708 * lr + 0.5363325363 * lg + 0.0514459929 * lb;
        double m = 0.2119034982 * lr + 0.6806995451 * lg + 0.1073969566 * lb;
        double s = 0.0883024619 * lr + 0.2817188376 * lg + 0.6299787005 * lb;

        double lCbrt = Math.Cbrt(l);
        double mCbrt = Math.Cbrt(m);
        double sCbrt = Math.Cbrt(s);

        return (
            0.2104542553 * lCbrt + 0.7936177850 * mCbrt - 0.0040720468 * sCbrt,
            1.9779984951 * lCbrt - 2.4285922050 * mCbrt + 0.4505937099 * sCbrt,
            0.0259040371 * lCbrt + 0.7827717662 * mCbrt - 0.8086757660 * sCbrt);
    }

    private static double SrgbToLinear(double c)
    {
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }

    private struct BucketAccum
    {
        public long SumR;
        public long SumG;
        public long SumB;
        public long Count;
    }

    private readonly struct ColorPoint(double r, double g, double bChan, double l, double a, double b, long count)
    {
        public double R { get; } = r;
        public double G { get; } = g;
        public double BChan { get; } = bChan;
        public double L { get; } = l;
        public double A { get; } = a;
        public double B { get; } = b;
        public long Count { get; } = count;
    }
}
