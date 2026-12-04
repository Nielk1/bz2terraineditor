using System.IO.Compression;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.IO;

/// <summary>Raster image formats the engine can encode (pure managed writers — no UI or platform dependencies).</summary>
public enum ImageFormat
{
    /// <summary>PNG: 8-bit, color type 0 (gray) or 2 (RGB), zlib-compressed.</summary>
    Png,

    /// <summary>BMP: 24-bit RGB, or 8-bit with a grayscale palette. Uncompressed.</summary>
    Bmp,

    /// <summary>PNM: P5 (gray) / P6 (RGB). Uncompressed, trivial to parse.</summary>
    Pnm,
}

/// <summary>
/// Encodes an <see cref="ImageMap8"/> into a raster image file format. The writers are small,
/// dependency-free and written to the letter of each format's spec so the output can be verified
/// byte-for-byte (and opens in any image tool).
/// </summary>
public static class ImageEncoders
{
    /// <summary>Encodes the image into the requested format.</summary>
    public static byte[] Encode(ImageMap8 map, ImageFormat format)
    {
        if (map is null) throw new ArgumentNullException(nameof(map));
        if (map.W < 1 || map.H < 1)
            throw new ArgumentException($"Image is {map.W}x{map.H}; it must be at least 1x1.", nameof(map));
        return format switch
        {
            ImageFormat.Png => EncodePng(map),
            ImageFormat.Bmp => EncodeBmp(map),
            ImageFormat.Pnm => EncodePnm(map),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format."),
        };
    }

    private static bool IsGray(ImageMap8 map) => map.Format == "gray8";
    private static int Bpp(ImageMap8 map) => IsGray(map) ? 1 : 3;

    // ── PNG ────────────────────────────────────────────────────────────────

    private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    private static byte[] EncodePng(ImageMap8 map)
    {
        using var ms = new MemoryStream();
        ms.Write(PngSignature, 0, PngSignature.Length);
        WriteChunk(ms, "IHDR", IhdrData(map));
        WriteChunk(ms, "IDAT", Zlib(Scanlines(map)));
        WriteChunk(ms, "IEND", Array.Empty<byte>());
        return ms.ToArray();
    }

    private static byte[] IhdrData(ImageMap8 map)
    {
        var data = new byte[13];
        WriteBE32(data, 0, (uint)map.W);
        WriteBE32(data, 4, (uint)map.H);
        data[8] = 8;                          // bit depth
        data[9] = IsGray(map) ? (byte)0 : (byte)2; // color type: 0 = grayscale, 2 = truecolor
        data[10] = 0;                         // compression method
        data[11] = 0;                         // filter method
        data[12] = 0;                         // interlace method
        return data;
    }

    /// <summary>The raw scanlines: each row prefixed with its filter byte (0 = none).</summary>
    private static byte[] Scanlines(ImageMap8 map)
    {
        int bytesPerRow = map.W * Bpp(map);
        var rows = new byte[map.H * (bytesPerRow + 1)];
        for (int y = 0; y < map.H; y++)
        {
            int dst = y * (bytesPerRow + 1);
            rows[dst] = 0; // filter: none
            Array.Copy(map.Pixels, y * bytesPerRow, rows, dst + 1, bytesPerRow);
        }
        return rows;
    }

    /// <summary>A zlib stream: 0x78 0x00 header, raw deflate of <paramref name="data"/>, then its Adler-32.</summary>
    private static byte[] Zlib(byte[] data)
    {
        var ms = new MemoryStream();
        ms.WriteByte(0x78);
        ms.WriteByte(0x00);
        // Disposing the DeflateStream (even with leaveOpen) flushes the compressor's final block.
        using (var deflate = new DeflateStream(ms, CompressionLevel.Optimal, leaveOpen: true))
            deflate.Write(data, 0, data.Length);
        ms.Write(Adler32(data), 0, 4);
        return ms.ToArray();
    }

    private static byte[] Adler32(byte[] data)
    {
        const int mod = 65521;
        int a = 1, b = 0;
        foreach (var d in data)
        {
            a = (a + d) % mod;
            b = (b + a) % mod;
        }
        return new[] { (byte)(b >> 24), (byte)(b >> 16), (byte)(b >> 8), (byte)b };
    }

    private static void WriteChunk(Stream ms, string type, byte[] data)
    {
        var header = new byte[8];
        WriteBE32(header, 0, (uint)data.Length);
        header[4] = (byte)type[0];
        header[5] = (byte)type[1];
        header[6] = (byte)type[2];
        header[7] = (byte)type[3];
        ms.Write(header, 0, header.Length);
        ms.Write(data, 0, data.Length);
        var crc = new byte[4];
        WriteBE32(crc, 0, Crc32(type, data));
        ms.Write(crc, 0, crc.Length);
    }

    // ── BMP ────────────────────────────────────────────────────────────────

    private static byte[] EncodeBmp(ImageMap8 map)
    {
        bool isGray = IsGray(map);
        int bpp = isGray ? 8 : 24;
        int paletteSize = isGray ? 256 * 4 : 0;
        int rowBytes = isGray ? map.W : (map.W * 3 + 3) & ~3; // rows are padded to 4 bytes
        int pixelData = rowBytes * map.H;
        int offset = 14 + 40 + paletteSize;

        using var ms = new MemoryStream(offset + pixelData);
        var bw = new BinaryWriter(ms);
        // File header
        bw.Write((byte)'B');
        bw.Write((byte)'M');
        WriteLE32(bw, offset + pixelData);
        WriteLE16(bw, 0);
        WriteLE16(bw, 0);
        WriteLE32(bw, offset);
        // DIB header
        WriteLE32(bw, 40);
        WriteLE32(bw, map.W);
        WriteLE32(bw, map.H);
        WriteLE16(bw, 1);         // planes
        WriteLE16(bw, bpp);
        WriteLE32(bw, 0);         // BI_RGB
        WriteLE32(bw, pixelData); // image size (uncompressed)
        WriteLE32(bw, 2835);      // ~72 dpi
        WriteLE32(bw, 2835);
        WriteLE32(bw, isGray ? 256 : 0);
        WriteLE32(bw, 0);
        // Grayscale palette (identity ramp)
        if (isGray)
            for (int i = 0; i < 256; i++)
            {
                bw.Write((byte)i);
                bw.Write((byte)i);
                bw.Write((byte)i);
                bw.Write((byte)0);
            }
        // Pixels, bottom-up
        for (int y = map.H - 1; y >= 0; y--)
        {
            if (isGray)
            {
                bw.Write(map.Pixels, y * map.W, map.W);
            }
            else
            {
                int rowStart = y * map.W * 3;
                for (int x = 0; x < map.W; x++)
                {
                    int p = rowStart + x * 3;
                    bw.Write(map.Pixels[p + 2]); // B
                    bw.Write(map.Pixels[p + 1]); // G
                    bw.Write(map.Pixels[p]);     // R
                }
                for (int i = 0; i < rowBytes - map.W * 3; i++)
                    bw.Write((byte)0);
            }
        }
        bw.Flush();
        return ms.ToArray();
    }

    // ── PNM ────────────────────────────────────────────────────────────────

    private static byte[] EncodePnm(ImageMap8 map)
    {
        string header = $"{(IsGray(map) ? "P5" : "P6")}\n{map.W} {map.H}\n255\n";
        var headerBytes = System.Text.Encoding.ASCII.GetBytes(header);
        var result = new byte[headerBytes.Length + map.Pixels.Length];
        headerBytes.CopyTo(result, 0);
        map.Pixels.CopyTo(result, headerBytes.Length);
        return result;
    }

    // ── byte-order / CRC helpers ───────────────────────────────────────────

    private static readonly uint[] CrcTable = BuildCrcTable();

    private static uint[] BuildCrcTable()
    {
        var table = new uint[256];
        for (uint i = 0; i < 256; i++)
        {
            uint c = i;
            for (int k = 0; k < 8; k++)
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            table[i] = c;
        }
        return table;
    }

    /// <summary>CRC-32 (polynomial 0xEDB88320) over the chunk type + data.</summary>
    private static uint Crc32(string type, byte[] data)
    {
        uint crc = 0xFFFFFFFFu;
        foreach (var c in type)
            crc = CrcTable[(crc ^ c) & 0xFFu] ^ (crc >> 8);
        foreach (var d in data)
            crc = CrcTable[(crc ^ d) & 0xFFu] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }

    private static void WriteBE32(byte[] buffer, int offset, uint value)
    {
        buffer[offset] = (byte)(value >> 24);
        buffer[offset + 1] = (byte)(value >> 16);
        buffer[offset + 2] = (byte)(value >> 8);
        buffer[offset + 3] = (byte)value;
    }

    private static void WriteLE32(BinaryWriter bw, int value)
    {
        bw.Write((byte)value);
        bw.Write((byte)(value >> 8));
        bw.Write((byte)(value >> 16));
        bw.Write((byte)(value >> 24));
    }

    private static void WriteLE16(BinaryWriter bw, int value)
    {
        bw.Write((byte)value);
        bw.Write((byte)(value >> 8));
    }
}