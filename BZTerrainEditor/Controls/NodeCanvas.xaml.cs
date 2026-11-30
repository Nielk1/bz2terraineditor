using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Presentation;

namespace BZTerrainEditor.Controls;

/// <summary>
/// A self-contained, dependency-free node editor surface: renders an <see cref="ObservableGraph"/>
/// (nodes + typed connections) with pan, zoom, node dragging and drag-to-connect. This is the
/// drop-in replacement for NodeNetwork's <c>NetworkView</c> and is driven entirely by the engine's
/// observable model, so it can render any workflow.
/// </summary>
public partial class NodeCanvas : UserControl
{
    // --- node geometry (kept deterministic so connection anchors line up with the rendered pins) ---
    private const double MinNodeWidth = 200;  // a node's default size is its minimum (it can only widen)
    private const double GripWidth = 8;       // width of the right-edge resize handle
    private const double PinColumnWidth = 16; // column holding a pin; its centre is the connection anchor
    private const double HeaderHeight = 30;
    private const double RowHeight = 24;
    private const double PinDiameter = 12;
    private const double PinHitDiameter = 28; // generous invisible hit target (easier to grab than the 12px pin)

    private static readonly Brush NormalBrush = new SolidColorBrush(Color.FromRgb(0x3A, 0x3A, 0x3E));
    private static readonly Brush SelectedBrush = new SolidColorBrush(Color.FromRgb(0x2F, 0xA0, 0xFF));
    private static readonly Brush NodeBackground = new SolidColorBrush(Color.FromRgb(0x2D, 0x2D, 0x30));
    private static readonly Brush HeaderBrush = new SolidColorBrush(Color.FromRgb(0x90, 0xC8, 0xFF));
    private static readonly Brush InputPinBrush = new SolidColorBrush(Color.FromRgb(0x3E, 0xB0, 0x6E));
    private static readonly Brush OutputPinBrush = new SolidColorBrush(Color.FromRgb(0xE0, 0x9A, 0x30));
    private static readonly Brush ConnectionBrush = new SolidColorBrush(Color.FromRgb(0x8A, 0x8A, 0x92));
    private static readonly Brush ConnectPreviewBrush = new SolidColorBrush(Color.FromRgb(0x40, 0xC0, 0x40));

    private ObservableGraph? _graph;
    private readonly Dictionary<ObservableNode, Border> _nodeVisuals = new();
    private readonly Dictionary<ObservableConnection, Path> _connectionVisuals = new();

    // pan state
    private bool _isPanning;
    private Point _panStart;
    private double _panStartX, _panStartY;

    // node drag state
    private bool _isDraggingNode;
    private ObservableNode? _dragNode;
    private Point _dragStartCanvas;
    private double _dragStartNodeX, _dragStartNodeY;

    // connect state
    private bool _isConnecting;
    private Ellipse? _connectPin;
    private ObservablePort? _connectSource;
    private Path? _connectPreview;

    public NodeCanvas()
    {
        InitializeComponent();
    }

    /// <summary>The workflow to render. Setting it rebinds all visuals and change subscriptions.</summary>
    public static readonly DependencyProperty GraphProperty =
        DependencyProperty.Register(
            nameof(Graph), typeof(ObservableGraph), typeof(NodeCanvas),
            new PropertyMetadata(null, OnGraphChanged));

    public ObservableGraph? Graph
    {
        get => (ObservableGraph?)GetValue(GraphProperty);
        set => SetValue(GraphProperty, value);
    }

    private static void OnGraphChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var canvas = (NodeCanvas)d;
        if (e.OldValue is ObservableGraph old)
        {
            old.Nodes.CollectionChanged -= canvas.OnNodesChanged;
            old.Connections.CollectionChanged -= canvas.OnConnectionsChanged;
        }
        canvas._graph = e.NewValue as ObservableGraph;
        if (canvas._graph is not null)
        {
            canvas._graph.Nodes.CollectionChanged += canvas.OnNodesChanged;
            canvas._graph.Connections.CollectionChanged += canvas.OnConnectionsChanged;
        }
        canvas.ClearVisuals();
        if (canvas._graph is not null)
        {
            foreach (var node in canvas._graph.Nodes) canvas.AddNodeVisual(node);
            foreach (var connection in canvas._graph.Connections) canvas.AddConnectionVisual(connection);
        }
    }

    private void OnNodesChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                foreach (ObservableNode node in e.NewItems!) AddNodeVisual(node);
                break;
            case NotifyCollectionChangedAction.Remove:
                foreach (ObservableNode node in e.OldItems!) RemoveNodeVisual(node);
                break;
            case NotifyCollectionChangedAction.Replace:
                if (e.OldItems is not null) foreach (ObservableNode node in e.OldItems) RemoveNodeVisual(node);
                if (e.NewItems is not null) foreach (ObservableNode node in e.NewItems) AddNodeVisual(node);
                break;
            case NotifyCollectionChangedAction.Reset:
                ClearNodeVisuals();
                if (_graph is not null) foreach (var node in _graph.Nodes) AddNodeVisual(node);
                break;
        }
        RefreshConnections();
    }

    private void OnConnectionsChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                foreach (ObservableConnection connection in e.NewItems!) AddConnectionVisual(connection);
                break;
            case NotifyCollectionChangedAction.Remove:
                foreach (ObservableConnection connection in e.OldItems!) RemoveConnectionVisual(connection);
                break;
            case NotifyCollectionChangedAction.Reset:
                ClearConnectionVisuals();
                if (_graph is not null) foreach (var connection in _graph.Connections) AddConnectionVisual(connection);
                break;
        }
    }

    private void ClearVisuals()
    {
        ClearNodeVisuals();
        ClearConnectionVisuals();
    }

    private void ClearNodeVisuals()
    {
        foreach (var node in _nodeVisuals.Keys) RemoveNodeVisual(node);
        nodesLayer.Children.Clear();
    }

    private void ClearConnectionVisuals()
    {
        foreach (var connection in _connectionVisuals.Keys) RemoveConnectionVisual(connection);
        connectionsLayer.Children.Clear();
    }

    private void RemoveNodeVisual(ObservableNode node)
    {
        if (!_nodeVisuals.TryGetValue(node, out var border)) return;
        node.PropertyChanged -= OnNodePropertyChanged;
        nodesLayer.Children.Remove(border);
        _nodeVisuals.Remove(node);
    }

    private void RemoveConnectionVisual(ObservableConnection connection)
    {
        if (!_connectionVisuals.TryGetValue(connection, out var path)) return;
        connectionsLayer.Children.Remove(path);
        _connectionVisuals.Remove(connection);
    }

    /// <summary>Canvas-space center of a port, matching where its pin is drawn.</summary>
    private static Point Anchor(ObservablePort port)
    {
        var node = port.Node;
        double y = node.Y + HeaderHeight + port.Index * RowHeight + RowHeight / 2.0;
        double x = port.IsInput
            ? node.X + PinColumnWidth / 2.0
            : node.X + node.Width - GripWidth - PinColumnWidth / 2.0;
        return new Point(x, y);
    }

    /// <summary>Converts a point in the (untransformed) clip grid space to world/canvas space.</summary>
    private Point ToCanvas(Point p) =>
        new Point((p.X - translate.X) / scale.ScaleX, (p.Y - translate.Y) / scale.ScaleY);

    /// <summary>Resets pan/zoom to the default (scale 1, offset 0).</summary>
    public void ResetView()
    {
        scale.ScaleX = scale.ScaleY = 1;
        scale.CenterX = scale.CenterY = 0;
        translate.X = translate.Y = 0;
        RefreshConnections();
    }

    private Border AddNodeVisual(ObservableNode node)
    {
        var border = BuildNodeBorder(node);
        border.Tag = node;
        border.MouseLeftButtonDown += OnNodeMouseLeftButtonDown;
        border.MouseMove += OnNodeMouseMove;
        border.MouseLeftButtonUp += OnNodeMouseLeftButtonUp;
        Canvas.SetLeft(border, node.X);
        Canvas.SetTop(border, node.Y);
        node.PropertyChanged += OnNodePropertyChanged;
        _nodeVisuals[node] = border;
        nodesLayer.Children.Add(border);
        return border;
    }

    private Border BuildNodeBorder(ObservableNode node)
    {
        int maxRows = Math.Max(node.Inputs.Count, node.Outputs.Count);
        int portRows = Math.Max(1, maxRows);

        // Content: fixed pin columns hug the left/right edges while the two star columns hold the
        // labels and absorb width changes. Because the pins live in edge columns, widening (or
        // narrowing) the node automatically re-hugs them to the edges — no manual re-positioning.
        var content = new Grid();
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(PinColumnWidth) });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(PinColumnWidth) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(HeaderHeight) });
        for (int i = 0; i < portRows; i++)
            content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(RowHeight) });

        var header = new TextBlock
        {
            Text = node.Title,
            Foreground = HeaderBrush,
            FontWeight = FontWeights.Bold,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 10, 0),
            ToolTip = node.Title
        };
        Grid.SetColumn(header, 0);
        Grid.SetColumnSpan(header, 4);
        content.Children.Add(header);

        foreach (var port in node.Inputs)
        {
            int row = 1 + port.Index;
            var pin = BuildPinPanel(port, InputPinBrush);
            Grid.SetRow(pin, row);
            Grid.SetColumn(pin, 0);
            content.Children.Add(pin);

            var label = BuildPortLabel(port, HorizontalAlignment.Left, new Thickness(8, 0, 0, 0));
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 1);
            content.Children.Add(label);
        }

        foreach (var port in node.Outputs)
        {
            int row = 1 + port.Index;
            var label = BuildPortLabel(port, HorizontalAlignment.Right, new Thickness(0, 0, 8, 0));
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 2);
            content.Children.Add(label);

            var pin = BuildPinPanel(port, OutputPinBrush);
            Grid.SetRow(pin, row);
            Grid.SetColumn(pin, 3);
            content.Children.Add(pin);
        }

        // Outer: the content plus a thin right-edge resize grip.
        var outer = new Grid();
        outer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        outer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(GripWidth) });

        Grid.SetColumn(content, 0);
        outer.Children.Add(content);

        var grip = new Thumb
        {
            Width = GripWidth,
            Cursor = Cursors.SizeWE,
            Tag = node,
            ToolTip = "Drag to resize width",
            Opacity = 0.2,
        };
        grip.DragDelta += OnResizeGripDragDelta;
        Grid.SetColumn(grip, 1);
        outer.Children.Add(grip);

        return new Border
        {
            Width = node.Width,
            Background = NodeBackground,
            BorderBrush = NormalBrush,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Child = outer,
            Cursor = Cursors.Hand
        };
    }

    private Canvas BuildPinPanel(ObservablePort port, Brush brush)
    {
        // A generous invisible hit target (easy to grab) with the visible pin centred on top.
        // The hit ellipse carries the mouse interactions; the visible pin does not intercept hit-testing.
        var content = new Canvas { Width = PinHitDiameter, Height = PinHitDiameter };

        var hit = new Ellipse
        {
            Width = PinHitDiameter,
            Height = PinHitDiameter,
            Fill = new SolidColorBrush(Colors.Transparent),
            Tag = port,
            Cursor = Cursors.Hand
        };
        hit.MouseLeftButtonDown += OnPinMouseDown;
        hit.MouseMove += OnPinMouseMove;
        hit.MouseLeftButtonUp += OnPinMouseUp;
        content.Children.Add(hit);

        var pin = new Ellipse
        {
            Width = PinDiameter,
            Height = PinDiameter,
            Fill = brush,
            Stroke = Brushes.Black,
            StrokeThickness = 1,
            IsHitTestVisible = false
        };
        Canvas.SetLeft(pin, (PinHitDiameter - PinDiameter) / 2.0);
        Canvas.SetTop(pin, (PinHitDiameter - PinDiameter) / 2.0);
        content.Children.Add(pin);

        content.HorizontalAlignment = HorizontalAlignment.Center;
        content.VerticalAlignment = VerticalAlignment.Center;
        return content;
    }

    private static FrameworkElement BuildPortLabel(ObservablePort port, HorizontalAlignment alignment, Thickness margin)
    {
        var muted = new SolidColorBrush(Color.FromRgb(0x8A, 0x8A, 0x92));
        var tip = $"{port.Name} : {TypeDisplay.Name(port.DataType)}";
        var name = new TextBlock
        {
            Text = port.Name,
            Foreground = Brushes.White,
            MaxWidth = 140,
            TextTrimming = TextTrimming.CharacterEllipsis,
            ToolTip = tip
        };
        var type = new TextBlock
        {
            Text = TypeDisplay.Name(port.DataType),
            Foreground = muted,
            FontSize = 10,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(6, 0, 0, 0),
            ToolTip = tip
        };
        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = alignment,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = margin,
            Children = { name, type }
        };
    }

    private Path AddConnectionVisual(ObservableConnection connection)
    {
        var path = new Path
        {
            Stroke = ConnectionBrush,
            StrokeThickness = 2,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Tag = connection
        };
        path.MouseLeftButtonDown += OnConnectionMouseDown;
        UpdateConnectionPath(path, connection);
        _connectionVisuals[connection] = path;
        connectionsLayer.Children.Add(path);
        return path;
    }

    private static void UpdateConnectionPath(Path path, ObservableConnection connection)
    {
        var s = Anchor(connection.Source);
        var t = Anchor(connection.Target);
        var dx = Math.Max(40, Math.Abs(t.X - s.X) * 0.5);
        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            ctx.BeginFigure(s, isFilled: false, isClosed: false);
            ctx.BezierTo(new Point(s.X + dx, s.Y), new Point(t.X - dx, t.Y), t, isStroked: true, isSmoothJoin: false);
        }
        geo.Freeze();
        path.Data = geo;
    }

    private void RefreshConnections()
    {
        foreach (var kv in _connectionVisuals)
            UpdateConnectionPath(kv.Value, kv.Key);
    }

    private void OnNodePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not ObservableNode node || !_nodeVisuals.TryGetValue(node, out var border)) return;
        if (e.PropertyName is nameof(ObservableNode.X) or nameof(ObservableNode.Y))
        {
            Canvas.SetLeft(border, node.X);
            Canvas.SetTop(border, node.Y);
            RefreshConnections();
        }
        else if (e.PropertyName == nameof(ObservableNode.IsSelected))
        {
            border.BorderBrush = node.IsSelected ? SelectedBrush : NormalBrush;
            border.BorderThickness = new Thickness(node.IsSelected ? 2 : 1);
        }
        else if (e.PropertyName == nameof(ObservableNode.Width))
        {
            border.Width = node.Width;
            RefreshConnections();
        }
    }

    // ---------- pan & zoom ----------

    private void OnMouseWheel(object sender, MouseWheelEventArgs e)
    {
        double factor = e.Delta > 0 ? 1.1 : 1.0 / 1.1;
        double newScale = Math.Clamp(scale.ScaleX * factor, 0.1, 4.0);
        double actual = newScale / scale.ScaleX;
        var mouse = e.GetPosition(clip);
        translate.X = mouse.X - (mouse.X - translate.X) * actual;
        translate.Y = mouse.Y - (mouse.Y - translate.Y) * actual;
        scale.ScaleX = scale.ScaleY = newScale;
        scale.CenterX = scale.CenterY = 0;
        RefreshConnections();
    }

    private void OnBackgroundMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (_graph is not null) _graph.SelectedNode = null;
        _isPanning = true;
        _panStart = e.GetPosition(clip);
        _panStartX = translate.X;
        _panStartY = translate.Y;
        clip.CaptureMouse();
    }

    private void OnBackgroundMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isPanning) return;
        var p = e.GetPosition(clip);
        translate.X = _panStartX + (p.X - _panStart.X);
        translate.Y = _panStartY + (p.Y - _panStart.Y);
        RefreshConnections();
    }

    private void OnBackgroundMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isPanning) return;
        _isPanning = false;
        try { clip.ReleaseMouseCapture(); } catch { /* ignore */ }
    }

    // ---------- node dragging ----------

    private void OnNodeMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Border border || border.Tag is not ObservableNode node) return;
        if (IsResizeGrip(e.OriginalSource)) return;   // pressing the grip resizes; don't move the node
        e.Handled = true;
        if (_graph is not null) _graph.SelectedNode = node;
        _isDraggingNode = true;
        _dragNode = node;
        _dragStartCanvas = ToCanvas(e.GetPosition(clip));
        _dragStartNodeX = node.X;
        _dragStartNodeY = node.Y;
        border.CaptureMouse();
    }

    private void OnNodeMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDraggingNode || _dragNode is null || sender is not Border) return;
        var c = ToCanvas(e.GetPosition(clip));
        _dragNode.X = _dragStartNodeX + (c.X - _dragStartCanvas.X);
        _dragNode.Y = _dragStartNodeY + (c.Y - _dragStartCanvas.Y);
    }

    private void OnNodeMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border)
        {
            try { border.ReleaseMouseCapture(); } catch { /* ignore */ }
        }
        _isDraggingNode = false;
        _dragNode = null;
        e.Handled = true;
    }

    // ---------- node resizing ----------

    /// <summary>Widens/narrows a node via its right-edge grip, floored at its default (minimum) width.</summary>
    private void OnResizeGripDragDelta(object sender, DragDeltaEventArgs e)
    {
        if (sender is not Thumb grip || grip.Tag is not ObservableNode node) return;
        double delta = e.HorizontalChange / scale.ScaleX;
        node.Width = Math.Max(MinNodeWidth, node.Width + delta);
    }

    /// <summary>True when the mouse press started on a node's resize grip (so a move is not also started).</summary>
    private static bool IsResizeGrip(object? source)
    {
        var el = source as DependencyObject;
        while (el is not null)
        {
            if (el is Thumb thumb && thumb.Tag is ObservableNode) return true;
            el = VisualTreeHelper.GetParent(el);
        }
        return false;
    }

    // ---------- drag to connect ----------

    private void OnPinMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Ellipse pin || pin.Tag is not ObservablePort port) return;
        e.Handled = true;
        if (port.IsInput)
        {
            if (_graph is not null) _graph.SelectedNode = port.Node;
            return;
        }
        _isConnecting = true;
        _connectPin = pin;
        _connectSource = port;
        _connectPreview = new Path
        {
            Stroke = ConnectPreviewBrush,
            StrokeThickness = 2,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            IsHitTestVisible = false
        };
        connectionsLayer.Children.Add(_connectPreview);
        pin.CaptureMouse();
        UpdateConnectPreview(e.GetPosition(clip));
    }

    private void OnPinMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isConnecting || sender is not Ellipse pin || !ReferenceEquals(pin, _connectPin)) return;
        UpdateConnectPreview(e.GetPosition(clip));
    }

    private void OnPinMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isConnecting || sender is not Ellipse pin || !ReferenceEquals(pin, _connectPin)) return;
        try { pin.ReleaseMouseCapture(); } catch { /* ignore */ }

        var target = FindInputPortNear(ToCanvas(e.GetPosition(clip)));
        if (target is not null && _connectSource is not null && _graph is not null)
        {
            try
            {
                _graph.Connect(_connectSource, target);
            }
            catch
            {
                // Type mismatch or cycle: the engine rejected it; the preview is simply discarded.
            }
        }
        _isConnecting = false;
        if (_connectPreview is not null) connectionsLayer.Children.Remove(_connectPreview);
        _connectPreview = null;
        _connectPin = null;
        _connectSource = null;
    }

    private void UpdateConnectPreview(Point clipPoint)
    {
        if (_connectPreview is null || _connectSource is null) return;
        var s = Anchor(_connectSource);
        var t = ToCanvas(clipPoint);
        var dx = Math.Max(40, Math.Abs(t.X - s.X) * 0.5);
        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            ctx.BeginFigure(s, isFilled: false, isClosed: false);
            ctx.BezierTo(new Point(s.X + dx, s.Y), new Point(t.X - dx, t.Y), t, isStroked: true, isSmoothJoin: false);
        }
        geo.Freeze();
        _connectPreview.Data = geo;
    }

    private ObservablePort? FindInputPortNear(Point canvasPoint)
    {
        if (_graph is null) return null;
        ObservablePort? best = null;
        double bestDistance = double.MaxValue;
        foreach (var node in _graph.Nodes)
        {
            foreach (var port in node.Inputs)
            {
                var a = Anchor(port);
                double distance = (a.X - canvasPoint.X) * (a.X - canvasPoint.X)
                                + (a.Y - canvasPoint.Y) * (a.Y - canvasPoint.Y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = port;
                }
            }
        }
        const double hitRadius = 14;
        return bestDistance <= hitRadius * hitRadius ? best : null;
    }

    // ---------- connection selection ----------

    private void OnConnectionMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Path path || path.Tag is not ObservableConnection connection || _graph is null) return;
        e.Handled = true;
        _graph.SelectedConnection = connection;
        _graph.SelectedNode = null;
    }
}



