using System.Diagnostics;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class EvaluatorTests
{
    private static int _calls;

    [Fact]
    public async Task Pull_Computes_UpstreamCone()
    {
        _calls = 0;
        var (graph, _, _, output) = CountingChain(21);
        var evaluator = new GraphEvaluator(graph);
        Assert.Equal(42, await evaluator.PullAsync<int>(output));
    }

    [Fact]
    public async Task Pull_Caches_WhenInputsUnchanged()
    {
        _calls = 0;
        var (graph, _, _, output) = CountingChain(21);
        var evaluator = new GraphEvaluator(graph);

        Assert.Equal(42, await evaluator.PullAsync<int>(output));
        Assert.Equal(1, _calls);
        Assert.Equal(42, await evaluator.PullAsync<int>(output));
        Assert.Equal(1, _calls);
        Assert.Equal(42, await evaluator.PullAsync<int>(output));
        Assert.Equal(1, _calls);
    }

    [Fact]
    public async Task Pull_Recomputes_WhenParameterChanges()
    {
        _calls = 0;
        var (graph, source, _, output) = CountingChain(21);
        var evaluator = new GraphEvaluator(graph);

        await evaluator.PullAsync<int>(output);
        source.SetValue("value", 5);
        Assert.Equal(10, await evaluator.PullAsync<int>(output));
        Assert.Equal(2, _calls);
    }

    [Fact]
    public async Task Pull_UnconnectedInput_ThrowsNodeConfigurationException()
    {
        var graph = new Graph();
        var node = graph.AddNode(new TestFunctionNodeType("test.needin",
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?> { ["out"] = ctx.GetInput<int>("in") })).Create());

        var evaluator = new GraphEvaluator(graph);
        var ex = await Record.ExceptionAsync(async () => await evaluator.PullAsync<int>(node.Output<int>("out")));
        var nce = Assert.IsAssignableFrom<NodeConfigurationException>(ex);
        Assert.Same(node, nce.Node);
    }

    [Fact]
    public async Task Pull_Fault_Surfaces_NodeEvaluationException()
    {
        var graph = new Graph();
        var node = graph.AddNode(new TestFunctionNodeType("test.boom",
            null,
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => throw new InvalidOperationException("kaput")).Create());

        var evaluator = new GraphEvaluator(graph);
        int failedEvents = 0;
        evaluator.NodeFailed += (_, _) => failedEvents++;

        var ex = await Record.ExceptionAsync(async () => await evaluator.PullAsync<int>(node.Output<int>("out")));
        var nee = Assert.IsType<NodeEvaluationException>(ex);
        Assert.Same(node, nee.Node);
        Assert.IsType<InvalidOperationException>(nee.InnerException);
        Assert.Equal(1, failedEvents);
    }

    [Fact]
    public async Task Pull_Cancellation_StopsRunAndDownstream()
    {
        int downstreamCalls = 0;
        var graph = new Graph();
        var slow = graph.AddNode(new TestFunctionNodeType("test.slow",
            null,
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) =>
            {
                Task.Delay(2000, ct).Wait(ct);
                return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(new Dictionary<string, object?> { ["out"] = 1 });
            }).Create());
        var down = graph.AddNode(new TestFunctionNodeType("test.down",
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) =>
            {
                Interlocked.Increment(ref downstreamCalls);
                return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(new Dictionary<string, object?> { ["out"] = ctx.GetInput<int>("in") });
            }).Create());
        graph.Connect(slow.Output<int>("out"), down.Input<int>("in"));

        var evaluator = new GraphEvaluator(graph);
        using var cts = new CancellationTokenSource(200);
        var stopwatch = Stopwatch.StartNew();
        var ex = await Record.ExceptionAsync(async () => await evaluator.PullAsync<int>(down.Output<int>("out"), cts.Token));
        stopwatch.Stop();

        Assert.IsAssignableFrom<OperationCanceledException>(ex);
        Assert.True(stopwatch.Elapsed < TimeSpan.FromMilliseconds(1500), $"cancellation took {stopwatch.Elapsed}");
        Assert.Equal(0, downstreamCalls);
    }

    [Fact]
    public async Task Pull_Concurrent_BranchesOverlap()
    {
        var graph = new Graph();
        Func<string, Node> slowBranch = id => graph.AddNode(new TestFunctionNodeType(id,
            null,
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) =>
            {
                Task.Delay(400, ct).Wait(ct);
                return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(new Dictionary<string, object?> { ["out"] = 42 });
            }).Create());
        var a = slowBranch("test.a");
        var b = slowBranch("test.b");
        var sum = graph.AddNode(new TestFunctionNodeType("test.sum",
            new[] { new PortSpec("a", typeof(int)), new PortSpec("b", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?> { ["out"] = ctx.GetInput<int>("a") + ctx.GetInput<int>("b") })).Create());
        graph.Connect(a.Output<int>("out"), sum.Input<int>("a"));
        graph.Connect(b.Output<int>("out"), sum.Input<int>("b"));

        var evaluator = new GraphEvaluator(graph);
        var stopwatch = Stopwatch.StartNew();
        var result = await evaluator.PullAsync<int>(sum.Output<int>("out"));
        stopwatch.Stop();

        Assert.Equal(84, result);
        Assert.True(stopwatch.Elapsed < TimeSpan.FromMilliseconds(750),
            $"independent branches should overlap (serial would be ~800ms), took {stopwatch.Elapsed}");
    }

    [Fact]
    public async Task Pull_Diamond_SharedUpstream_ComputesOnce()
    {
        int aCalls = 0;
        var graph = new Graph();
        var a = graph.AddNode(new TestFunctionNodeType("test.a",
            null,
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) =>
            {
                Interlocked.Increment(ref aCalls);
                return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(new Dictionary<string, object?> { ["out"] = 7 });
            }).Create());
        var b = graph.AddNode(TestGraphs.PassNode("test.b"));
        var c = graph.AddNode(TestGraphs.PassNode("test.c"));
        var d = graph.AddNode(new TestFunctionNodeType("test.d",
            new[] { new PortSpec("a", typeof(int)), new PortSpec("b", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?> { ["out"] = ctx.GetInput<int>("a") + ctx.GetInput<int>("b") })).Create());
        graph.Connect(a.Output<int>("out"), b.Input<int>("in"));
        graph.Connect(a.Output<int>("out"), c.Input<int>("in"));
        graph.Connect(b.Output<int>("out"), d.Input<int>("a"));
        graph.Connect(c.Output<int>("out"), d.Input<int>("b"));

        var evaluator = new GraphEvaluator(graph);
        Assert.Equal(14, await evaluator.PullAsync<int>(d.Output<int>("out")));
        Assert.Equal(1, aCalls);
    }

    [Fact]
    public async Task Pull_GlobalReference_ResolvesAndInvalidates()
    {
        var graph = new Graph();
        graph.Globals.Add(new GlobalVariable { Name = "g", DataType = typeof(int) });
        var value = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        value.SetValue("value", new GlobalReference("g"));

        var evaluator = new GraphEvaluator(graph);

        graph.Globals[0].Value = 99;
        Assert.Equal(99, await evaluator.PullAsync<int>(value.Output<int>("value")));

        graph.Globals[0].Value = 100; // stamp changes -> recompute
        Assert.Equal(100, await evaluator.PullAsync<int>(value.Output<int>("value")));
    }

    [Fact]
    public async Task Pull_Coalesce_FirstNonNullWins()
    {
        var graph = new Graph();
        var first = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        first.SetValue("value", 7);
        var fallback = graph.AddNode(StandardNodes.Create()["value.string"].Create());
        fallback.SetValue("value", "unused");
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());
        graph.Connect(first.Output<int>("value"), coalesce.Input<object>("value"));
        graph.Connect(fallback.Output<string>("value"), coalesce.Input<object>("fallback"));

        var result = await new GraphEvaluator(graph).PullAsync<object>(coalesce.Output<object>("value"));
        Assert.Equal(7, result);
    }

    [Fact]
    public async Task Pull_Coalesce_FirstNull_UsesFallback()
    {
        var graph = new Graph();
        var fallback = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        fallback.SetValue("value", 42);
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());
        graph.Connect(fallback.Output<int>("value"), coalesce.Input<object>("fallback"));

        var result = await new GraphEvaluator(graph).PullAsync<object>(coalesce.Output<object>("value"));
        Assert.Equal(42, result);
    }

    [Fact]
    public async Task Pull_IsNull_DetectsNullAndNonNull()
    {
        var graph = new Graph();
        var value = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        value.SetValue("value", 5);
        var isNull = graph.AddNode(StandardNodes.Create()["null.isnull"].Create());
        graph.Connect(value.Output<int>("value"), isNull.Input<object>("value"));

        var evaluator = new GraphEvaluator(graph);
        Assert.False(await evaluator.PullAsync<bool>(isNull.Output<bool>("isNull")));

        graph.Disconnect(isNull.Input<object>("value")); // no value now -> null
        Assert.True(await evaluator.PullAsync<bool>(isNull.Output<bool>("isNull")));
    }

    [Fact]
    public async Task Pull_AnyPassThrough_RuntimeTypeFeedsTypedConsumer()
    {
        var graph = new Graph();
        var source = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        source.SetValue("value", 9);
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());
        var consumer = TypedIntConsumer(graph);
        graph.Connect(source.Output<int>("value"), coalesce.Input<object>("value"));
        graph.Connect(coalesce.Output<object>("value"), consumer.Input<int>("in"));

        var result = await new GraphEvaluator(graph).PullAsync<int>(consumer.Output<int>("out"));
        Assert.Equal(9, result);
    }

    [Fact]
    public async Task Pull_AnyPassThrough_RuntimeTypeMismatch_ThrowsDescriptiveError()
    {
        var graph = new Graph();
        var source = graph.AddNode(StandardNodes.Create()["value.string"].Create());
        source.SetValue("value", "not a number");
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());
        var consumer = TypedIntConsumer(graph);
        graph.Connect(source.Output<string>("value"), coalesce.Input<object>("value"));
        graph.Connect(coalesce.Output<object>("value"), consumer.Input<int>("in"));

        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullNodeAsync(consumer));
        var nce = Assert.IsAssignableFrom<NodeConfigurationException>(ex);
        Assert.Contains("Int32", nce.Message);
        Assert.Contains("String", nce.Message);
    }

    /// <summary>A test node consuming a typed Int32 input.</summary>
    private static Node TypedIntConsumer(Graph graph)
        => graph.AddNode(new TestFunctionNodeType("test.typed",
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?> { ["out"] = ctx.GetInput<int>("in") })).Create());

    [Fact]
    public async Task Pull_MissingGlobal_Throws()
    {
        var graph = new Graph();
        graph.Globals.Add(new GlobalVariable { Name = "g", DataType = typeof(int) }); // no value
        var value = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        value.SetValue("value", new GlobalReference("g"));

        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullAsync<int>(value.Output<int>("value")));
        Assert.IsType<MissingGlobalVariableException>(ex);
    }

    private static (Graph graph, Node value, Node doubled, OutputPort<int> output) CountingChain(int initialValue)
        => TestGraphs.DoubleChain(initialValue,
            (ctx, ct) =>
            {
                Interlocked.Increment(ref _calls);
                return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                    new Dictionary<string, object?> { ["out"] = ctx.GetInput<int>("in") * 2 });
            });
}
