using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>
/// The display-only run status of nodes: green (success), blue (soft failure / nulled),
/// red (failure), and how it is assigned, cleared and replayed by the evaluator.
/// </summary>
public class NodeStatusTests
{
    [Fact]
    public void SetErrorAndClearState_ToggleThePublicState()
    {
        var node = StandardNodes.Create()["value.int"].Create();
        node.SetError("outer handler fault");
        Assert.Equal(NodeStatus.Failed, node.Status);
        Assert.Equal("outer handler fault", node.StatusMessage);

        node.ClearState();
        Assert.Equal(NodeStatus.None, node.Status);
        Assert.Null(node.StatusMessage);
    }

    [Fact]
    public async Task Run_NodeWithNonNullOutput_IsSuccess()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var value = graph.AddNode(registry["value.int"].Create());
        value.SetValue("value", 5);

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(value);

        Assert.Equal(NodeStatus.Success, value.Status);
    }

    [Fact]
    public async Task Run_NodeWithAllNullOutputs_IsNulled()
    {
        // A pass-through fed with a null input passes null on to its consumer (soft failure).
        var type = new TestFunctionNodeType("test.strpass",
            new[] { new PortSpec("in", typeof(string)) },
            new[] { new PortSpec("out", typeof(string)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal)
                { ["out"] = ctx.TryGetInput<string>("in", out var v) ? v : null }));
        var graph = new Graph();
        var pass = graph.AddNode(type.Create());

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(pass);

        Assert.Equal(NodeStatus.Nulled, pass.Status);
    }

    [Fact]
    public async Task Run_ThrowingNode_IsForcedRed_AndDownstreamVictorStaysClean()
    {
        var throwing = new TestFunctionNodeType("test.thrower",
            null,
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => throw new InvalidOperationException("boom"));
        var downstream = new TestFunctionNodeType("test.pass",
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["out"] = ctx.GetInput<int>("in") }));
        var graph = new Graph();
        var boom = graph.AddNode(throwing.Create());
        var victim = graph.AddNode(downstream.Create());
        graph.Connect(boom.Output<int>("out"), victim.Input<int>("in"));

        var evaluator = new GraphEvaluator(graph);
        await Assert.ThrowsAnyAsync<Exception>(async () => await evaluator.PullNodeAsync(victim));

        Assert.Equal(NodeStatus.Failed, boom.Status);
        Assert.Contains("boom", boom.StatusMessage);
        Assert.Equal(NodeStatus.None, victim.Status); // a victim that only propagated the fault stays unmarked
    }

    [Fact]
    public async Task Run_UnusableInput_IsNulled_SoftNotRed()
    {
        // A node requesting a missing input reports a (soft) configuration problem, not a red failure.
        var type = new TestFunctionNodeType("test.required",
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["out"] = ctx.GetInput<int>("in") }));
        var graph = new Graph();
        var node = graph.AddNode(type.Create());

        var evaluator = new GraphEvaluator(graph);
        await Assert.ThrowsAnyAsync<Exception>(async () => await evaluator.PullNodeAsync(node));

        Assert.Equal(NodeStatus.Nulled, node.Status);
        Assert.NotNull(node.StatusMessage);
    }

    private sealed class MarkNulledNode : Node
    {
        public MarkNulledNode(NodeType type) : base(type) { }

        public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
        {
            MarkNulled("degraded result");
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["out"] = 42 });
        }
    }

    [Fact]
    public async Task Run_ExplicitNodeMark_WinsOverTheDefaultHeuristic()
    {
        // Even though the output is non-null (which would imply success), the node's own mark wins.
        var type = new TestFunctionNodeType("test.marknulled",
            null,
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["out"] = 42 }));
        var graph = new Graph();
        var node = graph.AddNode(new MarkNulledNode(type));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(node);

        Assert.Equal(NodeStatus.Nulled, node.Status);
        Assert.Equal("degraded result", node.StatusMessage);
    }

    [Fact]
    public async Task Run_TextNode_IsPassive_AndNeverColoured()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var note = graph.AddNode(registry["meta.note"].Create());

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(note);

        Assert.Empty(note.Inputs);
        Assert.Empty(note.Outputs);
        Assert.Equal(NodeStatus.None, note.Status);
    }

    [Fact]
    public async Task CacheHit_ReplaysTheRecordedOutcome()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var value = graph.AddNode(registry["value.int"].Create());
        value.SetValue("value", 5);

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(value);
        Assert.Equal(NodeStatus.Success, value.Status);

        // A fresh run starts clean (as EditorViewModel.RunAsync does) — the cache hit must restore the outcome.
        value.ClearState();
        Assert.Equal(NodeStatus.None, value.Status);
        await evaluator.PullNodeAsync(value);

        Assert.Equal(NodeStatus.Success, value.Status);
    }

    [Fact]
    public async Task ModifyNode_ClearsItsStatus()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var value = graph.AddNode(registry["value.int"].Create());
        value.SetValue("value", 5);

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(value);
        Assert.Equal(NodeStatus.Success, value.Status);

        value.SetValue("value", 6);
        Assert.Equal(NodeStatus.None, value.Status);
    }

    [Fact]
    public async Task Rewire_ClearsTheDownstreamCone()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var value = graph.AddNode(registry["value.int"].Create());
        value.SetValue("value", 5);
        var pass = graph.AddNode(TestGraphs.PassNode("test.pass"));
        graph.Connect(value.Output<int>("value"), pass.Input<int>("in"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(pass);
        Assert.Equal(NodeStatus.Success, pass.Status);

        graph.Disconnect(pass.Input<int>("in"));
        Assert.Equal(NodeStatus.None, pass.Status);

        graph.Connect(value.Output<int>("value"), pass.Input<int>("in"));
        Assert.Equal(NodeStatus.None, pass.Status); // reconnected but not re-run: still clean
    }
}
