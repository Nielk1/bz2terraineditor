using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>The cast node family: element-wise casts between scalar element types, for scalars and arrays of any rank.</summary>
public class CastNodesTests
{
    private static Node Source(string id, object? value)
        => new TestFunctionNodeType(id, null,
            new[] { new PortSpec("value", typeof(object)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = value })).Create();

    private static async Task<object?> Pull(string castId, object? value)
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(Source("test.castinput", value));
        var cast = graph.AddNode(registry[castId].Create());
        graph.Connect(source.Output<object>("value"), cast.Input<object>("value"));
        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(cast);
        return evaluator.TryGetOutput(cast, "value");
    }

    [Fact]
    public async Task Scalar_CastsConvertValues()
    {
        Assert.Equal(200.0f, await Pull("cast.uint8.float32", (byte)200));
        Assert.Equal((short)7, await Pull("cast.float32.int16", 7.0f));
        Assert.Equal(new UInt4(15), await Pull("cast.int32.uint4", 15));
        Assert.Equal(9.0f, await Pull("cast.uint4.float32", new UInt4(9)));
        Assert.Equal(3.0, await Pull("cast.float32.float64", 3.0f));
        Assert.Equal((short)-5, await Pull("cast.int8.int16", (sbyte)-5));
    }

    [Fact]
    public async Task Scalar_OverflowFails()
    {
        await Assert.ThrowsAsync<NodeConfigurationException>(() => Pull("cast.int32.uint8", 300));
        await Assert.ThrowsAsync<NodeConfigurationException>(() => Pull("cast.float32.uint4", 200.0f));
    }

    [Fact]
    public async Task Scalar_WrongInputTypeFails()
    {
        await Assert.ThrowsAsync<NodeConfigurationException>(() => Pull("cast.uint8.float32", (int)5));
    }

    [Fact]
    public async Task Array2D_CastPreservesShapeAndValues()
    {
        var source = new byte[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };
        var result = (float[,])await Pull("cast.uint8.float32", source);
        Assert.Equal(2, result.GetLength(0));
        Assert.Equal(3, result.GetLength(1));
        for (int y = 0; y < 2; y++)
            for (int x = 0; x < 3; x++)
                Assert.Equal(1 + y * 3 + x, result[y, x]);
    }

    [Fact]
    public async Task Array1D_And_3D_CastPreserveRank()
    {
        var v1 = (double[])await Pull("cast.uint8.float64", new byte[] { 10, 20, 30 });
        Assert.Equal(new[] { 10.0, 20.0, 30.0 }, v1);

        var v3 = new float[2, 2, 2];
        v3[1, 1, 1] = 42f;
        var result = (double[,,])await Pull("cast.float32.float64", v3); // 3D in -> 3D out
        Assert.Equal(2, result.GetLength(0));
        Assert.Equal(2, result.GetLength(1));
        Assert.Equal(2, result.GetLength(2));
        Assert.Equal(42.0, result[1, 1, 1]);
    }

    [Fact]
    public async Task Array_WrongElementTypeFails()
    {
        await Assert.ThrowsAsync<NodeConfigurationException>(() => Pull("cast.uint8.float32", new short[2, 2]));
    }

    [Fact]
    public async Task Array_OverflowFails()
    {
        await Assert.ThrowsAsync<NodeConfigurationException>(() => Pull("cast.int16.uint8", new short[1, 1] { { 300 } }));
    }

    [Fact]
    public async Task Null_PassesThrough()
    {
        Assert.Null(await Pull("cast.uint8.float32", null));
    }

    [Fact]
    public void Registry_HasEveryPair()
    {
        var registry = StandardNodes.Create();
        var casts = registry.All.Where(t => t.Id.StartsWith("cast.", StringComparison.Ordinal)).ToList();
        Assert.Equal(8 * 7, casts.Count); // 8 element types, every ordered pair
        Assert.Contains(casts, t => t.Id == "cast.uint8.float32");
        Assert.Contains(casts, t => t.Id == "cast.float32.uint8");
        Assert.Contains(casts, t => t.Id == "cast.int8.int16");
        Assert.Contains(casts, t => t.Id == "cast.uint4.float64");

        var sample = registry["cast.uint8.float32"];
        Assert.Equal("Cast (UInt8 to Float32)", sample.Name);
        Assert.True(sample.Inputs[0].IsAny);  // takes a UInt8 scalar or any-rank array
        Assert.True(sample.Outputs[0].IsAny); // yields a Float32 scalar or any-rank array
    }
}

