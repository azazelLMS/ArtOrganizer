using System.IO;
using System.Text;
using MeishuGuanli.Core;
using Xunit;

namespace MeishuGuanli.Tests;

public class EncodingAndIgnoreTests
{
    [Fact]
    public void DecodeBytes_DetectsUtf8_Utf8Sig_And_Gb18030_AndNormalizesLineEndings()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        string sample = "第一行：红骑士\r\n第二行：幽蓝小鬼\r第三行";

        // UTF-8 without BOM
        byte[] utf8 = new UTF8Encoding(false).GetBytes(sample);
        var (t1, enc1) = TextEncodingHelper.DecodeBytes(utf8);
        Assert.Equal("UTF-8", enc1);
        Assert.Equal("第一行：红骑士\n第二行：幽蓝小鬼\n第三行", t1);

        // UTF-8 with BOM (UTF-8-SIG)
        byte[] utf8Sig = new UTF8Encoding(true).GetPreamble().Concat(utf8).ToArray();
        var (t2, enc2) = TextEncodingHelper.DecodeBytes(utf8Sig);
        Assert.Equal("UTF-8-SIG", enc2);
        Assert.Equal("第一行：红骑士\n第二行：幽蓝小鬼\n第三行", t2);

        // GB18030 / GBK
        byte[] gb = Encoding.GetEncoding("GB18030").GetBytes(sample);
        var (t3, enc3) = TextEncodingHelper.DecodeBytes(gb);
        Assert.Equal("GB18030", enc3);
        Assert.Equal("第一行：红骑士\n第二行：幽蓝小鬼\n第三行", t3);
    }

    [Fact]
    public void ReadAllTextWithRetry_ZeroLock_AllowsConcurrentWriter()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string file = Path.Combine(tempDir, "concurrent.md");
        try
        {
            File.WriteAllText(file, "hello 世界", new UTF8Encoding(false));

            // Keep a writer handle open with ReadWrite sharing (simulating Python bot writing)
            using (var writer = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete))
            {
                var (text, enc) = TextEncodingHelper.ReadAllTextWithRetry(file);
                Assert.Equal("UTF-8", enc);
                Assert.Equal("hello 世界", text);

                // Writer can still write while reader ran
                byte[] extra = Encoding.UTF8.GetBytes("\nupdated");
                writer.Seek(0, SeekOrigin.End);
                writer.Write(extra, 0, extra.Length);
                writer.Flush();
            }

            var (afterText, _) = TextEncodingHelper.ReadAllTextWithRetry(file);
            Assert.Contains("updated", afterText);
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    [Theory]
    [InlineData("游戏动画-长期记忆", false, true)]
    [InlineData("__pycache__", false, true)]
    [InlineData(".git", false, true)]
    [InlineData("node_modules", false, true)]
    [InlineData(".forge", false, true)]
    [InlineData(".jump-raw.forge-cli-abc123", false, true)]
    [InlineData("red-knight-wheel", false, false)]
    [InlineData(".forge", true, false)]
    [InlineData("游戏动画-长期记忆", true, false)]
    public void ShouldIgnoreDirectory_RespectsDefaultRulesAndToggle(string dirName, bool showHidden, bool expectedIgnored)
    {
        string[] ignored = ["游戏动画-长期记忆", "__pycache__", ".git", "node_modules"];
        Assert.Equal(expectedIgnored, AssetScanner.ShouldIgnoreDirectory(dirName, showHidden, ignored));
    }
}
