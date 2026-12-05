using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Bz2TerFile;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>
/// The BZ2 stored-normal packing (one byte per vertex = an index into the 256-entry pitch/yaw
/// table) and the nodes that convert it: Normal Decode (byte -> Float32 RGB map), Normal Encode
/// (Float32 RGB map -> byte) and Normal Generate (height map -> Float32 RGB map).
/// </summary>
public class NormalMapTests
{
    [Fact]
    public void StoredNormalTable_MatchesTheBZ2Layout()
    {
        var t = TerrainMath.StoredNormalTable;
        Assert.Equal(256, t.Length);

        // Every entry is a unit vector pointing upward (terrain normals never dip below the horizon).
        foreach (var n in t)
        {
            double len = Math.Sqrt((double)n.X * n.X + (double)n.Y * n.Y + (double)n.Z * n.Z);
            Assert.InRange(len, 0.999, 1.001);
            Assert.True(n.Y > 0);
        }

        // Index 0: first pitch (-15π/32), yaw 0 -> (0, +sin(15π/32), +cos(15π/32)) — nearly straight up.
        double p0 = Math.PI * 15 / 32;
        Assert.InRange(t[0].X, -1e-6, 1e-6);
        Assert.InRange(t[0].Y, (float)Math.Sin(p0) - 1e-4f, (float)Math.Sin(p0) + 1e-4f);
        Assert.InRange(t[0].Z, (float)Math.Cos(p0) - 1e-4f, (float)Math.Cos(p0) + 1e-4f);

        // Index 32: start of row 1 — pitch -13π/32 and the zigzag half-step yaw offset (π/32).
        double p1 = Math.PI * 13 / 32, y1 = Math.PI / 32;
        Assert.InRange(t[32].X, (float)(Math.Sin(y1) * Math.Cos(p1)) - 1e-4f, (float)(Math.Sin(y1) * Math.Cos(p1)) + 1e-4f);
        Assert.InRange(t[32].Y, (float)Math.Sin(p1) - 1e-4f, (float)Math.Sin(p1) + 1e-4f);
        Assert.InRange(t[32].Z, (float)(Math.Cos(y1) * Math.Cos(p1)) - 1e-4f, (float)(Math.Cos(y1) * Math.Cos(p1)) + 1e-4f);
    }

    [Fact]
    public void EncodeDecode_RoundTrips_EveryStoredByte()
    {
        for (int b = 0; b < 256; b++)
        {
            var n = TerrainMath.DecodeStoredNormal((byte)b);
            Assert.Equal((byte)b, TerrainMath.EncodeStoredNormal(n.X, n.Y, n.Z));
        }
    }

    [Fact]
    public void Encode_KeepsTheDirection_WithinQuantization()
    {
        // Unnormalized inputs on purpose: the decoded direction must stay close to the input
        // (within the table's ~11°/22.5° quantization).
        (float x, float y, float z)[] directions = { (0.3f, 1.0f, 0.2f), (1f, 0.5f, 0f), (0f, 0.5f, -0.8f), (0.2f, 0.1f, 0.2f) };
        foreach (var (x, y, z) in directions)
        {
            var n = TerrainMath.DecodeStoredNormal(TerrainMath.EncodeStoredNormal(x, y, z));
            double inLen = Math.Sqrt((double)x * x + y * y + z * z);
            double dot = ((double)n.X * x + n.Y * y + n.Z * z) / inLen; // table entries are unit vectors
            Assert.InRange(dot, 0.99, 1.001);
        }
    }

    private static Node SingleMapSource(string id, string portName, object map)
        => new TestFunctionNodeType(id, null,
            new[] { new PortSpec(portName, map.GetType()) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { [portName] = map })).Create();

    [Fact]
    public async Task DecodeNode_ByteMap_BecomesRgbMap()
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(SingleMapSource("test.storednormals", "stored", new byte[2, 2] { { 0, 1 }, { 32, 33 } }));
        var decode = graph.AddNode(registry["battlezone.ter.normal.decode"].Create());
        graph.Connect(source.Output<byte[,]>("stored"), decode.Input<byte[,]>("stored"));

        var evaluator = new GraphEvaluator(graph);
        var normal = await evaluator.PullAsync<ColorMapRgbF32>(decode.Output<ColorMapRgbF32>("normal"));

        int[] indices = { 0, 1, 32, 33 };
        for (int i = 0; i < 4; i++)
        {
            var expected = TerrainMath.StoredNormalTable[indices[i]];
            Assert.Equal(expected.X, normal!.Rgb[i * 3], 5);       // R = X
            Assert.Equal(expected.Y, normal.Rgb[i * 3 + 1], 5);    // G = Y
            Assert.Equal(expected.Z, normal.Rgb[i * 3 + 2], 5);    // B = Z
        }
    }

    [Fact]
    public async Task EncodeNode_RgbMap_BecomesByteMap()
    {
        int[] indices = { 5, 6, 97, 98 };
        var table = TerrainMath.StoredNormalTable;
        var rgb = new float[2 * 2 * 3];
        for (int i = 0; i < 4; i++)
        {
            rgb[i * 3] = table[indices[i]].X;
            rgb[i * 3 + 1] = table[indices[i]].Y;
            rgb[i * 3 + 2] = table[indices[i]].Z;
        }
        var map = new ColorMapRgbF32(2, 2, rgb);

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(new TestFunctionNodeType("test.rgbnormals", null,
            new[] { new PortSpec("normal", typeof(ColorMapRgbF32)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["normal"] = map })).Create());
        var encode = graph.AddNode(registry["battlezone.ter.normal.encode"].Create());
        graph.Connect(source.Output<ColorMapRgbF32>("normal"), encode.Input<ColorMapRgbF32>("normal"));

        var stored = await new GraphEvaluator(graph).PullAsync<byte[,]>(encode.Output<byte[,]>("stored"));
        for (int i = 0; i < 4; i++)
            Assert.Equal(indices[i], stored![i / 2, i % 2]);
    }

    [Fact]
    public async Task GenerateNode_FlatMap_IsStraightUp()
    {
        var flat = new float[4, 4];
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                flat[y, x] = 100f;

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(SingleMapSource("test.flatheights", "height", flat));
        var gen = graph.AddNode(registry["battlezone.ter.normal.generate"].Create());
        graph.Connect(source.Output<float[,]>("height"), gen.Input<float[,]>("height"));

        var evaluator = new GraphEvaluator(graph);
        var normal = await evaluator.PullAsync<ColorMapRgbF32>(gen.Output<ColorMapRgbF32>("normal"));

        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
            {
                int i = (y * 4 + x) * 3;
                Assert.InRange(normal!.Rgb[i], -1e-3f, 1e-3f);      // R (X)
                Assert.InRange(normal.Rgb[i + 2], -1e-3f, 1e-3f);   // B (Z)
                Assert.InRange(normal.Rgb[i + 1], 0.999f, 1.001f);  // G (Y, up)
            }
    }

    [Fact]
    public async Task GenerateNode_SlopeRisingInZ_TiltsNormalTowardMinusZ()
    {
        var height = new float[8, 8];
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                height[y, x] = 10f * y; // steep slope, rising toward +z

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(SingleMapSource("test.slope", "height", height));
        var gen = graph.AddNode(registry["battlezone.ter.normal.generate"].Create());
        graph.Connect(source.Output<float[,]>("height"), gen.Input<float[,]>("height"));

        var normal = await new GraphEvaluator(graph).PullAsync<ColorMapRgbF32>(gen.Output<ColorMapRgbF32>("normal"));
        int i = (4 * 8 + 4) * 3; // vertex (x=4, z=4) of the 8x8 map
        Assert.InRange(normal!.Rgb[i + 2], -1f, -0.5f);  // B (Z): faces downhill (toward -z)
        Assert.InRange(normal.Rgb[i + 1], 0.05f, 0.5f);  // G (Y): still upward, but strongly tilted
        Assert.InRange(normal.Rgb[i], -1e-3f, 1e-3f);    // R (X): no x-slope
    }

    [Fact]
    public async Task NormalDecode_NullInput_EmitsNullOutputs_WithoutThrowing()
    {
        var nullSource = new TestFunctionNodeType("test.nullstored", null,
            new[] { new PortSpec("stored", typeof(byte[,])) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["stored"] = null }));

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(nullSource.Create());
        var decode = graph.AddNode(registry["battlezone.ter.normal.decode"].Create());
        graph.Connect(source.Output<byte[,]>("stored"), decode.Input<byte[,]>("stored"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(decode);
        Assert.Null(evaluator.TryGetOutput(decode, "normal"));
    }

    [Fact]
    public void BZCC_NamesAndRegistration()
    {
        var registry = StandardNodes.Create();
        Assert.Equal("BZ2/BZCC TER Import", registry["battlezone.ter.import"].Name);
        Assert.Equal("BZ2/BZCC TER Export", registry["battlezone.ter.export"].Name);
        Assert.Equal("BZ2/BZCC Normal Decode", registry["battlezone.ter.normal.decode"].Name);
        Assert.Equal("BZ2/BZCC Normal Encode", registry["battlezone.ter.normal.encode"].Name);
        Assert.Equal("BZ2/BZCC Normal Generate", registry["battlezone.ter.normal.generate"].Name);
    }
}
