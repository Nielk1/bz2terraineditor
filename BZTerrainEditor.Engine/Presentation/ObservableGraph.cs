using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using BZTerrainEditor.Engine.Core;

namespace BZTerrainEditor.Engine.Presentation;

/// <summary>
/// UI-facing mirror of an engine <see cref="Port"/>. Exposes the identity, data type and
/// owning node an editor needs to draw and bind a port without leaking WPF types into the engine.
/// </summary>
public sealed class ObservablePort : INotifyPropertyChanged
{
    public ObservablePort(Port port, ObservableNode node, int index)
    {
        Port = port ?? throw new ArgumentNullException(nameof(port));
        Node = node ?? throw new ArgumentNullException(nameof(node));
        Index = index;
    }

    /// <summary>The engine port this view wraps.</summary>
    public Port Port { get; }

    /// <summary>The node view this port belongs to.</summary>
    public ObservableNode Node { get; }

    /// <summary>Zero-based order of this port among its inputs/outputs (drives vertical layout).</summary>
    public int Index { get; }

    public string Name => Port.Name;
    public Type DataType => Port.DataType;
    public string FullName => Port.FullName;
    public bool IsInput => Port is InputPort;

    /// <summary>Whether the underlying port currently has a connection.</summary>
    public bool IsConnected => Port switch
    {
        InputPort input => input.IsConnected,
        OutputPort output => output.IsConnected,
        _ => false,
    };

    /// <summary>The input port behind this view (throws if it is an output).</summary>
    public InputPort AsInput() => Port as InputPort
        ?? throw new InvalidOperationException($"Port '{FullName}' is not an input port.");

    /// <summary>The output port behind this view (throws if it is an input).</summary>
    public OutputPort AsOutput() => Port as OutputPort
        ?? throw new InvalidOperationException($"Port '{FullName}' is not an output port.");

    public event PropertyChangedEventHandler? PropertyChanged;
    internal void RaiseChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

/// <summary>
/// UI-facing mirror of an engine <see cref="Node"/>: its title, editable position and the
/// observable collections of input/output ports an editor lays out and binds.
/// </summary>
public sealed class ObservableNode : INotifyPropertyChanged
{
    private double _x;
    private double _y;
    private bool _isSelected;
    private string? _title;

    public ObservableNode(Node node)
    {
        Node = node ?? throw new ArgumentNullException(nameof(node));
        _x = node.Position.X;
        _y = node.Position.Y;
        _title = node.Type.Name;
        node.StatusChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(StatusMessage));
        };

        foreach (var port in node.Inputs)
            Inputs.Add(new ObservablePort(port, this, Inputs.Count));
        foreach (var port in node.Outputs)
            Outputs.Add(new ObservablePort(port, this, Outputs.Count));
    }

    /// <summary>The engine node this view wraps.</summary>
    public Node Node { get; }

    public string Id => Node.Id;
    public string Description => Node.Type.Description ?? string.Empty;

    public ObservableCollection<ObservablePort> Inputs { get; } = new();
    public ObservableCollection<ObservablePort> Outputs { get; } = new();

    /// <summary>The view for a specific engine port on this node (throws if not found).</summary>
    public ObservablePort Port(Port enginePort)
    {
        if (enginePort is null) throw new ArgumentNullException(nameof(enginePort));
        var view = Inputs.Concat(Outputs).FirstOrDefault(p => ReferenceEquals(p.Port, enginePort));
        return view ?? throw new KeyNotFoundException($"Port '{enginePort.FullName}' not found on node '{Id}'.");
    }

    /// <summary>Left/top position in graph (canvas) space, kept in sync with <see cref="Node.Position"/>.</summary>
    public double X
    {
        get => _x;
        set
        {
            if (Math.Abs(_x - value) <= double.Epsilon) return;
            _x = value;
            Node.Position = new PointF((float)value, (float)_y);
            OnPropertyChanged(nameof(X));
        }
    }

    public double Y
    {
        get => _y;
        set
        {
            if (Math.Abs(_y - value) <= double.Epsilon) return;
            _y = value;
            Node.Position = new PointF((float)_x, (float)value);
            OnPropertyChanged(nameof(Y));
        }
    }

    /// <summary>Display title (defaults to the node type name; can be overridden by the user).</summary>
    public string Title
    {
        get => _title!;
        set
        {
            if (_title == value) return;
            _title = value;
            OnPropertyChanged(nameof(Title));
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            OnPropertyChanged(nameof(IsSelected));
        }
    }

    /// <summary>
    /// Editor node width in graph space (default 200), kept in sync with <see cref="Node.Width"/> and
    /// persisted in workflow files. A node can be widened beyond its default but not made narrower
    /// than it, so the default size acts as the minimum (enforced by the canvas grip).
    /// </summary>
    public double Width
    {
        get => Node.Width;
        set
        {
            if (Math.Abs(Node.Width - value) <= double.Epsilon) return;
            Node.Width = (float)value;
            OnPropertyChanged(nameof(Width));
        }
    }

    /// <summary>
    /// Editor node height in graph space (default 96), kept in sync with <see cref="Node.Height"/> and
    /// persisted in workflow files. Used by Text Notes, whose comment strip fills it; the canvas grip
    /// bounds it between its default (minimum) and a maximum.
    /// </summary>
    public double Height
    {
        get => Node.Height;
        set
        {
            if (Math.Abs(Node.Height - value) <= double.Epsilon) return;
            Node.Height = (float)value;
            OnPropertyChanged(nameof(Height));
        }
    }

    /// <summary>
    /// The share (0..1) of the node's label space given to the input (left) side — the position of the
    /// centre split bar; the output (right) side receives the remainder. 0.5 is an even split.
    /// Adjusting it rebalances the two halves without changing the node's total width.
    /// Kept in sync with <see cref="Node.SplitRatio"/> and persisted in workflow files.
    /// </summary>
    public double SplitRatio
    {
        get => Node.SplitRatio;
        set
        {
            double clamped = Math.Clamp(value, 0.0, 1.0);
            if (Math.Abs(Node.SplitRatio - clamped) <= double.Epsilon) return;
            Node.SplitRatio = (float)clamped;
            OnPropertyChanged(nameof(SplitRatio));
        }
    }

    /// <summary>The node's most recent run outcome (display only; <see cref="NodeStatus.None"/> until it has run).</summary>
    public NodeStatus Status => Node.Status;

    /// <summary>Detail for the run outcome (e.g. the error text on a failure); null when there is none.</summary>
    public string? StatusMessage => Node.StatusMessage;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

/// <summary>
/// UI-facing mirror of an engine <see cref="Connection"/>: the two <see cref="ObservablePort"/>
/// endpoints and their owning nodes, which an editor uses to draw the connector.
/// </summary>
public sealed class ObservableConnection : INotifyPropertyChanged
{
    private bool _isSelected;

    public ObservableConnection(Connection connection, ObservableGraph graph)
    {
        Connection = connection ?? throw new ArgumentNullException(nameof(connection));
        Source = graph.Node(connection.SourceNode).Port(connection.Source);
        Target = graph.Node(connection.TargetNode).Port(connection.Target);
    }

    /// <summary>The engine connection this view wraps.</summary>
    public Connection Connection { get; }

    /// <summary>The output port the data flows out of.</summary>
    public ObservablePort Source { get; }

    /// <summary>The input port the data flows into.</summary>
    public ObservablePort Target { get; }

    public ObservableNode SourceNode => Source.Node;
    public ObservableNode TargetNode => Target.Node;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            OnPropertyChanged(nameof(IsSelected));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

/// <summary>
/// UI-facing, observable mirror of an engine <see cref="Graph"/>. This is the single source of
/// truth an editor (or a CLI host) binds to: it projects the engine graph into observable
/// collections of <see cref="ObservableNode"/> and <see cref="ObservableConnection"/>, keeps
/// them in sync as the graph is edited, and owns the (single) selection state.
/// All edits mutate the underlying engine <see cref="Graph"/> and then resync the view.
/// </summary>
public sealed class ObservableGraph : INotifyPropertyChanged
{
    private string? _name;
    private readonly Dictionary<Node, ObservableNode> _nodes = new();
    private readonly Dictionary<Connection, ObservableConnection> _connections = new();
    private ObservableNode? _selectedNode;
    private ObservableConnection? _selectedConnection;

    public ObservableGraph(Graph graph)
    {
        Graph = graph ?? throw new ArgumentNullException(nameof(graph));
        _name = graph.Name;
        Rebuild();
    }

    /// <summary>The engine graph this view wraps (the authoritative data model).</summary>
    public Graph Graph { get; }

    public ObservableCollection<ObservableNode> Nodes { get; } = new();
    public ObservableCollection<ObservableConnection> Connections { get; } = new();

    /// <summary>The workflow's named global inputs (delegates to the engine graph).</summary>
    public IReadOnlyList<GlobalVariable> Globals => Graph.Globals;

    public string? Name
    {
        get => _name;
        set
        {
            _name = value;
            if (Graph.Name != value) Graph.Name = value;
            OnPropertyChanged(nameof(Name));
        }
    }

    public ObservableNode? SelectedNode
    {
        get => _selectedNode;
        set
        {
            if (ReferenceEquals(_selectedNode, value)) return;
            if (_selectedNode is { } previous) previous.IsSelected = false;
            _selectedNode = value;
            if (value is not null) value.IsSelected = true;
            OnPropertyChanged(nameof(SelectedNode));
        }
    }

    public ObservableConnection? SelectedConnection
    {
        get => _selectedConnection;
        set
        {
            if (ReferenceEquals(_selectedConnection, value)) return;
            if (_selectedConnection is { } previous) previous.IsSelected = false;
            _selectedConnection = value;
            if (value is not null) value.IsSelected = true;
            OnPropertyChanged(nameof(SelectedConnection));
        }
    }

    /// <summary>The view for an engine node (throws if the node is not in the graph).</summary>
    public ObservableNode Node(Node engineNode)
        => _nodes.TryGetValue(engineNode ?? throw new ArgumentNullException(nameof(engineNode)), out var view)
            ? view
            : throw new KeyNotFoundException($"No view for node '{engineNode.Id}'.");

    /// <summary>The view for the node with the given id.</summary>
    public ObservableNode this[string id] => Node(Graph[id]);

    public ObservableNode AddNode(NodeType type, double x, double y)
    {
        var node = (type ?? throw new ArgumentNullException(nameof(type))).Create();
        node.Position = new PointF((float)x, (float)y);
        Graph.AddNode(node);
        Rebuild();
        return _nodes[node];
    }

    public void RemoveNode(ObservableNode node)
    {
        if (node is null) throw new ArgumentNullException(nameof(node));
        if (ReferenceEquals(SelectedNode, node)) SelectedNode = null;
        foreach (var connection in Connections.Where(c => c.SourceNode == node || c.TargetNode == node).ToList())
            _selectedConnection = _selectedConnection == connection ? null : _selectedConnection;
        Graph.RemoveNode(node.Node);
        Rebuild();
    }

    public ObservableConnection Connect(ObservablePort source, ObservablePort target)
    {
        if (source is null) throw new ArgumentNullException(nameof(source));
        if (target is null) throw new ArgumentNullException(nameof(target));
        var connection = Graph.Connect(source.AsOutput(), target.AsInput());
        Rebuild();
        return _connections[connection];
    }

    public void Disconnect(ObservablePort target)
    {
        if (target is null) throw new ArgumentNullException(nameof(target));
        Graph.Disconnect(target.AsInput());
        Rebuild();
    }

    public void MoveNode(ObservableNode node, double x, double y)
    {
        if (node is null) throw new ArgumentNullException(nameof(node));
        node.X = x;
        node.Y = y;
    }

    /// <summary>Resynchronizes the observable collections with the current engine graph (idempotent).</summary>
    public void Rebuild()
    {
        // Remove views whose engine objects are no longer in the graph.
        foreach (var stale in _connections.Keys.Where(c => !Graph.Connections.Contains(c)).ToList())
        {
            if (ReferenceEquals(SelectedConnection, _connections[stale])) SelectedConnection = null;
            Connections.Remove(_connections[stale]);
            _connections.Remove(stale);
        }
        foreach (var stale in _nodes.Keys.Where(n => !Graph.Nodes.Contains(n)).ToList())
        {
            if (ReferenceEquals(SelectedNode, _nodes[stale])) SelectedNode = null;
            Nodes.Remove(_nodes[stale]);
            _nodes.Remove(stale);
        }

        // Add views for engine objects not yet projected.
        foreach (var node in Graph.Nodes)
        {
            if (_nodes.TryGetValue(node, out var view)) continue;
            view = new ObservableNode(node);
            _nodes[node] = view;
            Nodes.Add(view);
        }
        foreach (var connection in Graph.Connections)
        {
            if (_connections.TryGetValue(connection, out _)) continue;
            var view = new ObservableConnection(connection, this);
            _connections[connection] = view;
            Connections.Add(view);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

