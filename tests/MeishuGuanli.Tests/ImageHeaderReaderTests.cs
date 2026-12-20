using System.Buffers.Binary;
using System.IO;
using MeishuGuanli.Core;
using Xunit;

namespace MeishuGuanli.Tests;

public class ImageHeaderReaderTests
{
    [Fact]
    public void ReadFromBytes_ParsesPngIhdrDimensionsAndColorType()
    {
        byte[] png = new byte[33];
        // PNG signature
        byte[] sig = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        sig.CopyTo(png, 0);
        // IHDR length = 13
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(8, 4), 13);
        png[12] = (byte)'I'; png[13] = (byte)'H'; png[14] = (byte)'D'; png[15] = (byte)'R';
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(16, 4), 76);
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(20, 4), 56);
        png[24] = 8; // bit depth
        png[25] = 6; // RGBA

        var info = ImageHeaderReader.ReadFromBytes(png, ".png");
        Assert.Null(info.DecodeError);
        Assert.Equal("PNG", info.Format);
        Assert.Equal(76, info.Width);
        Assert.Equal(56, info.Height);
        Assert.Equal("RGBA", info.ColorType);
        Assert.False(info.IsAnimated);
    }

    [Fact]
    public void ReadFromBytes_ParsesAnimatedGifWithNonUniformDelays()
    {
        using var ms = new MemoryStream();
        // GIF89a header + Logical Screen Descriptor (368x256, no GCT)
        ms.Write("GIF89a"u8);
        WriteLe16(ms, 368);
        WriteLe16(ms, 256);
        ms.WriteByte(0x00); // packed
        ms.WriteByte(0x00); // bg
        ms.WriteByte(0x00); // aspect

        int[] expectedDelays = [150, 200, 95, 130, 145, 160];
        // Note: GIF delay is in centiseconds (1/100s), so 95ms -> 9 cs = 90ms in GIF spec; test exact centisecond multiples
        expectedDelays = [150, 200, 100, 130, 140, 160];

        foreach (int delayMs in expectedDelays)
        {
            // Graphic Control Extension
            ms.Write([0x21, 0xF9, 0x04, 0x00]);
            WriteLe16(ms, (ushort)(delayMs / 10));
            ms.Write([0x00, 0x00]); // transparent idx + terminator

            // Image Descriptor (1x1, no LCT)
            ms.WriteByte(0x2C);
            WriteLe16(ms, 0); WriteLe16(ms, 0); WriteLe16(ms, 1); WriteLe16(ms, 1);
            ms.WriteByte(0x00);
            // LZW min code size + empty sub-block terminator
            ms.Write([0x02, 0x00]);
        }

        ms.WriteByte(0x3B); // Trailer

        var info = ImageHeaderReader.ReadFromBytes(ms.ToArray(), ".gif");
        Assert.Null(info.DecodeError);
        Assert.Equal("GIF", info.Format);
        Assert.Equal(368, info.Width);
        Assert.Equal(256, info.Height);
        Assert.True(info.IsAnimated);
        Assert.Equal(6, info.FrameCount);
        Assert.Equal(expectedDelays, info.FrameDelaysMs);
        Assert.Equal(expectedDelays.Sum(), info.TotalDurationMs);
    }

    [Fact]
    public void ReadFromBytes_ParsesJpegSof0Dimensions()
    {
        using var ms = new MemoryStream();
        ms.Write([0xFF, 0xD8]); // SOI
        ms.Write([0xFF, 0xE0, 0x00, 0x04, 0x00, 0x00]); // dummy APP0
        // SOF0: length=11, precision=8, height=756, width=1344, components=3
        ms.Write([0xFF, 0xC0, 0x00, 0x0B, 0x08]);
        WriteBe16(ms, 756);
        WriteBe16(ms, 1344);
        ms.Write([0x03, 0x01, 0x11, 0x00, 0xFF, 0xD9]);

        var info = ImageHeaderReader.ReadFromBytes(ms.ToArray(), ".jpg");
        Assert.Null(info.DecodeError);
        Assert.Equal("JPG", info.Format);
        Assert.Equal(1344, info.Width);
        Assert.Equal(756, info.Height);
        Assert.Equal("RGB", info.ColorType);
    }

    [Fact]
    public void ReadFromBytes_ParsesAnimatedWebP_Vp8xAndAnmfChunks()
    {
        using var ms = new MemoryStream();
        ms.Write("RIFF"u8);
        WriteLe32(ms, 0); // placeholder
        ms.Write("WEBP"u8);

        // VP8X chunk (size 10): flags = 0x12 (Alpha + Anim), canvas 400x400 (encoded as w-1, h-1)
        ms.Write("VP8X"u8);
        WriteLe32(ms, 10);
        ms.Write([0x12, 0x00, 0x00, 0x00]);
        WriteLe24(ms, 399); // width - 1
        WriteLe24(ms, 399); // height - 1

        // 5 ANMF frames with 120ms each
        for (int i = 0; i < 5; i++)
        {
            ms.Write("ANMF"u8);
            WriteLe32(ms, 16);
            byte[] payload = new byte[16];
            payload[12] = 120; // duration = 120ms
            ms.Write(payload);
        }

        byte[] data = ms.ToArray();
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(4, 4), (uint)(data.Length - 8));

        var info = ImageHeaderReader.ReadFromBytes(data, ".webp");
        Assert.Null(info.DecodeError);
        Assert.Equal("WEBP", info.Format);
        Assert.Equal(400, info.Width);
        Assert.Equal(400, info.Height);
        Assert.Equal("RGBA", info.ColorType);
        Assert.True(info.IsAnimated);
        Assert.Equal(5, info.FrameCount);
        Assert.Equal(600, info.TotalDurationMs);
    }

    [Fact]
    public void ReadFromBytes_HandlesTruncatedOrCorruptDataSafely()
    {
        var info = ImageHeaderReader.ReadFromBytes([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00], ".png");
        Assert.NotNull(info.DecodeError);
        Assert.Equal("PNG", info.Format);
    }

    private static void WriteLe16(Stream s, ushort v)
    {
        Span<byte> b = stackalloc byte[2];
        BinaryPrimitives.WriteUInt16LittleEndian(b, v);
        s.Write(b);
    }

    private static void WriteBe16(Stream s, ushort v)
    {
        Span<byte> b = stackalloc byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(b, v);
        s.Write(b);
    }

    private static void WriteLe32(Stream s, uint v)
    {
        Span<byte> b = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(b, v);
        s.Write(b);
    }

    private static void WriteLe24(Stream s, int v)
    {
        s.WriteByte((byte)(v & 0xFF));
        s.WriteByte((byte)((v >> 8) & 0xFF));
        s.WriteByte((byte)((v >> 16) & 0xFF));
    }
}
