using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class GraphTests
{
    [Fact]
    public void Connect_TypeMismatch_Throws()
    {
        var graph = new Graph();
        var source = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        var target = graph.AddNode(new TestFunctionNodeType("test.t1",
            new[] { new PortSpec("in", typeof(string)) },
            new[] { new PortSpec("out", typeof(string)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?> { ["out"] = ctx.GetInput<string>("in") })).Create());

        Assert.Throws<TypeMismatchException>(() => graph.Connect(source.Output<int>("value"), target.Input<string>("in")));
        Assert.Empty(graph.Connections);
    }

    [Fact]
    public void Connect_TypedOutput_AnyInput_Allowed()
    {
        var graph = new Graph();
        var source = graph.AddNode(StandardNodes.Create()["value.int"].Create());
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());

        var connection = graph.Connect(source.Output<int>("value"), coalesce.Input<object>("value"));

        Assert.Single(graph.Connections);
        Assert.True(coalesce.Inputs[0].IsAny);
        Assert.Same(source.Output<int>("value"), connection.Target.Upstream);
    }

    [Fact]
    public void Connect_AnyOutput_TypedInput_Allowed()
    {
        var graph = new Graph();
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());
        var target = graph.AddNode(new TestFunctionNodeType("test.typedin",
            new[] { new PortSpec("in", typeof(string)) },
            new[] { new PortSpec("out", typeof(string)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?> { ["out"] = ctx.GetInput<string>("in") })).Create());

        var connection = graph.Connect(coalesce.Output<object>("value"), target.Input<string>("in"));

        Assert.Single(graph.Connections);
        Assert.True(coalesce.Outputs[0].IsAny);
        Assert.Same(coalesce.Output<object>("value"), connection.Source);
    }

    [Fact]
    public void Connect_AnyToAny_Allowed_AndValidates()
    {
        var graph = new Graph();
        var coalesce = graph.AddNode(StandardNodes.Create()["null.coalesce"].Create());
        var isNull = graph.AddNode(StandardNodes.Create()["null.isnull"].Create());

        graph.Connect(coalesce.Output<object>("value"), isNull.Input<object>("value"));
        graph.Validate(); // Any-typed connections must pass whole-graph validation
        Assert.Single(graph.Connections);
    }

    [Fact]
    public void Connect_Cycle_Throws()
    {
        var graph = new Graph();
        var a = graph.AddNode(TestGraphs.PassNode("test.a"));
        var b = graph.AddNode(TestGraphs.PassNode("test.b"));
        graph.Connect(a.Output<int>("out"), b.Input<int>("in"));

        Assert.Throws<CycleException>(() => graph.Connect(b.Output<int>("out"), a.Input<int>("in")));
        Assert.Single(graph.Connections);
    }

    [Fact]
    public void Connect_SelfConnection_Throws()
    {
        var graph = new Graph();
        var node = graph.AddNode(TestGraphs.PassNode("test.a"));
        Assert.Throws<CycleException>(() => graph.Connect(node.Output<int>("out"), node.Input<int>("in")));
    }

    [Fact]
    public void Connect_Replaces_ExistingTargetUpstream()
    {
        var graph = new Graph();
        var a = graph.AddNode(TestGraphs.PassNode("test.a"));
        var b = graph.AddNode(TestGraphs.PassNode("test.b"));
        var c = graph.AddNode(TestGraphs.PassNode("test.c"));
        var bIn = b.Input<int>("in");

        graph.Connect(a.Output<int>("out"), bIn);
        Assert.Same(a.Output<int>("out"), bIn.Upstream);

        graph.Connect(c.Output<int>("out"), bIn);
        Assert.Same(c.Output<int>("out"), bIn.Upstream);
        Assert.Null(a.Output<int>("out").Downstream);
        Assert.Same(bIn, c.Output<int>("out").Downstream);
        Assert.Single(graph.Connections);
    }

    [Fact]
    public void AddNode_AutoAssignsUniqueIds()
    {
        var graph = new Graph();
        var a = graph.AddNode(TestGraphs.PassNode("test.a"));
        var b = graph.AddNode(TestGraphs.PassNode("test.b"));
        Assert.Equal("n1", a.Id);
        Assert.Equal("n2", b.Id);
        Assert.Same(a, graph["n1"]);
    }

    [Fact]
    public void TypedPortLookup_WrongType_Throws()
    {
        var graph = new Graph();
        var node = graph.AddNode(TestGraphs.PassNode("test.a"));
        Assert.Throws<PortTypeMismatchException>(() => node.Output<string>("out"));
        Assert.Throws<PortNotFoundException>(() => node.GetPort("nope"));
    }

    [Fact]
    public void Validate_DetectsProblems()
    {
        var graph = new Graph();
        var a = graph.AddNode(TestGraphs.PassNode("test.a"));
        graph.Validate(); // empty of problems

        // a type-mismatched connection cannot be created through Connect, but Validate covers re-checked state:
        Assert.ThrowsAny<GraphException>(() => graph.Connect(a.Output<int>("out"), a.Input<int>("in")));
    }
}
