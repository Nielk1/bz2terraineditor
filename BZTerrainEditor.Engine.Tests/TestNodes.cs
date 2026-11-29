using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>A configurable function node for tests: typed ports plus a delegate body.</summary>
public sealed class TestFunctionNode : Node
{
    private readonly Func<EvaluationContext, CancellationToken, ValueTask<IReadOnlyDictionary<string, object?>>> _body;

    public TestFunctionNode(NodeType type, Func<EvaluationContext, CancellationToken, ValueTask<IReadOnlyDictionary<string, object?>>> body) : base(type)
    {
        _body = body;
    }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
        => _body(ctx, cancellation);
}

public sealed class TestFunctionNodeType : NodeType
{
    private readonly IReadOnlyList<PortSpec> _inputs;
    private readonly IReadOnlyList<PortSpec> _outputs;
    private readonly Func<EvaluationContext, CancellationToken, ValueTask<IReadOnlyDictionary<string, object?>>> _body;

    public TestFunctionNodeType(
        string id,
        IReadOnlyList<PortSpec>? inputs,
        IReadOnlyList<PortSpec>? outputs,
        Func<EvaluationContext, CancellationToken, ValueTask<IReadOnlyDictionary<string, object?>>> body) : base(id)
    {
        _inputs = inputs ?? Array.Empty<PortSpec>();
        _outputs = outputs ?? Array.Empty<PortSpec>();
        _body = body;
    }

    public override string Name => "Test Function";
    public override IReadOnlyList<PortSpec> Inputs => _inputs;
    public override IReadOnlyList<PortSpec> Outputs => _outputs;
    public override Node Create() => new TestFunctionNode(this, _body);
}

/// <summary>Common test graph builders.</summary>
public static class TestGraphs
{
    /// <summary>A pass-through node type: int "in" -> int "out".</summary>
    public static Node PassNode(string id)
    {
        var type = new TestFunctionNodeType(id,
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["out"] = ctx.GetInput<int>("in") }));
        return type.Create();
    }

    /// <summary>A "value -> double" chain: value node (int) feeding a *2 node.</summary>
    public static (Graph graph, Node value, Node doubled, OutputPort<int> output) DoubleChain(int initialValue,
        Func<EvaluationContext, CancellationToken, ValueTask<IReadOnlyDictionary<string, object?>>>? bodyOverride = null)
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var value = graph.AddNode(registry["value.int"].Create());
        value.SetParameter("value", initialValue);
        var body = bodyOverride ?? ((ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["out"] = ctx.GetInput<int>("in") * 2 }));
        var type = new TestFunctionNodeType("test.doubler",
            new[] { new PortSpec("in", typeof(int)) },
            new[] { new PortSpec("out", typeof(int)) },
            body);
        var doubled = graph.AddNode(type.Create());
        graph.Connect(value.Output<int>("value"), doubled.Input<int>("in"));
        return (graph, value, doubled, doubled.Output<int>("out"));
    }
}
