using System.IO;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MeishuGuanli.Core;
using Xunit;

namespace MeishuGuanli.Tests;

public class ColorIndexTests
{
    private static byte[] CreateValidPngBytes(int width, int height, Func<int, int, (byte R, byte G, byte B, byte A)> pixelFunc)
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

    [Fact]
    public void PackAndUnpackSwatch_RoundTripsExactValues()
    {
        uint packed = ColorPaletteExtractor.PackSwatch(0xE5, 0x39, 0x35, 64);
        var (r, g, b, w) = ColorPaletteExtractor.UnpackSwatch(packed);
        Assert.Equal(0xE5, r);
        Assert.Equal(0x39, g);
        Assert.Equal(0x35, b);
        Assert.Equal(64, w);
    }

    [Fact]
    public void ExtractFromBgraPixels_IgnoresTransparentBackgroundAndPreservesExactPixelArtColors()
    {
        // 20x20 sprite: 50% transparent black (0,0,0,0), 35% vivid red, 15% vivid blue
        int w = 20, h = 20, stride = w * 4;
        byte[] bgra = new byte[stride * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int idx = y * stride + x * 4;
                if (y < 10)
                {
                    // Transparent black must be ignored!
                    bgra[idx] = 0; bgra[idx + 1] = 0; bgra[idx + 2] = 0; bgra[idx + 3] = 0;
                }
                else if (y < 17)
                {
                    // Red (220, 40, 40) -> 70% of opaque pixels
                    bgra[idx] = 40; bgra[idx + 1] = 40; bgra[idx + 2] = 220; bgra[idx + 3] = 255;
                }
                else
                {
                    // Blue (30, 110, 230) -> 30% of opaque pixels
                    bgra[idx] = 230; bgra[idx + 1] = 110; bgra[idx + 2] = 30; bgra[idx + 3] = 255;
                }
            }
        }

        uint[] palette = ColorPaletteExtractor.ExtractFromBgraPixels(bgra, w, h, stride);
        Assert.Equal(2, palette.Length);

        var first = ColorPaletteExtractor.UnpackSwatch(palette[0]);
        var second = ColorPaletteExtractor.UnpackSwatch(palette[1]);

        Assert.Equal((220, 40, 40, 70), (first.R, first.G, first.B, first.Weight));
        Assert.Equal((30, 110, 230, 30), (second.R, second.G, second.B, second.Weight));
    }

    [Fact]
    public void ExtractFromBgraPixels_FullyTransparentReturnsEmptyArray()
    {
        byte[] bgra = new byte[16 * 16 * 4]; // all zeros -> alpha = 0
        uint[] palette = ColorPaletteExtractor.ExtractFromBgraPixels(bgra, 16, 16, 16 * 4);
        Assert.NotNull(palette);
        Assert.Empty(palette);
    }

    [Fact]
    public void ExtractFromBytes_DecodesRealPngAndKeepsVividAccent()
    {
        // 64x64 image: mostly dark navy + a bright gold accent square (approx 9% area)
        byte[] png = CreateValidPngBytes(64, 64, (x, y) =>
        {
            if (x >= 20 && x < 39 && y >= 20 && y < 39)
                return (250, 200, 30, 255); // bright gold accent
            return (18, 28, 52, 255); // dark navy background
        });

        uint[]? palette = ColorPaletteExtractor.ExtractFromBytes(png);
        Assert.NotNull(palette);
        Assert.InRange(palette!.Length, 2, ColorPaletteExtractor.MaxSwatches);

        var unpacked = palette.Select(ColorPaletteExtractor.UnpackSwatch).ToList();
        Assert.Contains(unpacked, s => s.R > 220 && s.G > 170 && s.B < 60); // gold preserved
        Assert.Contains(unpacked, s => s.R < 40 && s.G < 50 && s.B > 35);   // navy preserved
    }

    [Fact]
    public async Task ColorIndexService_IndexesPersistsAndHydratesSynchronouslyOnReload()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Color_" + Guid.NewGuid().ToString("N"));
        string libDir = Path.Combine(tempRoot, "lib");
        string dataDir = Path.Combine(tempRoot, "data");
        Directory.CreateDirectory(Path.Combine(libDir, "icons"));

        try
        {
            File.WriteAllBytes(
                Path.Combine(libDir, "icons", "fire.png"),
                CreateValidPngBytes(32, 32, (_, _) => (230, 60, 40, 255)));
            File.WriteAllBytes(
                Path.Combine(libDir, "icons", "ice.png"),
                CreateValidPngBytes(32, 32, (_, _) => (40, 160, 240, 255)));

            string cachePath = Path.Combine(dataDir, "cache", "color-index-v1.json");
            var scanner = new AssetScanner();
            var snap1 = scanner.Scan(libDir, showHiddenDirectories: false, []);

            using (var svc1 = new ColorIndexService(cachePath))
            {
                var doneTcs = new TaskCompletionSource<ColorIndexBatchUpdate>(TaskCreationOptions.RunContinuationsAsynchronously);
                svc1.BatchUpdated += update =>
                {
                    if (!update.IsIndexing)
                        doneTcs.TrySetResult(update);
                };

                var initial = svc1.HydrateSnapshot(snap1);
                Assert.Equal(0, initial.Indexed);
                Assert.True(initial.IsIndexing);

                svc1.ScheduleIndexing(snap1);
                var finished = await doneTcs.Task.WaitAsync(TimeSpan.FromSeconds(10));

                Assert.False(finished.IsIndexing);
                Assert.Equal(2, finished.Indexed);
                Assert.All(snap1.Assets, a =>
                {
                    Assert.NotNull(a.Palette);
                    Assert.NotEmpty(a.Palette!);
                });
            }

            Assert.True(File.Exists(cachePath));

            // Reload fresh service: hydration must hit cache synchronously with zero background work
            var snap2 = scanner.Scan(libDir, showHiddenDirectories: false, []);
            using var svc2 = new ColorIndexService(cachePath);
            var hydrated = svc2.HydrateSnapshot(snap2);
            Assert.Equal(2, hydrated.Indexed);
            Assert.False(hydrated.IsIndexing);
            Assert.All(snap2.Assets, a => Assert.NotNull(a.Palette));
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task AssetAppController_ColorRpcs_SaveExternalPalettesAndReportStatus()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "MeishuGuanli_ColorRpc_" + Guid.NewGuid().ToString("N"));
        string libDir = Path.Combine(tempRoot, "lib");
        string dataDir = Path.Combine(tempRoot, "data");
        Directory.CreateDirectory(Path.Combine(libDir, "ui"));

        try
        {
            File.WriteAllBytes(
                Path.Combine(libDir, "ui", "badge.png"),
                CreateValidPngBytes(24, 24, (_, _) => (46, 204, 113, 255)));

            using var controller = new AssetAppController(dataDir);
            string switchReply = await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "1",
                method = "switchLibrary",
                @params = new { path = libDir }
            }));
            using (var doc = JsonDocument.Parse(switchReply))
            {
                Assert.True(doc.RootElement.GetProperty("ok").GetBoolean());
            }

            var asset = Assert.Single(controller.CurrentSnapshot.Assets);
            uint customSwatch = ColorPaletteExtractor.PackSwatch(0x12, 0xAB, 0xCD, 88);

            string saveReply = await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "2",
                method = "saveAssetPalettes",
                @params = new
                {
                    items = new[]
                    {
                        new { assetId = asset.Id, palette = new[] { customSwatch } }
                    }
                }
            }));

            using (var doc = JsonDocument.Parse(saveReply))
            {
                Assert.True(doc.RootElement.GetProperty("ok").GetBoolean());
            }

            Assert.NotNull(asset.Palette);
            Assert.Equal(customSwatch, asset.Palette![0]);

            string statusReply = await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "3",
                method = "getColorIndexStatus",
                @params = new { includePalettes = true }
            }));

            using var statusDoc = JsonDocument.Parse(statusReply);
            Assert.True(statusDoc.RootElement.GetProperty("ok").GetBoolean());
            var palettesEl = statusDoc.RootElement.GetProperty("result").GetProperty("palettes");
            Assert.True(palettesEl.TryGetProperty(asset.Id, out var savedPal));
            Assert.Equal(customSwatch, savedPal[0].GetUInt32());
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }
    }
}
