using System.Buffers.Binary;
using System.IO;

namespace MeishuGuanli.Core;

public static class ImageHeaderReader
{
    public static ImageHeaderInfo ReadFromFile(string path)
    {
        try
        {
            using var fs = TextEncodingHelper.OpenReadSharedWithRetry(path);
            return ReadFromStream(fs, Path.GetExtension(path));
        }
        catch (Exception ex)
        {
            return new ImageHeaderInfo
            {
                Format = NormalizeFormatFromExtension(Path.GetExtension(path)),
                DecodeError = ex.Message
            };
        }
    }

    public static ImageHeaderInfo ReadFromBytes(byte[] data, string? extensionHint = null)
    {
        using var ms = new MemoryStream(data, writable: false);
        return ReadFromStream(ms, extensionHint);
    }

    public static ImageHeaderInfo ReadFromStream(Stream stream, string? extensionHint = null)
    {
        try
        {
            Span<byte> sig = stackalloc byte[16];
            int read = ReadExactOrLess(stream, sig);
            if (read < 4)
            {
                return new ImageHeaderInfo
                {
                    Format = NormalizeFormatFromExtension(extensionHint),
                    DecodeError = "File too small"
                };
            }

            stream.Position = 0;

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (read >= 8 &&
                sig[0] == 0x89 && sig[1] == 0x50 && sig[2] == 0x4E && sig[3] == 0x47 &&
                sig[4] == 0x0D && sig[5] == 0x0A && sig[6] == 0x1A && sig[7] == 0x0A)
            {
                return ParsePng(stream);
            }

            // GIF: GIF87a or GIF89a
            if (read >= 6 &&
                sig[0] == (byte)'G' && sig[1] == (byte)'I' && sig[2] == (byte)'F' &&
                sig[3] == (byte)'8' && (sig[4] == (byte)'7' || sig[4] == (byte)'9') && sig[5] == (byte)'a')
            {
                return ParseGif(stream);
            }

            // JPEG: FF D8
            if (sig[0] == 0xFF && sig[1] == 0xD8)
            {
                return ParseJpeg(stream);
            }

            // WebP: RIFF .... WEBP
            if (read >= 12 &&
                sig[0] == (byte)'R' && sig[1] == (byte)'I' && sig[2] == (byte)'F' && sig[3] == (byte)'F' &&
                sig[8] == (byte)'W' && sig[9] == (byte)'E' && sig[10] == (byte)'B' && sig[11] == (byte)'P')
            {
                return ParseWebP(stream);
            }

            // BMP: BM
            if (sig[0] == (byte)'B' && sig[1] == (byte)'M')
            {
                return ParseBmp(stream);
            }

            return new ImageHeaderInfo
            {
                Format = NormalizeFormatFromExtension(extensionHint),
                DecodeError = "Unrecognized image header"
            };
        }
        catch (Exception ex)
        {
            return new ImageHeaderInfo
            {
                Format = NormalizeFormatFromExtension(extensionHint),
                DecodeError = ex.Message
            };
        }
    }

    private static ImageHeaderInfo ParsePng(Stream stream)
    {
        var info = new ImageHeaderInfo { Format = "PNG", FrameCount = 1 };
        Span<byte> header = stackalloc byte[33];
        int read = ReadExactOrLess(stream, header);
        if (read < 29)
        {
            info.DecodeError = "Truncated PNG header";
            return info;
        }

        // Chunk 1 should be IHDR at offset 8: [len:4][IHDR:4][w:4][h:4][bitDepth:1][colorType:1]...
        if (header[12] == (byte)'I' && header[13] == (byte)'H' && header[14] == (byte)'D' && header[15] == (byte)'R')
        {
            info.Width = (int)BinaryPrimitives.ReadUInt32BigEndian(header.Slice(16, 4));
            info.Height = (int)BinaryPrimitives.ReadUInt32BigEndian(header.Slice(20, 4));
            byte colorType = header[25];
            info.ColorType = colorType switch
            {
                0 => "Grayscale",
                2 => "RGB",
                3 => "Indexed",
                4 => "GrayscaleA",
                6 => "RGBA",
                _ => $"Type{colorType}"
            };
        }
        else
        {
            info.DecodeError = "Missing IHDR chunk";
            return info;
        }

        // Quick scan up to first IDAT for APNG acTL chunk (fast, only inspects small leading chunks)
        stream.Position = 8;
        Span<byte> chunkHdr = stackalloc byte[8];
        int inspectedChunks = 0;
        while (inspectedChunks < 16 && ReadExactOrLess(stream, chunkHdr) == 8)
        {
            inspectedChunks++;
            uint len = BinaryPrimitives.ReadUInt32BigEndian(chunkHdr.Slice(0, 4));
            if (chunkHdr[4] == (byte)'I' && chunkHdr[5] == (byte)'D' && chunkHdr[6] == (byte)'A' && chunkHdr[7] == (byte)'T')
                break;

            if (chunkHdr[4] == (byte)'a' && chunkHdr[5] == (byte)'c' && chunkHdr[6] == (byte)'T' && chunkHdr[7] == (byte)'L' && len >= 4)
            {
                Span<byte> actl = stackalloc byte[4];
                if (ReadExactOrLess(stream, actl) == 4)
                {
                    int frames = (int)BinaryPrimitives.ReadUInt32BigEndian(actl);
                    if (frames > 1)
                    {
                        info.FrameCount = frames;
                        info.IsAnimated = true;
                    }
                }
                break;
            }

            long nextPos = stream.Position + len + 4; // payload + CRC
            if (nextPos > stream.Length || nextPos < stream.Position)
                break;
            stream.Position = nextPos;
        }

        return info;
    }

    private static ImageHeaderInfo ParseGif(Stream stream)
    {
        var info = new ImageHeaderInfo { Format = "GIF", ColorType = "Indexed" };
        // Read entire GIF into memory if reasonable (<= 32 MB) for fast frame delay scanning
        byte[] data;
        using (var ms = new MemoryStream())
        {
            stream.CopyTo(ms);
            data = ms.ToArray();
        }

        if (data.Length < 13)
        {
            info.DecodeError = "Truncated GIF header";
            return info;
        }

        info.Width = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(6, 2));
        info.Height = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(8, 2));
        byte packed = data[10];
        bool hasGct = (packed & 0x80) != 0;
        int gctSize = hasGct ? 3 * (1 << ((packed & 0x07) + 1)) : 0;

        int pos = 13 + gctSize;
        var delays = new List<int>();
        int pendingDelayMs = 0;
        bool hasPendingDelay = false;

        while (pos < data.Length)
        {
            byte blockId = data[pos++];
            if (blockId == 0x3B) // Trailer
                break;

            if (blockId == 0x21) // Extension
            {
                if (pos >= data.Length) break;
                byte label = data[pos++];
                if (label == 0xF9) // Graphic Control Extension
                {
                    if (pos < data.Length)
                    {
                        int blockSize = data[pos++];
                        if (blockSize >= 4 && pos + blockSize <= data.Length)
                        {
                            ushort delayCs = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(pos + 1, 2));
                            pendingDelayMs = delayCs * 10;
                            hasPendingDelay = true;
                        }
                        pos += blockSize;
                        // Skip terminator 0x00
                        if (pos < data.Length && data[pos] == 0) pos++;
                    }
                }
                else
                {
                    // Skip extension sub-blocks
                    pos = SkipGifSubBlocks(data, pos);
                }
            }
            else if (blockId == 0x2C) // Image Descriptor
            {
                if (pos + 9 > data.Length) break;
                byte imgPacked = data[pos + 8];
                pos += 9;
                if ((imgPacked & 0x80) != 0)
                {
                    int lctSize = 3 * (1 << ((imgPacked & 0x07) + 1));
                    pos += lctSize;
                }
                if (pos >= data.Length) break;
                pos++; // LZW minimum code size
                pos = SkipGifSubBlocks(data, pos);

                delays.Add(hasPendingDelay ? pendingDelayMs : 0);
                hasPendingDelay = false;
                pendingDelayMs = 0;
            }
            else
            {
                // Unknown byte, stop scanning safely
                break;
            }
        }

        info.FrameCount = Math.Max(1, delays.Count);
        info.IsAnimated = info.FrameCount > 1;
        info.FrameDelaysMs = delays.ToArray();
        info.TotalDurationMs = delays.Sum(d => d <= 0 ? 100 : d);
        return info;
    }

    private static int SkipGifSubBlocks(byte[] data, int pos)
    {
        while (pos < data.Length)
        {
            int size = data[pos++];
            if (size == 0) break;
            pos += size;
        }
        return pos;
    }

    private static ImageHeaderInfo ParseJpeg(Stream stream)
    {
        var info = new ImageHeaderInfo { Format = "JPG", FrameCount = 1, ColorType = "RGB" };
        stream.Position = 2; // Skip FF D8

        Span<byte> lenBuf = stackalloc byte[2];
        Span<byte> sofBuf = stackalloc byte[6];

        while (stream.Position < stream.Length)
        {
            int b = stream.ReadByte();
            if (b < 0) break;
            if (b != 0xFF) continue;

            int marker;
            do
            {
                marker = stream.ReadByte();
            } while (marker == 0xFF);

            if (marker < 0) break;
            if (marker == 0xD9 || marker == 0xDA) // EOI or SOS
                break;

            // Standalone markers without length
            if (marker == 0x01 || (marker >= 0xD0 && marker <= 0xD8))
                continue;

            if (ReadExactOrLess(stream, lenBuf) < 2)
                break;
            int segLen = BinaryPrimitives.ReadUInt16BigEndian(lenBuf);
            if (segLen < 2) break;

            bool isSof = marker >= 0xC0 && marker <= 0xCF &&
                         marker != 0xC4 && marker != 0xC8 && marker != 0xCC;
            if (isSof)
            {
                if (ReadExactOrLess(stream, sofBuf) == 6)
                {
                    info.Height = BinaryPrimitives.ReadUInt16BigEndian(sofBuf.Slice(1, 2));
                    info.Width = BinaryPrimitives.ReadUInt16BigEndian(sofBuf.Slice(3, 2));
                    byte components = sofBuf[5];
                    info.ColorType = components switch
                    {
                        1 => "Grayscale",
                        3 => "RGB",
                        4 => "CMYK",
                        _ => $"Ch{components}"
                    };
                }
                return info;
            }

            long nextPos = stream.Position + segLen - 2;
            if (nextPos > stream.Length || nextPos < stream.Position)
                break;
            stream.Position = nextPos;
        }

        if (info.Width == 0 || info.Height == 0)
            info.DecodeError = "JPEG SOF marker not found";
        return info;
    }

    private static ImageHeaderInfo ParseWebP(Stream stream)
    {
        var info = new ImageHeaderInfo { Format = "WEBP", FrameCount = 1, ColorType = "RGB" };
        Span<byte> riffHeader = stackalloc byte[12];
        if (ReadExactOrLess(stream, riffHeader) < 12)
        {
            info.DecodeError = "Truncated WebP header";
            return info;
        }

        Span<byte> chunkHeader = stackalloc byte[8];
        Span<byte> payloadBuf = stackalloc byte[16];
        var delays = new List<int>();
        bool hasAnimFlag = false;

        static bool IsFourCC(ReadOnlySpan<byte> h, char a, char b, char c, char d) =>
            h[0] == (byte)a && h[1] == (byte)b && h[2] == (byte)c && h[3] == (byte)d;

        while (stream.Position + 8 <= stream.Length)
        {
            if (ReadExactOrLess(stream, chunkHeader) < 8)
                break;

            uint chunkSize = BinaryPrimitives.ReadUInt32LittleEndian(chunkHeader.Slice(4, 4));
            long payloadStart = stream.Position;
            long paddedNext = payloadStart + chunkSize + (chunkSize & 1);

            if (IsFourCC(chunkHeader, 'V', 'P', '8', ' ') && chunkSize >= 10)
            {
                var vp8 = payloadBuf.Slice(0, 10);
                if (ReadExactOrLess(stream, vp8) == 10 &&
                    vp8[3] == 0x9D && vp8[4] == 0x01 && vp8[5] == 0x2A)
                {
                    info.Width = BinaryPrimitives.ReadUInt16LittleEndian(vp8.Slice(6, 2)) & 0x3FFF;
                    info.Height = BinaryPrimitives.ReadUInt16LittleEndian(vp8.Slice(8, 2)) & 0x3FFF;
                    info.ColorType = "RGB";
                }
                break;
            }
            else if (IsFourCC(chunkHeader, 'V', 'P', '8', 'L') && chunkSize >= 5)
            {
                var vp8l = payloadBuf.Slice(0, 5);
                if (ReadExactOrLess(stream, vp8l) == 5 && vp8l[0] == 0x2F)
                {
                    uint bits = BinaryPrimitives.ReadUInt32LittleEndian(vp8l.Slice(1, 4));
                    info.Width = (int)(bits & 0x3FFF) + 1;
                    info.Height = (int)((bits >> 14) & 0x3FFF) + 1;
                    bool hasAlpha = ((bits >> 28) & 1) != 0;
                    info.ColorType = hasAlpha ? "RGBA" : "RGB";
                }
                break;
            }
            else if (IsFourCC(chunkHeader, 'V', 'P', '8', 'X') && chunkSize >= 10)
            {
                var vp8x = payloadBuf.Slice(0, 10);
                if (ReadExactOrLess(stream, vp8x) == 10)
                {
                    byte flags = vp8x[0];
                    hasAnimFlag = (flags & 0x02) != 0;
                    bool hasAlpha = (flags & 0x10) != 0;
                    info.ColorType = hasAlpha ? "RGBA" : "RGB";
                    info.Width = (vp8x[4] | (vp8x[5] << 8) | (vp8x[6] << 16)) + 1;
                    info.Height = (vp8x[7] | (vp8x[8] << 8) | (vp8x[9] << 16)) + 1;
                    if (!hasAnimFlag)
                        break;
                }
            }
            else if (IsFourCC(chunkHeader, 'A', 'N', 'M', 'F') && chunkSize >= 16)
            {
                if (ReadExactOrLess(stream, payloadBuf) == 16)
                {
                    // Frame duration is 24-bit unsigned little endian at bytes 12..14 (ms)
                    int durMs = payloadBuf[12] | (payloadBuf[13] << 8) | (payloadBuf[14] << 16);
                    delays.Add(durMs);
                }
            }

            if (paddedNext <= payloadStart || paddedNext > stream.Length)
                break;
            stream.Position = paddedNext;
        }

        if (delays.Count > 0)
        {
            info.FrameCount = delays.Count;
            info.IsAnimated = hasAnimFlag || delays.Count > 1;
            info.FrameDelaysMs = delays.ToArray();
            info.TotalDurationMs = delays.Sum(d => d <= 0 ? 100 : d);
        }
        else if (hasAnimFlag)
        {
            info.IsAnimated = true;
        }

        return info;
    }

    private static ImageHeaderInfo ParseBmp(Stream stream)
    {
        var info = new ImageHeaderInfo { Format = "BMP", FrameCount = 1, ColorType = "RGB" };
        Span<byte> buf = stackalloc byte[26];
        if (ReadExactOrLess(stream, buf) < 26)
        {
            info.DecodeError = "Truncated BMP header";
            return info;
        }

        int dibSize = BinaryPrimitives.ReadInt32LittleEndian(buf.Slice(14, 4));
        if (dibSize >= 40)
        {
            info.Width = Math.Abs(BinaryPrimitives.ReadInt32LittleEndian(buf.Slice(18, 4)));
            info.Height = Math.Abs(BinaryPrimitives.ReadInt32LittleEndian(buf.Slice(22, 4)));
        }
        else if (dibSize == 12)
        {
            info.Width = BinaryPrimitives.ReadUInt16LittleEndian(buf.Slice(18, 2));
            info.Height = BinaryPrimitives.ReadUInt16LittleEndian(buf.Slice(20, 2));
        }

        return info;
    }

    private static int ReadExactOrLess(Stream stream, Span<byte> buffer)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int n = stream.Read(buffer.Slice(total));
            if (n <= 0) break;
            total += n;
        }
        return total;
    }

    private static string NormalizeFormatFromExtension(string? ext)
    {
        return (ext ?? string.Empty).TrimStart('.').ToUpperInvariant() switch
        {
            "PNG" => "PNG",
            "GIF" => "GIF",
            "JPG" or "JPEG" => "JPG",
            "WEBP" => "WEBP",
            "BMP" => "BMP",
            var other when !string.IsNullOrEmpty(other) => other,
            _ => "UNKNOWN"
        };
    }
}
