using System.IO;
using MeishuGuanli.Core;
using Xunit;

namespace MeishuGuanli.Tests;

public class MarkdownServiceTests
{
    [Fact]
    public void ExpandBracesAndRanges_HandlesSingleBrace_DoubleBraceCartesian_AndIntegerRanges()
    {
        var single = MarkdownService.ExpandBracesAndRanges("kit/platform-{left,mid,right}-raw.png");
        Assert.Equal(
            ["kit/platform-left-raw.png", "kit/platform-mid-raw.png", "kit/platform-right-raw.png"],
            single);

        var cartesian = MarkdownService.ExpandBracesAndRanges("preview/{A,B}-{32,200}.png");
        Assert.Equal(
            ["preview/A-32.png", "preview/A-200.png", "preview/B-32.png", "preview/B-200.png"],
            cartesian);

        var range = MarkdownService.ExpandBracesAndRanges("sprites/attack-slash/attack-slash-1..6.png");
        Assert.Equal(6, range.Count);
        Assert.Equal("sprites/attack-slash/attack-slash-1.png", range[0]);
        Assert.Equal("sprites/attack-slash/attack-slash-6.png", range[5]);
    }

    [Fact]
    public void FixHeaderlessPipeTables_InsertsHeaderAndSeparatorForOrphanPipeBlock()
    {
        string md = """
            ![](sprites/walk-v3-fresh/strip.png)

            | `preview/a.png` | 100×100 | RGBA | 说明A |
            | `preview/b.gif` | 200×200 | GIF | 说明B |
            """;

        string fixedMd = MarkdownService.FixHeaderlessPipeTables(md);
        Assert.Contains("|---|---|---|---|", fixedMd);
    }

    [Fact]
    public void ExpandShorthandPaths_ResolvesSuffixShorthands_AndDirInheritance_AndBrokenLinks()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "MeishuGuanli_MdTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(tempDir, "preview"));
        Directory.CreateDirectory(Path.Combine(tempDir, "master"));
        Directory.CreateDirectory(Path.Combine(tempDir, "variants", "ice"));

        try
        {
            File.WriteAllBytes(Path.Combine(tempDir, "preview", "all-on-map-scythe-x4.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "preview", "all-on-map-scythe-480x270.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "preview", "compare-01c-vs-01g-muscular-leg.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "preview", "compare-01c-vs-01g-whitebg.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "master", "game-44px.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "master", "game-44px-18c.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "variants", "ice", "grunt-ice-walk-32.png"), [1]);
            File.WriteAllBytes(Path.Combine(tempDir, "variants", "ice", "grunt-ice-attack-32.png"), [1]);

            // Suffix replacing last token (-x4 -> -480x270.png)
            var r1 = MarkdownService.ExpandShorthandPaths("-480x270.png", tempDir, "preview", "preview/all-on-map-scythe-x4.png");
            Assert.Single(r1);
            Assert.True(r1[0].Exists);
            Assert.Equal("preview/all-on-map-scythe-480x270.png", r1[0].NormalizedPath);

            // Suffix replacing last TWO tokens (-muscular-leg -> -whitebg.png)
            var r2 = MarkdownService.ExpandShorthandPaths("-whitebg.png", tempDir, "preview", "preview/compare-01c-vs-01g-muscular-leg.png");
            Assert.Single(r2);
            Assert.True(r2[0].Exists);
            Assert.Equal("preview/compare-01c-vs-01g-whitebg.png", r2[0].NormalizedPath);

            // Suffix appending to full stem (game-44px + -18c.png)
            var r3 = MarkdownService.ExpandShorthandPaths("-18c.png", tempDir, "master", "master/game-44px.png");
            Assert.Single(r3);
            Assert.True(r3[0].Exists);
            Assert.Equal("master/game-44px-18c.png", r3[0].NormalizedPath);

            // Bare filename brace expansion inheriting directory from preceding cell
            var r4 = MarkdownService.ExpandShorthandPaths("grunt-ice-{walk-32,attack-32}.png", tempDir, "variants/ice", null);
            Assert.Equal(2, r4.Count);
            Assert.All(r4, c => Assert.True(c.Exists));

            // Broken absolute path
            var r5 = MarkdownService.ExpandShorthandPaths(@"Z:\nonexistent-bao-li\shoot-instant.png", tempDir);
            Assert.Single(r5);
            Assert.False(r5[0].Exists);
            Assert.True(r5[0].IsAbsoluteSource);
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    [Fact]
    public void RenderDocument_HandlesExternalLinks_HeaderlessTables_AndBrokenLinksSafely()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Render_" + Guid.NewGuid().ToString("N"));
        string projDir = Path.Combine(tempDir, "demo-proj");
        Directory.CreateDirectory(projDir);
        try
        {
            string docPath = Path.Combine(projDir, "图片说明.md");
            File.WriteAllText(docPath, """
                # Demo
                参考：[perfectPixel](https://github.com/theamusing/perfectPixel)
                历史断链：`Z:\missing\old.png`
                缺失图片：![](missing/ghost.png)

                | `missing/a.png` | 32×32 | RGBA | 测试无表头表 |
                """);

            var scanner = new AssetScanner();
            var snap = scanner.Scan(tempDir, false, []);
            var rendered = MarkdownService.RenderDocument(docPath, "demo-proj", false, snap, "demo-proj");

            Assert.True(rendered.HasDoc);
            Assert.Contains("data-action=\"open-external\"", rendered.Html);
            Assert.Contains("broken-chip", rendered.Html);
            Assert.Contains("md-broken-img", rendered.Html);
            Assert.Contains("<table>", rendered.Html);
            Assert.True(rendered.BrokenLinkCount >= 3);
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }
}
