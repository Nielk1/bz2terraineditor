using System.Drawing;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Workflow;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class WorkflowTests
{
    [Fact]
    public void RoundTrip_PreservesGraph()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph { Name = "roundtrip" };
        graph.Globals.Add(new GlobalVariable { Name = "input1", DataType = typeof(string) });
        graph.Globals.Add(new GlobalVariable { Name = "scale", DataType = typeof(double), Value = 2.5 });

        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetParameter("path", new GlobalReference("input1"));
        import.Position = new PointF(10, 20);

        var extents = graph.AddNode(registry["extents.int16"].Create());
        extents.Position = new PointF(200, 40);

        graph.Connect(import.Output<Int16[,]>("height16"), extents.Input<Int16[,]>("value"));

        var json = WorkflowSerializer.Serialize(graph);
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());

        Assert.Equal("roundtrip", restored.Name);
        Assert.Equal(2, restored.Globals.Count);
        Assert.Equal(typeof(string), restored.Globals[0].DataType);
        Assert.Equal(2.5, (double)restored.Globals[1].Value!);

        Assert.Equal(2, restored.Nodes.Count);
        var rImport = restored[import.Id];
        Assert.Equal("ter.import", rImport.Type.Id);
        Assert.IsType<GlobalReference>(rImport.GetRawParameter("path"));
        Assert.Equal(10, rImport.Position.X);
        Assert.Equal(20, rImport.Position.Y);

        Assert.Single(restored.Connections);
        var connection = restored.Connections[0];
        Assert.Equal("height16", connection.Source.Name);
        Assert.Equal("value", connection.Target.Name);
        Assert.Same(rImport, connection.SourceNode);
    }

    [Fact]
    public void RoundTrip_PreservesScalarParameters()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var export = graph.AddNode(registry["ter.export"].Create());
        export.SetParameter("path", "out.ter");
        export.SetParameter("version", 6);

        var json = WorkflowSerializer.Serialize(graph);
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());
        var rExport = restored[export.Id];
        Assert.Equal("out.ter", rExport.GetParameter<string>("path"));
        Assert.Equal(6, rExport.GetParameter<int>("version"));
    }

    [Fact]
    public void Deserialize_UnknownNodeType_Throws()
    {
        const string json = """{ "Format": "bzter.workflow/1", "Nodes": [ { "Id": "n1", "Type": "no.such.type" } ] }""";
        Assert.Throws<UnknownNodeTypeException>(() => WorkflowSerializer.Deserialize(json, StandardNodes.Create()));
    }

    [Fact]
    public void Deserialize_WrongFormat_Throws()
    {
        const string json = """{ "Format": "bzter.workflow/99", "Nodes": [] }""";
        Assert.Throws<InvalidWorkflowException>(() => WorkflowSerializer.Deserialize(json, StandardNodes.Create()));
    }

    [Fact]
    public void Deserialize_BadConnection_Throws()
    {
        const string json = """{ "Format": "bzter.workflow/1", "Nodes": [ { "Id": "n1", "Type": "value.int" } ], "Connections": [ { "From": "n1.value", "To": "n2.in" } ] }""";
        Assert.Throws<InvalidWorkflowException>(() => WorkflowSerializer.Deserialize(json, StandardNodes.Create()));
    }

    [Fact]
    public void SaveLoad_RoundTripsThroughDisk()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bzter-workflow-{Guid.NewGuid():N}.json");
        try
        {
            var graph = new Graph { Name = "disk" };
            var node = graph.AddNode(StandardNodes.Create()["value.string"].Create());
            node.SetParameter("value", "hello");
            WorkflowSerializer.Save(graph, path);

            var restored = WorkflowSerializer.Load(path, StandardNodes.Create());
            Assert.Equal("disk", restored.Name);
            Assert.Equal("hello", restored[node.Id].GetParameter<string>("value"));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
