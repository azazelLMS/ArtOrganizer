using System.IO;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MeishuGuanli.Core;
using Xunit;

namespace MeishuGuanli.Tests;

public class RelatedCharacterTests
{
    private static byte[] CreatePngBytes(int width, int height, Func<int, int, (byte R, byte G, byte B, byte A)> pixelFunc)
    {
        int stride = width * 4;
        byte[] bgra = new byte[stride * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var (r, g, b, a) = pixelFunc(x, y);
                int idx = y * stride + x * 4;
                bgra[idx] = b;
                bgra[idx + 1] = g;
                bgra[idx + 2] = r;
                bgra[idx + 3] = a;
            }
        }

        var bmp = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, bgra, stride);
        bmp.Freeze();
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using var ms = new MemoryStream();
        encoder.Save(ms);
        return ms.ToArray();
    }

    // Asymmetric knight-like silhouette (facing right with raised weapon on right side)
    private static bool IsKnightPixel(int x, int y, int size = 48, bool flip = false)
    {
        int lx = flip ? (size - 1 - x) : x;
        // Head
        if (lx >= 18 && lx <= 26 && y >= 6 && y <= 14) return true;
        // Torso
        if (lx >= 16 && lx <= 28 && y >= 15 && y <= 31) return true;
        // Cape trailing left
        if (lx >= 10 && lx <= 16 && y >= 18 && y <= 34) return true;
        // Sword raised right
        if (lx >= 29 && lx <= 42 && y >= 12 && y <= 17) return true;
        if (lx >= 36 && lx <= 40 && y >= 6 && y <= 12) return true;
        // Legs
        if (lx >= 17 && lx <= 21 && y >= 32 && y <= 43) return true;
        if (lx >= 24 && lx <= 28 && y >= 32 && y <= 43) return true;
        return false;
    }

    private static (byte R, byte G, byte B, byte A) KnightColor(int x, int y, bool blueVariant, bool flip = false)
    {
        if (!IsKnightPixel(x, y, 48, flip)) return (0, 0, 0, 0);
        int lx = flip ? (47 - x) : x;
        bool isWeapon = lx >= 29 && y <= 17;
        if (isWeapon) return (220, 232, 248, 255);
        return blueVariant ? ((byte)40, (byte)130, (byte)230, (byte)255) : ((byte)210, (byte)46, (byte)46, (byte)255);
    }

    [Fact]
    public void ExtractTokenProfile_StripsStopwordsAndGroupsCharacterVersions()
    {
        var v2 = new AssetItem
        {
            ProjectName = "red-knight-v2",
            Subfolder = "sprites/attack",
            FileName = "frame-003.png"
        };
        var v3 = new AssetItem
        {
            ProjectName = "red-knight-v3",
            Subfolder = "clips/frames",
            FileName = "animation-fresh.gif"
        };

        var p2 = RelatedCharacterMatcher.ExtractTokenProfile(v2);
        var p3 = RelatedCharacterMatcher.ExtractTokenProfile(v3);

        Assert.Contains("red-knight", p2.StemPhrases);
        Assert.Contains("red-knight", p3.StemPhrases);
        Assert.DoesNotContain("frame", p2.PrimaryTokens);
        Assert.DoesNotContain("attack", p2.PrimaryTokens);

        double sim = RelatedCharacterMatcher.ComputeTokenSimilarity(p2, p3);
        Assert.True(sim >= 0.90, $"Expected high stem similarity, got {sim:F3}");
    }

    [Fact]
    public void CharacterFeatureExtractor_RemovesSolidMagentaBackgroundViaFloodFill()
    {
        byte[] png = CreatePngBytes(48, 48, (x, y) =>
            IsKnightPixel(x, y) ? KnightColor(x, y, blueVariant: false) : ((byte)255, (byte)0, (byte)255, (byte)255));

        var feat = CharacterFeatureExtractor.ExtractFromBytes(png);
        Assert.NotNull(feat);
        Assert.True(feat!.HasContent);
        Assert.True(feat.BgRemovedByFloodFill);
        Assert.False(feat.IsFullBleedBg);
        Assert.InRange(feat.FgRatio, 0.10f, 0.65f);
    }

    [Fact]
    public void CharacterFeatureExtractor_MirrorInvariantAndRecolorVariantMatchHigh()
    {
        byte[] rightRed = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false, flip: false));
        byte[] leftRed = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false, flip: true));
        byte[] rightBlue = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: true, flip: false));
        byte[] flatBox = CreatePngBytes(48, 48, (x, y) =>
            x >= 4 && x < 44 && y >= 22 && y < 40 ? ((byte)100, (byte)120, (byte)110, (byte)255) : ((byte)0, (byte)0, (byte)0, (byte)0));

        var fRightRed = CharacterFeatureExtractor.ExtractFromBytes(rightRed)!;
        var fLeftRed = CharacterFeatureExtractor.ExtractFromBytes(leftRed)!;
        var fRightBlue = CharacterFeatureExtractor.ExtractFromBytes(rightBlue)!;
        var fBox = CharacterFeatureExtractor.ExtractFromBytes(flatBox)!;

        double simFlipped = RelatedCharacterMatcher.ComputeVisualSimilarity(fRightRed, fLeftRed);
        double simRecolor = RelatedCharacterMatcher.ComputeVisualSimilarity(fRightRed, fRightBlue);
        double simUnrelated = RelatedCharacterMatcher.ComputeVisualSimilarity(fRightRed, fBox);

        Assert.True(simFlipped >= 0.90, $"Expected mirrored knight similarity >= 0.90, got {simFlipped:F3}");
        Assert.True(simRecolor >= 0.90, $"Expected recolored knight similarity >= 0.90, got {simRecolor:F3}");
        Assert.True(simUnrelated < 0.68, $"Expected unrelated box similarity < 0.68, got {simUnrelated:F3}");
    }

    [Fact]
    public void CharacterFeatureExtractor_SlicesSpriteSheetToMatchSingleFrame()
    {
        byte[] single = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false));
        // 3-column horizontal sprite sheet with generous blank gaps
        byte[] sheet = CreatePngBytes(180, 48, (x, y) =>
        {
            int cell = x / 60;
            int localX = x % 60;
            if (localX >= 6 && localX < 54)
                return KnightColor(localX - 6, y, blueVariant: false);
            return (0, 0, 0, 0);
        });

        var fSingle = CharacterFeatureExtractor.ExtractFromBytes(single)!;
        var fSheet = CharacterFeatureExtractor.ExtractFromBytes(sheet)!;

        Assert.True(fSheet.IsSpriteSheet);
        double sim = RelatedCharacterMatcher.ComputeVisualSimilarity(fSingle, fSheet);
        Assert.True(sim >= 0.88, $"Expected single frame vs sprite sheet similarity >= 0.88, got {sim:F3}");
    }

    [Fact]
    public void FindRelated_RespectsModesScopesAndAntiFalsePositiveGating()
    {
        byte[] redBytes = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false));
        byte[] redFlipBytes = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false, flip: true));
        byte[] blueBytes = CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: true));
        byte[] bgBytes = CreatePngBytes(48, 48, (x, y) => (18, 120, 42, 255));

        var src = new AssetItem
        {
            Id = "src",
            ProjectKey = "lib|red-knight-v1",
            ProjectName = "red-knight-v1",
            Subfolder = "sprites",
            FileName = "frame-01.png",
            Width = 48, Height = 48,
            Palette = ColorPaletteExtractor.ExtractFromBytes(redBytes)
        };
        var sameSeriesExternal = new AssetItem
        {
            Id = "ext-red",
            ProjectKey = "lib|red-knight-v2",
            ProjectName = "red-knight-v2",
            Subfolder = "clips",
            FileName = "animation.gif",
            Width = 48, Height = 48,
            Palette = ColorPaletteExtractor.ExtractFromBytes(redFlipBytes)
        };
        var recolorVariant = new AssetItem
        {
            Id = "blue-var",
            ProjectKey = "lib|knight-blue",
            ProjectName = "knight-blue",
            Subfolder = "idle",
            FileName = "idle-01.png",
            Width = 48, Height = 48,
            Palette = ColorPaletteExtractor.ExtractFromBytes(blueBytes)
        };
        var unrelatedInSameProject = new AssetItem
        {
            Id = "same-proj-bg",
            ProjectKey = "lib|red-knight-v1",
            ProjectName = "red-knight-v1",
            Subfolder = "sprites",
            FileName = "green-backdrop.png",
            Width = 48, Height = 48,
            Palette = ColorPaletteExtractor.ExtractFromBytes(bgBytes)
        };

        var snap = new LibrarySnapshot
        {
            Assets = [src, sameSeriesExternal, recolorVariant, unrelatedInSameProject]
        };
        var feats = new Dictionary<string, CharacterVisualFeature>
        {
            ["src"] = CharacterFeatureExtractor.ExtractFromBytes(redBytes)!,
            ["ext-red"] = CharacterFeatureExtractor.ExtractFromBytes(redFlipBytes)!,
            ["blue-var"] = CharacterFeatureExtractor.ExtractFromBytes(blueBytes)!,
            ["same-proj-bg"] = CharacterFeatureExtractor.ExtractFromBytes(bgBytes)!
        };

        var balanced = RelatedCharacterMatcher.FindRelated(snap, src, feats["src"], a => feats[a.Id], mode: "balanced", scope: "all");
        Assert.NotEmpty(balanced);
        Assert.Equal("ext-red", balanced[0].AssetId);
        Assert.DoesNotContain(balanced, m => m.AssetId == "src");
        Assert.DoesNotContain(balanced, m => m.AssetId == "same-proj-bg");

        var externalOnly = RelatedCharacterMatcher.FindRelated(snap, src, feats["src"], a => feats[a.Id], mode: "balanced", scope: "external");
        Assert.Contains(externalOnly, m => m.AssetId == "ext-red");

        var projectOnly = RelatedCharacterMatcher.FindRelated(snap, src, feats["src"], a => feats[a.Id], mode: "balanced", scope: "project");
        Assert.DoesNotContain(projectOnly, m => m.AssetId == "ext-red");

        var recolor = RelatedCharacterMatcher.FindRelated(snap, src, feats["src"], a => feats[a.Id], mode: "recolor", scope: "all");
        Assert.Contains(recolor, m => m.AssetId == "blue-var");
    }

    [Fact]
    public async Task AssetAppController_RpcFindRelatedCharactersWorksAndPersistsVisualCache()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Related_" + Guid.NewGuid().ToString("N"));
        string libDir = Path.Combine(tempRoot, "lib");
        string dataDir = Path.Combine(tempRoot, "data");
        string projA = Path.Combine(libDir, "red-knight-v1");
        string projB = Path.Combine(libDir, "red-knight-v2");
        string projC = Path.Combine(libDir, "forest-bg");
        Directory.CreateDirectory(projA);
        Directory.CreateDirectory(projB);
        Directory.CreateDirectory(projC);

        try
        {
            await File.WriteAllBytesAsync(Path.Combine(projA, "frame-01.png"),
                CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false, flip: false)));
            await File.WriteAllBytesAsync(Path.Combine(projB, "walk-02.png"),
                CreatePngBytes(48, 48, (x, y) => KnightColor(x, y, blueVariant: false, flip: true)));
            await File.WriteAllBytesAsync(Path.Combine(projC, "grass-bg.png"),
                CreatePngBytes(48, 48, (x, y) => (22, 130, 50, 255)));

            using var ctrl = new AssetAppController(dataDir);
            ctrl.Settings.Libraries = [libDir];
            ctrl.Settings.ActiveLibraries = [libDir];
            ctrl.Settings.ActiveLibraryPath = libDir;
            var snap = ctrl.ScanActiveLibrary();

            var srcAsset = snap.Assets.Single(a => a.FileName == "frame-01.png");
            // Pre-extract visual features deterministically so test has zero timing flake
            foreach (var a in snap.Assets)
                await ctrl.VisualIndex.GetOrExtractAsync(a);

            string req = JsonSerializer.Serialize(new
            {
                id = "t1",
                method = "findRelatedCharacters",
                @params = new { assetId = srcAsset.Id, mode = "balanced", scope = "all" }
            });
            string respJson = await ctrl.HandleRpcJsonAsync(req);
            using var doc = JsonDocument.Parse(respJson);
            Assert.True(doc.RootElement.GetProperty("ok").GetBoolean());

            var matches = doc.RootElement.GetProperty("result").GetProperty("matches");
            Assert.True(matches.GetArrayLength() >= 1);
            string topId = matches[0].GetProperty("assetId").GetString()!;
            Assert.Equal("walk-02.png", snap.AssetsById[topId].FileName);
            Assert.True(File.Exists(ctrl.SettingsStore.VisualCacheFilePath));
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }
    }
}
