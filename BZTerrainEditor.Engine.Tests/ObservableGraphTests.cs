using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Presentation;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class ObservableGraphTests
{
    private static NodeType PassType() => TestGraphs.PassNode("x").Type;

    [Fact]
    public void Ctor_ProjectsExistingNodesAndConnections()
    {
        var graph = new Graph();
        var a = graph.AddNode(PassType().Create());
        var b = graph.AddNode(PassType().Create());
        graph.Connect(a.Output<int>("out"), b.Input<int>("in"));

        var obs = new ObservableGraph(graph);

        Assert.Equal(2, obs.Nodes.Count);
        var conn = Assert.Single(obs.Connections);
        Assert.Same(obs.Node(a), conn.SourceNode);
        Assert.Same(obs.Node(b), conn.TargetNode);
        Assert.False(conn.Source.IsInput);
        Assert.True(conn.Target.IsInput);
        Assert.Same(a.Output<int>("out"), conn.Source.Port);
        Assert.Same(b.Input<int>("in"), conn.Target.Port);
    }

    [Fact]
    public void Node_ExposesEnginePorts()
    {
        var obs = new ObservableGraph(new Graph());
        var node = obs.AddNode(PassType(), 0, 0);

        Assert.Single(node.Inputs);
        Assert.Single(node.Outputs);
        Assert.Equal("in", node.Inputs[0].Name);
        Assert.Equal("out", node.Outputs[0].Name);
        Assert.Equal(typeof(int), node.Inputs[0].DataType);
        Assert.True(node.Inputs[0].IsInput);
        Assert.False(node.Outputs[0].IsInput);
        // A single shared instance is returned for the same engine port.
        Assert.Same(node.Inputs[0], node.Port(node.Node.Inputs[0]));
    }

    [Fact]
    public void AddNode_CreatesObservableNodeWithPositionInEngine()
    {
        var obs = new ObservableGraph(new Graph());
        var changed = false;
        obs.Nodes.CollectionChanged += (_, _) => changed = true;

        var node = obs.AddNode(PassType(), 12.5, 30);

        Assert.Single(obs.Nodes);
        Assert.True(changed);
        Assert.Equal(12.5, node.X);
        Assert.Equal(30, node.Y);
        Assert.Equal(12.5f, node.Node.Position.X);
        Assert.Equal(30f, node.Node.Position.Y);
    }

    [Fact]
    public void MoveNode_KeepsEnginePositionInSync()
    {
        var obs = new ObservableGraph(new Graph());
        var node = obs.AddNode(PassType(), 0, 0);

        obs.MoveNode(node, 100, 50);

        Assert.Equal(100f, node.Node.Position.X);
        Assert.Equal(50f, node.Node.Position.Y);
    }

    [Fact]
    public void Connect_AddsWiredObservableConnection()
    {
        var obs = new ObservableGraph(new Graph());
        var a = obs.AddNode(PassType(), 0, 0);
        var b = obs.AddNode(PassType(), 100, 0);

        var conn = obs.Connect(a.Outputs[0], b.Inputs[0]);

        Assert.Same(a, conn.SourceNode);
        Assert.Same(b, conn.TargetNode);
        Assert.True(a.Outputs[0].IsConnected);
        Assert.True(b.Inputs[0].IsConnected);
    }

    [Fact]
    public void Connect_TypeMismatch_Throws()
    {
        var obs = new ObservableGraph(new Graph());
        var registry = StandardNodes.Create();
        var valueStr = obs.AddNode(registry["value.string"], 0, 0);
        var b = obs.AddNode(PassType(), 100, 0);

        Assert.Throws<TypeMismatchException>(() => obs.Connect(valueStr.Outputs[0], b.Inputs[0]));
        Assert.Empty(obs.Connections);
    }

    [Fact]
    public void Disconnect_RemovesConnection()
    {
        var obs = new ObservableGraph(new Graph());
        var a = obs.AddNode(PassType(), 0, 0);
        var b = obs.AddNode(PassType(), 100, 0);
        obs.Connect(a.Outputs[0], b.Inputs[0]);
        Assert.Single(obs.Connections);

        obs.Disconnect(b.Inputs[0]);

        Assert.Empty(obs.Connections);
        Assert.False(b.Inputs[0].IsConnected);
    }

    [Fact]
    public void RemoveNode_RemovesNodeAndItsConnections()
    {
        var obs = new ObservableGraph(new Graph());
        var a = obs.AddNode(PassType(), 0, 0);
        var b = obs.AddNode(PassType(), 100, 0);
        obs.Connect(a.Outputs[0], b.Inputs[0]);
        Assert.Single(obs.Connections);

        obs.RemoveNode(b);

        Assert.DoesNotContain(obs.Nodes, n => ReferenceEquals(n, b));
        Assert.Empty(obs.Connections);
    }

    [Fact]
    public void Selection_IsSinglePerGraph()
    {
        var obs = new ObservableGraph(new Graph());
        var a = obs.AddNode(PassType(), 0, 0);
        var b = obs.AddNode(PassType(), 100, 0);

        obs.SelectedNode = a;
        Assert.True(a.IsSelected);

        obs.SelectedNode = b;
        Assert.False(a.IsSelected);
        Assert.True(b.IsSelected);
        Assert.Same(b, obs.SelectedNode);

        obs.SelectedNode = null;
        Assert.False(b.IsSelected);
        Assert.Null(obs.SelectedNode);
    }

    [Fact]
    public void Name_RoundTripsToEngine()
    {
        var obs = new ObservableGraph(new Graph());
        obs.Name = "my workflow";
        Assert.Equal("my workflow", obs.Graph.Name);
    }
}