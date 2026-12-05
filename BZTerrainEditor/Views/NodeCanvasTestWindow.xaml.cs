using System.Windows;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Presentation;

namespace BZTerrainEditor.Views;

/// <summary>
/// A standalone window that renders a sample engine workflow in the new <c>NodeCanvas</c>.
/// Used to verify pan/zoom/drag/drag-to-connect against the real engine before rewiring MainWindow.
/// </summary>
public partial class NodeCanvasTestWindow : Window
{
    private readonly NodeRegistry _registry = StandardNodes.Create();
    private readonly Graph _graph = new();
    private readonly ObservableGraph _observable;
    private int _spawnCounter;

    public NodeCanvasTestWindow()
    {
        InitializeComponent();
        BuildSampleGraph();
        _observable = new ObservableGraph(_graph);
        canvas.Graph = _observable;
    }

    private void BuildSampleGraph()
    {
        var import = _graph.AddNode(_registry["battlezone.ter.import"].Create());
        import.Position = new System.Drawing.PointF(40, 60);

        var extents = _graph.AddNode(_registry["extents.float32"].Create());
        extents.Position = new System.Drawing.PointF(430, 60);

        var value = _graph.AddNode(_registry["value.float"].Create());
        value.Position = new System.Drawing.PointF(430, 300);
        value.SetValue("value", 123.45f);

        // import.height32 (float[,]) -> extents.value (float[,])
        _graph.Connect(import.Output<float[,]>("height32"), extents.Input<float[,]>("value"));
    }

    private void OnAddImport(object sender, RoutedEventArgs e) => Spawn("battlezone.ter.import");
    private void OnAddValue(object sender, RoutedEventArgs e) => Spawn("value.float");
    private void OnAddExtents(object sender, RoutedEventArgs e) => Spawn("extents.float32");

    private void Spawn(string typeId)
    {
        double x = 60 + (_spawnCounter * 48) % 360;
        double y = 60 + (_spawnCounter * 48) % 360;
        _spawnCounter++;
        _observable.AddNode(_registry[typeId], x, y);
    }

    private void OnApplyPath(object sender, RoutedEventArgs e)
    {
        var path = pathBox.Text;
        foreach (var node in _graph.Nodes)
        {
            if (node.Type.Id == "battlezone.ter.import")
                node.SetValue("path", path);
        }
    }

    private void OnResetView(object sender, RoutedEventArgs e) => canvas.ResetView();
}
