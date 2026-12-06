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

        var import = graph.AddNode(registry["battlezone.ter.import"].Create());
        import.SetValue("path", new GlobalReference("input1"));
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
        Assert.Equal("battlezone.ter.import", rImport.Type.Id);
        Assert.IsType<GlobalReference>(rImport.GetRawValue("path"));
        Assert.Equal(10, rImport.Position.X);
        Assert.Equal(20, rImport.Position.Y);

        Assert.Single(restored.Connections);
        var connection = restored.Connections[0];
        Assert.Equal("height16", connection.Source.Name);
        Assert.Equal("value", connection.Target.Name);
        Assert.Same(rImport, connection.SourceNode);
    }

    [Fact]
    public void RoundTrip_AnyTypedConnections_Preserve()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph { Name = "any" };
        var value = graph.AddNode(registry["value.int"].Create());
        value.SetValue("value", 3);
        var coalesce = graph.AddNode(registry["null.coalesce"].Create());
        var isNull = graph.AddNode(registry["null.isnull"].Create());
        graph.Connect(value.Output<int>("value"), coalesce.Input<object>("value"));
        graph.Connect(coalesce.Output<object>("value"), isNull.Input<object>("value"));

        var json = WorkflowSerializer.Serialize(graph);
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());

        Assert.Equal(3, restored.Nodes.Count);
        Assert.Equal(2, restored.Connections.Count);
        var rCoalesce = restored[coalesce.Id];
        Assert.Equal("null.coalesce", rCoalesce.Type.Id);
        Assert.True(rCoalesce.Inputs[0].IsAny);
        Assert.True(rCoalesce.Outputs[0].IsAny);
        Assert.True(restored[isNull.Id].Inputs[0].IsAny);
    }

    [Fact]
    public void RoundTrip_PreservesScalarParameters()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var export = graph.AddNode(registry["battlezone.ter.export"].Create());
        export.SetValue("path", "out.ter");
        export.SetValue("version", 6);

        var json = WorkflowSerializer.Serialize(graph);
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());
        var rExport = restored[export.Id];
        Assert.Equal("out.ter", rExport.GetValue<string>("path"));
        Assert.Equal(6, rExport.GetValue<int>("version"));
    }

    [Fact]
    public void Deserialize_UnknownNodeType_SkipsAndReports()
    {
        const string json = """{ "Format": "bzter.workflow/1", "Nodes": [ { "Id": "n1", "Type": "value.int" }, { "Id": "n2", "Type": "no.such.type" } ] }""";
        var reported = new List<string>();
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create(), reported.Add);

        Assert.Single(restored.Nodes);
        Assert.Contains("n1", restored.Nodes.Single().Id);
        Assert.Single(reported);
        Assert.Contains("no.such.type", reported[0]);
    }

    [Fact]
    public void Deserialize_WrongFormat_Throws()
    {
        const string json = """{ "Format": "bzter.workflow/99", "Nodes": [] }""";
        Assert.Throws<InvalidWorkflowException>(() => WorkflowSerializer.Deserialize(json, StandardNodes.Create()));
    }

    [Fact]
    public void Deserialize_BadConnection_SkipsAndReports()
    {
        const string json = """{ "Format": "bzter.workflow/1", "Nodes": [ { "Id": "n1", "Type": "value.int" }, { "Id": "n2", "Type": "value.int" } ], "Connections": [ { "From": "n1.value", "To": "n2.in" } ] }""";
        var reported = new List<string>();
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create(), reported.Add);

        Assert.Equal(2, restored.Nodes.Count);
        Assert.Empty(restored.Connections);
        Assert.Single(reported);
        Assert.Contains("n2.in", reported[0]);
    }

    [Fact]
    public void Deserialize_LegacyNegativeMinMaxOnUnsignedPreview_DegradesToDefault()
    {
        // Legacy files stored the 'auto' min/max as -1 (a double). Now that min/max are typed to the
        // element type, a negative value no longer fits an unsigned slot and must degrade to the
        // type default (0) instead of failing the whole load.
        const string json = """{ "Format": "bzter.workflow/1", "Nodes": [ { "Id": "n1", "Type": "rasterize.uint8", "Params": { "min": "-1", "max": "20" } } ] }""";
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());
        var node = restored["n1"];
        Assert.Equal(0, node.GetValue<byte>("min"));    // -1 -> out of range for byte -> default (auto)
        Assert.Equal(20, node.GetValue<byte>("max"));   // 20 fits in byte -> preserved
    }

    [Fact]
    public void SaveLoad_RoundTripsThroughDisk()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bzter-workflow-{Guid.NewGuid():N}.json");
        try
        {
            var graph = new Graph { Name = "disk" };
            var node = graph.AddNode(StandardNodes.Create()["value.string"].Create());
            node.SetValue("value", "hello");
            WorkflowSerializer.Save(graph, path);

            var restored = WorkflowSerializer.Load(path, StandardNodes.Create());
            Assert.Equal("disk", restored.Name);
            Assert.Equal("hello", restored[node.Id].GetValue<string>("value"));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void RoundTrip_PreservesNodeWidthHeightAndCentreSplitBar()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var import = graph.AddNode(registry["battlezone.ter.import"].Create());
        import.SetValue("path", "in.ter");
        import.Width = 320f;
        import.Height = 180f;
        import.SplitRatio = 0.3f;

        var json = WorkflowSerializer.Serialize(graph);
        Assert.Contains("\"Width\"", json);
        Assert.Contains("\"Height\"", json);
        Assert.Contains("\"SplitRatio\"", json);

        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());
        Assert.Equal(320f, restored[import.Id].Width);
        Assert.Equal(180f, restored[import.Id].Height);
        Assert.Equal(0.3f, restored[import.Id].SplitRatio, precision: 4);
    }

    [Fact]
    public void RoundTrip_DefaultLayout_StaysAtDefaults()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var node = graph.AddNode(registry["value.int"].Create());

        var restored = WorkflowSerializer.Deserialize(WorkflowSerializer.Serialize(graph), StandardNodes.Create());
        Assert.Equal(200f, restored[node.Id].Width);
        Assert.Equal(96f, restored[node.Id].Height);
        Assert.Equal(0.5f, restored[node.Id].SplitRatio, precision: 4);
    }

    [Fact]
    public void RoundTrip_PreservesTextNodeText()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var note = graph.AddNode(registry["meta.note"].Create());
        ((TextNode)note).Text = "line one\nline two";
        note.Height = 200f;

        var json = WorkflowSerializer.Serialize(graph);
        Assert.Contains("line two", json);
        Assert.Contains("\"Height\"", json);

        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());
        var rNote = Assert.IsType<TextNode>(restored[note.Id]);
        Assert.Equal("line one\nline two", rNote.Text);
        Assert.Equal(200f, rNote.Height);
    }

    [Fact]
    public void Deserialize_LegacyFileWithoutLayout_UsesDefaults()
    {
        const string json = """{ "Format": "bzter.workflow/1", "Nodes": [ { "Id": "n1", "Type": "value.int", "X": 10, "Y": 20 } ] }""";
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());
        var node = restored["n1"];
        Assert.Equal(200f, node.Width);
        Assert.Equal(96f, node.Height);
        Assert.Equal(0.5f, node.SplitRatio, precision: 4);
    }
}
