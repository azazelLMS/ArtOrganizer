using System.IO;
using System.Text;
using System.Text.Json;
using MeishuGuanli.Core;
using Xunit;

namespace MeishuGuanli.Tests;

public class MultiLibraryTests
{
    private static byte[] CreateMinimalPngBytes(int width, int height)
    {
        using var ms = new MemoryStream();
        // PNG signature
        ms.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        // IHDR chunk (13 bytes)
        byte[] ihdr = new byte[13];
        ihdr[0] = (byte)((width >> 24) & 0xFF);
        ihdr[1] = (byte)((width >> 16) & 0xFF);
        ihdr[2] = (byte)((width >> 8) & 0xFF);
        ihdr[3] = (byte)(width & 0xFF);
        ihdr[4] = (byte)((height >> 24) & 0xFF);
        ihdr[5] = (byte)((height >> 16) & 0xFF);
        ihdr[6] = (byte)((height >> 8) & 0xFF);
        ihdr[7] = (byte)(height & 0xFF);
        ihdr[8] = 8; // bit depth
        ihdr[9] = 6; // RGBA
        WriteChunk(ms, "IHDR", ihdr);
        WriteChunk(ms, "IEND", []);
        return ms.ToArray();
    }

    private static void WriteChunk(Stream s, string type, byte[] data)
    {
        int len = data.Length;
        s.Write([(byte)(len >> 24), (byte)(len >> 16), (byte)(len >> 8), (byte)len]);
        s.Write(Encoding.ASCII.GetBytes(type));
        s.Write(data);
        s.Write([0, 0, 0, 0]); // dummy CRC for header reader tests
    }

    [Fact]
    public void ScanMany_CombinesMultipleRoots_WithCollisionFreeIdsAndProjectKeys()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Multi_" + Guid.NewGuid().ToString("N"));
        string libA = Path.Combine(tempRoot, "lib-alpha");
        string libB = Path.Combine(tempRoot, "lib-beta");
        Directory.CreateDirectory(Path.Combine(libA, "hero", "sprites"));
        Directory.CreateDirectory(Path.Combine(libB, "hero", "sprites"));
        Directory.CreateDirectory(Path.Combine(libB, "boss"));

        try
        {
            File.WriteAllBytes(Path.Combine(libA, "hero", "sprites", "idle.png"), CreateMinimalPngBytes(32, 32));
            File.WriteAllBytes(Path.Combine(libB, "hero", "sprites", "idle.png"), CreateMinimalPngBytes(64, 64));
            File.WriteAllBytes(Path.Combine(libB, "boss", "icon.png"), CreateMinimalPngBytes(48, 48));

            var scanner = new AssetScanner();
            var snap = scanner.ScanMany([libA, libB], showHiddenDirectories: false, []);

            Assert.True(snap.Exists);
            Assert.Equal(2, snap.Libraries.Count);
            Assert.Equal(1, snap.Libraries[0].ImageCount);
            Assert.Equal(2, snap.Libraries[1].ImageCount);
            Assert.Equal(3, snap.TotalImages);
            Assert.Equal(3, snap.Assets.Count);
            Assert.Equal(3, snap.AssetsById.Count);
            Assert.Equal(3, snap.Projects.Count);

            var heroProjects = snap.Projects.Where(p => p.Name == "hero").ToList();
            Assert.Equal(2, heroProjects.Count);
            Assert.NotEqual(heroProjects[0].Key, heroProjects[1].Key);

            var idleAssets = snap.Assets.Where(a => a.FileName == "idle.png").ToList();
            Assert.Equal(2, idleAssets.Count);
            Assert.NotEqual(idleAssets[0].Id, idleAssets[1].Id);
            Assert.NotEqual(idleAssets[0].ProjectKey, idleAssets[1].ProjectKey);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task Controller_MultiLibraryRpcs_AddSetActiveSwitchRemoveAndRenderDocs()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "MeishuGuanli_Ctrl_" + Guid.NewGuid().ToString("N"));
        string dataDir = Path.Combine(tempRoot, "data");
        string libA = Path.Combine(tempRoot, "libA");
        string libB = Path.Combine(tempRoot, "libB");
        Directory.CreateDirectory(Path.Combine(libA, "projA"));
        Directory.CreateDirectory(Path.Combine(libB, "projB"));

        try
        {
            File.WriteAllText(Path.Combine(libA, "图片说明.md"), "# Root A\n`projA/` 说明A");
            File.WriteAllText(Path.Combine(libB, "图片说明.md"), "# Root B\n`projB/` 说明B");
            File.WriteAllBytes(Path.Combine(libA, "projA", "a.png"), CreateMinimalPngBytes(16, 16));
            File.WriteAllBytes(Path.Combine(libB, "projB", "b.png"), CreateMinimalPngBytes(24, 24));

            using var controller = new AssetAppController(dataDir);

            // Switch to libA first
            var r1 = JsonDocument.Parse(await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "1",
                method = "switchLibrary",
                @params = new { path = libA }
            }))).RootElement;
            Assert.True(r1.GetProperty("ok").GetBoolean());
            Assert.Equal(1, r1.GetProperty("result").GetProperty("snapshot").GetProperty("totalImages").GetInt32());

            // Add libB -> automatically displays BOTH libA and libB
            var r2 = JsonDocument.Parse(await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "2",
                method = "addLibrary",
                @params = new { path = libB }
            }))).RootElement;
            Assert.True(r2.GetProperty("ok").GetBoolean());
            var snap2 = r2.GetProperty("result").GetProperty("snapshot");
            Assert.Equal(2, snap2.GetProperty("libraries").GetArrayLength());
            Assert.Equal(2, snap2.GetProperty("totalImages").GetInt32());

            // Combined __root__ doc renders both sections
            var docCombined = JsonDocument.Parse(await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "3",
                method = "getDocument",
                @params = new { targetKey = "__root__" }
            }))).RootElement;
            string htmlCombined = docCombined.GetProperty("result").GetProperty("html").GetString()!;
            Assert.Contains("multi-root-doc-section", htmlCombined);
            Assert.Contains("Root A", htmlCombined);
            Assert.Contains("Root B", htmlCombined);

            // Specific root doc via __root__|<rootPath>
            var docB = JsonDocument.Parse(await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "4",
                method = "getDocument",
                @params = new { targetKey = $"__root__|{libB}" }
            }))).RootElement;
            string htmlB = docB.GetProperty("result").GetProperty("html").GetString()!;
            Assert.Contains("Root B", htmlB);
            Assert.DoesNotContain("Root A", htmlB);

            // setActiveLibraries back to [libB]
            var r5 = JsonDocument.Parse(await controller.HandleRpcJsonAsync(JsonSerializer.Serialize(new
            {
                id = "5",
                method = "setActiveLibraries",
                @params = new { paths = new[] { libB } }
            }))).RootElement;
            Assert.Equal(1, r5.GetProperty("result").GetProperty("snapshot").GetProperty("libraries").GetArrayLength());
            Assert.Equal(1, r5.GetProperty("result").GetProperty("snapshot").GetProperty("totalImages").GetInt32());
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task FileWatcherService_WatchMany_DetectsChangesInSecondRoot()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "MeishuGuanli_WatchMany_" + Guid.NewGuid().ToString("N"));
        string dir1 = Path.Combine(tempRoot, "dir1");
        string dir2 = Path.Combine(tempRoot, "dir2");
        Directory.CreateDirectory(dir1);
        Directory.CreateDirectory(dir2);

        try
        {
            using var watcher = new FileWatcherService(debounceMs: 120);
            var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            watcher.LibraryChanged += root => tcs.TrySetResult(root);
            watcher.WatchMany([dir1, dir2], showHiddenDirectories: false, []);

            await File.WriteAllTextAsync(Path.Combine(dir2, "new.txt"), "hi", Encoding.UTF8);
            var completed = await Task.WhenAny(tcs.Task, Task.Delay(3000));
            Assert.Same(tcs.Task, completed);
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }
    }
}
