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

    private static async Task<(Exception Ex, Node Cast)> PullFailing(string castId, object value)
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(Source("test.castinput", value));
        var cast = graph.AddNode(registry[castId].Create());
        graph.Connect(source.Output<object>("value"), cast.Input<object>("value"));
        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullNodeAsync(cast));
        return (ex!, cast);
    }

    [Fact]
    public async Task Scalar_AnyConvertibleInputIsAccepted()
    {
        Assert.Equal(200.0f, await Pull("cast.float32", (byte)200));
        Assert.Equal((short)7, await Pull("cast.int16", 7.0f));
        Assert.Equal(new UInt4(15), await Pull("cast.uint4", 15));
        Assert.Equal(9.0f, await Pull("cast.float32", new UInt4(9)));
        Assert.Equal(3.0, await Pull("cast.float64", 3.0f));
        Assert.Equal((short)-5, await Pull("cast.int16", (sbyte)-5));
        Assert.Equal(5, await Pull("cast.int32", 5.0));
        Assert.Equal((uint)7, await Pull("cast.uint32", 7));
    }

    [Fact]
    public async Task Scalar_OverflowFailsNodeRed()
    {
        var (ex, cast) = await PullFailing("cast.uint8", 300);
        Assert.Equal(NodeStatus.Failed, cast.Status);
        var npe = Assert.IsType<NodeEvaluationException>(ex);
        Assert.Contains("UInt8", npe.Message);

        var (ex2, _) = await PullFailing("cast.uint4", 200.0f);
        Assert.IsType<NodeEvaluationException>(ex2);
    }

    [Fact]
    public async Task Scalar_UnconvertibleInputFailsNodeRed()
    {
        var (ex, cast) = await PullFailing("cast.float32", "not a number");
        Assert.Equal(NodeStatus.Failed, cast.Status);
        var npe = Assert.IsType<NodeEvaluationException>(ex);
        Assert.Contains("String", npe.Message);
        Assert.Contains("Float32", npe.Message);

        var (ex2, _) = await PullFailing("cast.int32", new object());
        Assert.IsType<NodeEvaluationException>(ex2);
    }

    [Fact]
    public async Task Array2D_CastPreservesShapeAndValues()
    {
        var source = new byte[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };
        var result = (float[,])await Pull("cast.float32", source);
        Assert.Equal(2, result.GetLength(0));
        Assert.Equal(3, result.GetLength(1));
        for (int y = 0; y < 2; y++)
            for (int x = 0; x < 3; x++)
                Assert.Equal(1 + y * 3 + x, result[y, x]);
    }

    [Fact]
    public async Task Array1D_And_3D_CastPreserveRank()
    {
        var v1 = (double[])await Pull("cast.float64", new byte[] { 10, 20, 30 });
        Assert.Equal(new[] { 10.0, 20.0, 30.0 }, v1);

        var v3 = new float[2, 2, 2];
        v3[1, 1, 1] = 42f;
        var result = (double[,,])await Pull("cast.float64", v3); // 3D in -> 3D out
        Assert.Equal(2, result.GetLength(0));
        Assert.Equal(2, result.GetLength(1));
        Assert.Equal(2, result.GetLength(2));
        Assert.Equal(42.0, result[1, 1, 1]);
    }

    [Fact]
    public async Task Array_UnconvertibleElementTypeFails()
    {
        await PullFailing("cast.float32", new object[2, 2] { { "a", "b" }, { "c", "d" } });
    }

    [Fact]
    public async Task Array_OverflowFails()
    {
        await PullFailing("cast.uint8", new short[1, 1] { { 300 } });
    }

    [Fact]
    public async Task Null_PassesThroughAsNulled()
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(Source("test.castinput", null));
        var cast = graph.AddNode(registry["cast.float32"].Create());
        graph.Connect(source.Output<object>("value"), cast.Input<object>("value"));
        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(cast);
        Assert.Null(evaluator.TryGetOutput(cast, "value"));
        Assert.Equal(NodeStatus.Nulled, cast.Status);
    }

    [Fact]
    public void Registry_HasOneCastPerTargetType()
    {
        var registry = StandardNodes.Create();
        var casts = registry.All.Where(t => t.Id.StartsWith("cast.", StringComparison.Ordinal)).ToList();
        Assert.Equal(8, casts.Count); // one per scalar element type
        Assert.Contains(casts, t => t.Id == "cast.float32");
        Assert.Contains(casts, t => t.Id == "cast.uint8");
        Assert.Contains(casts, t => t.Id == "cast.int16");
        Assert.Contains(casts, t => t.Id == "cast.uint4");

        var sample = registry["cast.float32"];
        Assert.Equal("To Float32", sample.Name);
        Assert.True(sample.Inputs[0].IsAny); // takes any convertible scalar or any-rank array
        Assert.Equal(typeof(float), sample.Outputs[0].DataType); // the output type is what the node says
    }

    [Fact]
    public void TypedOutput_FeedsScalarAndArrayConsumers()
    {
        var registry = StandardNodes.Create();
        Node consumer(Type t, string id) =>
            new TestFunctionNodeType(id, new[] { new PortSpec("value", t) }, null,
                (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                    new Dictionary<string, object?>(StringComparer.Ordinal))).Create();

        // declared Float32 -> a Float32 input: allowed
        var g1 = new Graph();
        var c1 = g1.AddNode(registry["cast.float32"].Create());
        var s1 = g1.AddNode(consumer(typeof(float), "test.scalar"));
        g1.Connect(c1.Output<float>("value"), s1.Input<float>("value"));

        // declared Float32 -> a Float32[,] input: allowed (a "To X" output may carry an X array;
        // the concrete shape is checked when the value is consumed)
        var g2 = new Graph();
        var c2 = g2.AddNode(registry["cast.float32"].Create());
        var s2 = g2.AddNode(consumer(typeof(float[,]), "test.array"));
        g2.Connect(c2.Output<float>("value"), s2.Input<float[,]>("value"));
    }

    [Fact]
    public async Task ArrayPipeline_FlowsThroughTypedConsumer()
    {
        float[,] captured = new float[0, 0];
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var source = graph.AddNode(Source("test.bytearray", new byte[2, 2] { { 1, 2 }, { 3, 4 } }));
        var cast = graph.AddNode(registry["cast.float32"].Create());
        var consumer = graph.AddNode(new TestFunctionNodeType("test.floatarray",
            new[] { new PortSpec("value", typeof(float[,])) }, null,
            (ctx, ct) =>
            {
                captured = ctx.GetInput<float[,]>("value");
                return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                    new Dictionary<string, object?>(StringComparer.Ordinal));
            }).Create());
        graph.Connect(source.Output<object>("value"), cast.Input<object>("value"));
        graph.Connect(cast.Output<float>("value"), consumer.Input<float[,]>("value"));

        await new GraphEvaluator(graph).PullNodeAsync(consumer);
        Assert.Equal(new float[,] { { 1, 2 }, { 3, 4 } }, captured);
    }
}

