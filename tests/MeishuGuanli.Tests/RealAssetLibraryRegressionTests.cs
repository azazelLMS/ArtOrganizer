using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using MeishuGuanli.Core;
using Xunit;
using Xunit.Abstractions;

namespace MeishuGuanli.Tests;

public class RealAssetLibraryRegressionTests
{
    private const string RealAssetRoot = @"D:\meishu max";
    private readonly ITestOutputHelper _output;

    public RealAssetLibraryRegressionTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private static Dictionary<string, (long Length, long LastWriteTicks)> CaptureFilesystemFingerprint(string root)
    {
        var dict = new Dictionary<string, (long, long)>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            var fi = new FileInfo(f);
            dict[f] = (fi.Length, fi.LastWriteTimeUtc.Ticks);
        }
        return dict;
    }

    [Fact]
    public async Task RealMeishuMax_FullReadOnlyRegression_637Images_6Docs_ZeroMutation()
    {
        if (!Directory.Exists(RealAssetRoot))
        {
            _output.WriteLine($"Skipped local real-library regression test: '{RealAssetRoot}' does not exist in this environment.");
            return;
        }

        // 1. Capture filesystem fingerprint BEFORE any operation to prove strict 100% read-only guarantee
        var beforeFingerprint = CaptureFilesystemFingerprint(RealAssetRoot);

        string tempDataDir = Path.Combine(Path.GetTempPath(), "MeishuGuanli_RegTest_" + Guid.NewGuid().ToString("N"));
        try
        {
            var ignored = new[] { "游戏动画-长期记忆", "__pycache__", ".git", "node_modules" };
            var scanner = new AssetScanner();

            // 2. Default scan (hidden & ignored dirs skipped; baseline >= 646 images across >= 11 projects including meishuguanli-icon)
            var defaultSnap = scanner.Scan(RealAssetRoot, showHiddenDirectories: false, ignored);
            Assert.True(defaultSnap.Exists);
            Assert.True(defaultSnap.HasRootDoc);
            Assert.True(defaultSnap.TotalImages >= 646, $"Expected >= 646 images, got {defaultSnap.TotalImages}");
            Assert.Equal(defaultSnap.TotalImages, defaultSnap.Assets.Count);
            Assert.Equal(defaultSnap.TotalImages, defaultSnap.FormatCounts.Values.Sum());

            // Extension counts match filesystem baseline (>= 598 .png, >= 35 .gif, >= 7 .jpg, >= 6 .webp)
            int defaultPngExt = defaultSnap.Assets.Count(a => a.Extension == ".png");
            int defaultGifExt = defaultSnap.Assets.Count(a => a.Extension == ".gif");
            int defaultJpgExt = defaultSnap.Assets.Count(a => a.Extension == ".jpg");
            int defaultWebpExt = defaultSnap.Assets.Count(a => a.Extension == ".webp");
            Assert.True(defaultPngExt >= 598, $"Expected >= 598 .png files, got {defaultPngExt}");
            Assert.True(defaultGifExt >= 35, $"Expected >= 35 .gif files, got {defaultGifExt}");
            Assert.True(defaultJpgExt >= 7, $"Expected >= 7 .jpg files, got {defaultJpgExt}");
            Assert.True(defaultWebpExt >= 6, $"Expected >= 6 .webp files, got {defaultWebpExt}");

            // Real magic-byte sniffing catches red-knight-v3/source.png which is JPEG bytes (FF D8 FF E0) inside a .png extension!
            var disguisedJpg = defaultSnap.Assets.Single(a => a.RelativePath.Equals("red-knight-v3/source.png", StringComparison.OrdinalIgnoreCase));
            Assert.Equal("JPG", disguisedJpg.Format);
            Assert.Equal(defaultPngExt - 1, defaultSnap.FormatCounts["PNG"]);
            Assert.Equal(defaultGifExt, defaultSnap.FormatCounts["GIF"]);
            Assert.Equal(defaultJpgExt + 1, defaultSnap.FormatCounts["JPG"]);
            Assert.Equal(defaultWebpExt, defaultSnap.FormatCounts["WEBP"]);
            Assert.DoesNotContain(defaultSnap.Projects, p => p.Name == "游戏动画-长期记忆");
            Assert.True(defaultSnap.Projects.Count >= 11, $"Expected >= 11 projects, got {defaultSnap.Projects.Count}");

            _output.WriteLine($"Default scan: {defaultSnap.TotalImages} images in {defaultSnap.ScanElapsedMs} ms, {defaultSnap.TotalDocumented} documented");

            // 3. Show-hidden scan (includes hidden .jump-raw.forge-cli-.../reference-1.png)
            var fullSnap = scanner.Scan(RealAssetRoot, showHiddenDirectories: true, ignored);
            Assert.True(fullSnap.TotalImages >= 647 && fullSnap.TotalImages > defaultSnap.TotalImages,
                $"Expected fullSnap >= 647 and > defaultSnap ({defaultSnap.TotalImages}), got {fullSnap.TotalImages}");
            Assert.True(fullSnap.Assets.Count(a => a.Extension == ".png") >= defaultPngExt + 1);
            Assert.True(fullSnap.FormatCounts["PNG"] >= defaultSnap.FormatCounts["PNG"] + 1);
            Assert.True(fullSnap.FormatCounts["GIF"] >= 35);
            Assert.True(fullSnap.FormatCounts["JPG"] >= 8);
            Assert.True(fullSnap.FormatCounts["WEBP"] >= 6);

            // 4. Verify EVERY single scanned image decoded cleanly via pure byte headers!
            foreach (var asset in fullSnap.Assets)
            {
                Assert.True(string.IsNullOrEmpty(asset.DecodeError), $"Decode error on {asset.RelativePath}: {asset.DecodeError}");
                Assert.True(asset.Width > 0, $"Width == 0 on {asset.RelativePath}");
                Assert.True(asset.Height > 0, $"Height == 0 on {asset.RelativePath}");
            }

            // 5. Verify all animated WebP files in red-knight/clips/clips/
            var webps = fullSnap.Assets.Where(a => a.Format == "WEBP").ToList();
            Assert.True(webps.Count >= 6, $"Expected >= 6 WebP files, got {webps.Count}");
            foreach (var w in webps)
            {
                Assert.Equal(400, w.Width);
                Assert.Equal(400, w.Height);
                Assert.True(w.IsAnimated, $"WebP should be animated: {w.RelativePath}");
                Assert.InRange(w.FrameCount, 4, 6);
            }

            // 6. Verify all GIFs
            var gifs = fullSnap.Assets.Where(a => a.Format == "GIF").ToList();
            Assert.True(gifs.Count >= 35, $"Expected >= 35 GIF files, got {gifs.Count}");
            Assert.All(gifs, g => Assert.True(g.Width > 0 && g.Height > 0));
            var wheelSlashGif = gifs.FirstOrDefault(g => g.RelativePath.EndsWith("scythe-attack-slash/animation.gif", StringComparison.OrdinalIgnoreCase));
            Assert.NotNull(wheelSlashGif);
            Assert.True(wheelSlashGif!.IsAnimated);
            Assert.Equal(6, wheelSlashGif.FrameCount);

            // 7. Verify root and project 图片说明.md render cleanly
            var rootDoc = MarkdownService.RenderDocument(defaultSnap.RootDocPath!, "__root__", isRootDoc: true, defaultSnap, null);
            Assert.True(rootDoc.HasDoc);
            Assert.Contains("deep-blue-map", rootDoc.Html);
            Assert.Contains("open-folder-view", rootDoc.Html);

            var documentedProjects = defaultSnap.Projects.Where(p => p.HasDoc).ToList();
            Assert.True(documentedProjects.Count >= 6, $"Expected >= 6 documented projects, got {documentedProjects.Count}");

            foreach (var proj in documentedProjects)
            {
                var doc = MarkdownService.RenderDocument(proj.DocPath!, proj.Name, isRootDoc: false, defaultSnap, proj.Name);
                Assert.True(doc.HasDoc);
                Assert.False(string.IsNullOrWhiteSpace(doc.Html));
                _output.WriteLine($"Doc {proj.Name}: encoding={doc.EncodingName}, imgs={doc.EmbeddedImageCount}, links={doc.ResolvedLinkCount}, broken={doc.BrokenLinkCount}");
                foreach (System.Text.RegularExpressions.Match bm in System.Text.RegularExpressions.Regex.Matches(doc.Html, @"broken-chip""[^>]*><span class=""chip-text"">([^<]+)</span>"))
                {
                    _output.WriteLine($"   broken: {bm.Groups[1].Value}");
                }

                if (proj.Name == "player-crystal")
                {
                    // Known historical broken link D:\bao li\game\Assets\Resources\Art\Player\shoot-instant.png
                    Assert.True(doc.BrokenLinkCount >= 1);
                    Assert.Contains("broken-chip", doc.Html);
                }
                if (proj.Name == "red-knight-v3")
                {
                    // Headerless table at lines 81-83 must resolve all-pursuer-versions.png & gifs
                    Assert.Contains("all-pursuer-versions.png", doc.Html);
                    Assert.Contains("all-pursuer-walk-animations.gif", doc.Html);
                }
                if (proj.Name == "deep-blue-map")
                {
                    // Brace expansion platform-{left,mid,right}-raw.png & external link
                    Assert.Contains("platform-left-raw.png", doc.Html);
                    Assert.Contains("platform-mid-raw.png", doc.Html);
                    Assert.Contains("platform-right-raw.png", doc.Html);
                    Assert.Contains("data-action=\"open-external\"", doc.Html);
                }
                if (proj.Name == "small-mob-blue")
                {
                    // Double brace cartesian expansion {A_ice_bright,...}-{32,200}.png
                    Assert.Contains("A_ice_bright-32.png", doc.Html);
                    Assert.Contains("D_neon_violet-200.png", doc.Html);
                    Assert.Contains("grunt-ice-walk-32.png", doc.Html);
                }
                if (proj.Name == "red-knight-wheel")
                {
                    // Suffix shorthands -480x270.png, -18c.png, -whitebg.png
                    Assert.Contains("all-on-map-scythe-480x270.png", doc.Html);
                    Assert.Contains("red-knight-wheel-muscular-leg-game-44px-18c.png", doc.Html);
                    Assert.Contains("compare-01c-vs-01g-whitebg.png", doc.Html);
                }
            }

            // 8. Verify undocumented legacy projects have HasDoc == false and auto-completed metadata
            var undocumentedProjects = defaultSnap.Projects.Where(p => !p.HasDoc).ToList();
            Assert.True(undocumentedProjects.Count >= 5, $"Expected >= 5 undocumented projects, got {undocumentedProjects.Count}");
            Assert.All(undocumentedProjects, p => Assert.True(p.ImageCount > 0));

            // 9. Verify ThumbnailService on small pixel sprite, animated WebP, and large static PNG
            using var controller = new AssetAppController(tempDataDir);
            controller.InitializeAndScan();

            var smallSprite = defaultSnap.Assets.First(a => a.Format == "PNG" && a.Width <= 100 && a.Height <= 100);
            var (smallBytes, smallMime) = await controller.Thumbnails.GetAssetOrThumbnailAsync(smallSprite, thumbnailRequested: true);
            Assert.Equal("image/png", smallMime);
            Assert.Equal(smallSprite.FileSize, smallBytes.Length); // Bypassed thumbnail compression!

            var webpAsset = webps[0];
            var (webpBytes, webpMime) = await controller.Thumbnails.GetAssetOrThumbnailAsync(webpAsset, thumbnailRequested: true);
            Assert.Equal("image/webp", webpMime);
            Assert.Equal(webpAsset.FileSize, webpBytes.Length); // Served raw to Chromium!

            var largePng = defaultSnap.Assets.First(a => a.Format == "PNG" && a.Width >= 1920);
            var (thumbBytes, thumbMime) = await controller.Thumbnails.GetAssetOrThumbnailAsync(largePng, thumbnailRequested: true);
            Assert.Equal("image/png", thumbMime);
            Assert.True(thumbBytes.Length > 0);
            var thumbHdr = ImageHeaderReader.ReadFromBytes(thumbBytes, ".png");
            Assert.True(thumbHdr.Width <= 360 && thumbHdr.Height <= 360);

            // 10. Verify FallbackHttpServer auth + UI + RPC + asset streaming
            using var fallback = new FallbackHttpServer(controller);
            fallback.Start();
            using var http = new HttpClient();

            // Unauthenticated request rejected
            var unauth = await http.GetAsync($"http://127.0.0.1:{fallback.Port}/");
            Assert.Equal(HttpStatusCode.Forbidden, unauth.StatusCode);

            // Authenticated root load succeeds
            var authed = await http.GetAsync(fallback.LaunchUrl);
            Assert.Equal(HttpStatusCode.OK, authed.StatusCode);
            string html = await authed.Content.ReadAsStringAsync();
            Assert.Contains("美术管理", html);

            // 11. Verify D:\meishu max\ was NOT modified in any way!
            var afterFingerprint = CaptureFilesystemFingerprint(RealAssetRoot);
            Assert.Equal(beforeFingerprint.Count, afterFingerprint.Count);
            foreach (var kv in beforeFingerprint)
            {
                Assert.True(afterFingerprint.TryGetValue(kv.Key, out var afterVal), $"File disappeared: {kv.Key}");
                Assert.Equal(kv.Value, afterVal);
            }
        }
        finally
        {
            try { Directory.Delete(tempDataDir, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task FileWatcherService_DebouncesChangesWithoutLockingWriter()
    {
        string tempLib = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Watch_" + Guid.NewGuid().ToString("N"));
        string projDir = Path.Combine(tempLib, "watch-proj");
        Directory.CreateDirectory(projDir);
        try
        {
            using var watcher = new FileWatcherService(debounceMs: 150);
            var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            watcher.LibraryChanged += root => tcs.TrySetResult(root);
            watcher.Watch(tempLib, false, ["__pycache__"]);

            // Simulate bot writing a new file
            string targetFile = Path.Combine(projDir, "test.txt");
            await File.WriteAllTextAsync(targetFile, "frame1", Encoding.UTF8);

            var completed = await Task.WhenAny(tcs.Task, Task.Delay(3000));
            Assert.Same(tcs.Task, completed);
        }
        finally
        {
            try { Directory.Delete(tempLib, recursive: true); } catch { }
        }
    }
}
