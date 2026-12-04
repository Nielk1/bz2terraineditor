using System.IO.Compression;
using System.Text;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.IO;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class ImageEncodingTests
{
    // gray8: 2x2 = [[10, 20], [30, 40]]
    private static ImageMap8 Gray2x2() => new(2, 2, new byte[] { 10, 20, 30, 40 }, "gray8");

    // rgb24: 2x2 = [[(1,2,3),(4,5,6)], [(7,8,9),(10,11,12)]]
    private static ImageMap8 Rgb2x2() => new(2, 2, new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 }, "rgb24");

    private static int ReadBE32(byte[] buffer, int offset)
        => (buffer[offset] << 24) | (buffer[offset + 1] << 16) | (buffer[offset + 2] << 8) | buffer[offset + 3];

    private static int ReadLE32(byte[] buffer, int offset)
        => buffer[offset] | (buffer[offset + 1] << 8) | (buffer[offset + 2] << 16) | (buffer[offset + 3] << 24);

    private static int ReadLE16(byte[] buffer, int offset)
        => buffer[offset] | (buffer[offset + 1] << 8);

    [Fact]
    public void Png_Gray_VerifiableStructureAndExactPixels()
    {
        var png = ImageEncoders.Encode(Gray2x2(), ImageFormat.Png);

        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, png[..8]);

        // Walk the chunks: IHDR -> IDAT -> IEND, IHDR says 2x2, 8-bit grayscale.
        var types = new List<string>();
        byte[]? idat = null;
        int pos = 8;
        while (pos < png.Length)
        {
            int length = ReadBE32(png, pos);
            var type = Encoding.ASCII.GetString(png, pos + 4, 4);
            types.Add(type);
            if (type == "IHDR")
            {
                Assert.Equal(2, ReadBE32(png, pos + 8));
                Assert.Equal(2, ReadBE32(png, pos + 12));
                Assert.Equal(8, png[pos + 16]);  // bit depth
                Assert.Equal(0, png[pos + 17]);  // color type: grayscale
            }
            if (type == "IDAT")
                idat = png.Skip(pos + 8).Take(length).ToArray();
            pos += 12 + length;
        }
        Assert.Equal(new[] { "IHDR", "IDAT", "IEND" }, types);
        Assert.NotNull(idat);

        // zlib: 0x78 0x00, raw deflate in the middle, Adler-32 trailer.
        Assert.Equal(0x78, idat![0]);
        Assert.Equal(0x00, idat[1]);
        var raw = new MemoryStream(idat.Skip(2).Take(idat.Length - 6).ToArray());
        using var inflate = new DeflateStream(raw, CompressionMode.Decompress);
        using var outStream = new MemoryStream();
        inflate.CopyTo(outStream);
        var scanlines = outStream.ToArray();

        // Each row: one filter byte (0) + 2 gray pixels.
        Assert.Equal(6, scanlines.Length);
        Assert.Equal(0, scanlines[0]);
        Assert.Equal(10, scanlines[1]);
        Assert.Equal(20, scanlines[2]);
        Assert.Equal(0, scanlines[3]);
        Assert.Equal(30, scanlines[4]);
        Assert.Equal(40, scanlines[5]);
    }

    [Fact]
    public void Png_Rgb_UsesColorType2()
    {
        var png = ImageEncoders.Encode(Rgb2x2(), ImageFormat.Png);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, png[..4]);
        int ihdr = 16; // 8 (signature) + 4 (length) + 4 (type)
        Assert.Equal(8, png[ihdr + 8]);   // bit depth
        Assert.Equal(2, png[ihdr + 9]);   // color type: truecolor
    }

    [Fact]
    public void Bmp_Gray_PaletteAndBottomUpRows()
    {
        var bmp = ImageEncoders.Encode(Gray2x2(), ImageFormat.Bmp);

        Assert.Equal((byte)'B', bmp[0]);
        Assert.Equal((byte)'M', bmp[1]);
        Assert.Equal(2, ReadLE32(bmp, 18));      // width
        Assert.Equal(2, ReadLE32(bmp, 22));      // height
        Assert.Equal(8, ReadLE16(bmp, 28));      // bits per pixel
        int offset = ReadLE32(bmp, 10);
        Assert.Equal(14 + 40 + 256 * 4, offset);
        int paletteStart = 14 + 40;

        // Palette entry 10 must be (10,10,10,0): the identity grayscale ramp.
        Assert.Equal(10, bmp[paletteStart + 10 * 4]);
        Assert.Equal(10, bmp[paletteStart + 10 * 4 + 1]);
        Assert.Equal(10, bmp[paletteStart + 10 * 4 + 2]);

        // Pixels (at `offset`) are bottom-up: the second row comes first.
        Assert.Equal(30, bmp[offset + 0]);
        Assert.Equal(40, bmp[offset + 1]);
        Assert.Equal(10, bmp[offset + 2]);
        Assert.Equal(20, bmp[offset + 3]);
    }

    [Fact]
    public void Bmp_Rgb_BottomUpBgrWithRowPadding()
    {
        var bmp = ImageEncoders.Encode(Rgb2x2(), ImageFormat.Bmp);

        Assert.Equal(24, ReadLE16(bmp, 28));     // bits per pixel
        int offset = ReadLE32(bmp, 10);
        Assert.Equal(54, offset);

        int p = offset;
        // Bottom row first, each pixel BGR: (7,8,9) -> 9,8,7 and (10,11,12) -> 12,11,10.
        Assert.Equal(9, bmp[p++]);
        Assert.Equal(8, bmp[p++]);
        Assert.Equal(7, bmp[p++]);
        Assert.Equal(12, bmp[p++]);
        Assert.Equal(11, bmp[p++]);
        Assert.Equal(10, bmp[p++]);
        p += 2; // rows are padded to a 4-byte boundary (6 data bytes -> 2 pad)
        // Top row: (1,2,3) -> 3,2,1 and (4,5,6) -> 6,5,4.
        Assert.Equal(3, bmp[p++]);
        Assert.Equal(2, bmp[p++]);
        Assert.Equal(1, bmp[p++]);
        Assert.Equal(6, bmp[p++]);
        Assert.Equal(5, bmp[p++]);
        Assert.Equal(4, bmp[p]);
    }

    [Fact]
    public void Pnm_GrayIsP5_RgbIsP6_WithRawPixels()
    {
        const string header = "P5\n2 2\n255\n";
        var gray = ImageEncoders.Encode(Gray2x2(), ImageFormat.Pnm);
        Assert.Equal(header, Encoding.ASCII.GetString(gray, 0, header.Length));
        Assert.Equal(new byte[] { 10, 20, 30, 40 }, gray.Skip(header.Length).ToArray());

        var rgb = ImageEncoders.Encode(Rgb2x2(), ImageFormat.Pnm);
        Assert.Equal(header.Replace("P5", "P6"), Encoding.ASCII.GetString(rgb, 0, header.Length));
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 }, rgb.Skip(header.Length).ToArray());
    }

    [Fact]
    public async Task SaveImage_WritesFileAndReportsPath()
    {
        var image = Rgb2x2();
        var sourceType = new TestFunctionNodeType("test.imagesource",
            null,
            new[] { new PortSpec("image", typeof(ImageMap8)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = image }));

        var registry = StandardNodes.Create();
        var path = Path.Combine(Path.GetTempPath(), "bztest_save_image.png");
        var graph = new Graph();
        var source = graph.AddNode(sourceType.Create());
        var save = graph.AddNode(registry["image.save"].Create());
        save.SetValue("path", path);
        save.SetValue("format", ImageFormat.Png);
        graph.Connect(source.Output<ImageMap8>("image"), save.Input<ImageMap8>("image"));

        var evaluator = new GraphEvaluator(graph);
        var file = await evaluator.PullAsync<string>(save.Output<string>("file"));

        try
        {
            Assert.Equal(path, file);
            Assert.True(File.Exists(path));
            var bytes = File.ReadAllBytes(path);
            Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, bytes[..4]);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public async Task ImagePreview_PassesImageThrough()
    {
        var image = Gray2x2();
        var sourceType = new TestFunctionNodeType("test.imagesource2",
            null,
            new[] { new PortSpec("image", typeof(ImageMap8)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = image }));

        var registry = StandardNodes.Create();
        var graph = new Graph();
        var source = graph.AddNode(sourceType.Create());
        var preview = graph.AddNode(registry["image.preview"].Create());
        graph.Connect(source.Output<ImageMap8>("image"), preview.Input<ImageMap8>("image"));

        var outImage = await new GraphEvaluator(graph).PullAsync<ImageMap8>(preview.Output<ImageMap8>("image"));
        Assert.Same(image, outImage);
    }
}