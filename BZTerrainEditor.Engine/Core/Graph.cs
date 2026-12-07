namespace BZTerrainEditor.Engine.Core;

/// <summary>A set of nodes and typed connections between them (a workflow).</summary>
public sealed class Graph
{
    public string? Name { get; set; }
    public List<GlobalVariable> Globals { get; } = new();
    public List<Node> Nodes { get; } = new();
    public List<Connection> Connections { get; } = new();

    /// <summary>Looks up a node by id, throwing when absent.</summary>
    public Node this[string id]
        => Nodes.FirstOrDefault(n => string.Equals(n.Id, id, StringComparison.Ordinal))
           ?? throw new NodeNotFoundException(id);

    /// <summary>Adds a node, assigning it a unique id ("n1", "n2", ...) when it has none.</summary>
    public Node AddNode(Node node)
    {
        if (node is null) throw new ArgumentNullException(nameof(node));
        if (node.Graph is not null && !ReferenceEquals(node.Graph, this))
            node.Graph.RemoveNode(node);
        if (string.IsNullOrEmpty(node.Id))
            node.Id = NextFreeId();
        if (Nodes.Any(n => string.Equals(n.Id, node.Id, StringComparison.Ordinal)))
            throw new DuplicateNodeIdException(node.Id);
        Nodes.Add(node);
        node.Graph = this;
        return node;
    }

    private string NextFreeId()
    {
        for (int i = 1; ; i++)
        {
            var id = "n" + i;
            if (!Nodes.Any(n => string.Equals(n.Id, id, StringComparison.Ordinal)))
                return id;
        }
    }

    /// <summary>Removes a node and any connections touching it.</summary>
    public void RemoveNode(Node node)
    {
        if (node is null) throw new ArgumentNullException(nameof(node));
        foreach (var connection in Connections.Where(c => c.SourceNode == node || c.TargetNode == node).ToList())
        {
            RemoveConnectionInternal(connection);
            if (!ReferenceEquals(connection.TargetNode, node))
                InvalidateDownstream(connection.TargetNode);
        }
        Nodes.Remove(node);
        node.Graph = null;
    }

    /// <summary>
    /// Connects <paramref name="source"/> to <paramref name="target"/>.
    /// Rejects type mismatches and cycles; replaces any existing connection feeding the target.
    /// </summary>
    public Connection Connect(OutputPort source, InputPort target)
    {
        if (source is null) throw new ArgumentNullException(nameof(source));
        if (target is null) throw new ArgumentNullException(nameof(target));
        if (!PortTypesCompatible(source, target))
            throw new TypeMismatchException(source, target);

        var from = source.Owner;
        var to = target.Owner;
        if (from == to)
            throw new CycleException(from, to);
        if (CanReach(to, from))
            throw new CycleException(from, to);

        if (target.Upstream is { } previous)
        {
            previous.Downstream = null;
            target.Upstream = null;
            Connections.RemoveAll(c => c.Source == previous && c.Target == target);
        }

        var connection = new Connection(source, target);
        source.Downstream = target;
        target.Upstream = source;
        Connections.Add(connection);
        InvalidateDownstream(to);
        return connection;
    }

    /// <summary>Removes the connection feeding <paramref name="target"/>, if any.</summary>
    public void Disconnect(InputPort target)
    {
        if (target?.Upstream is { } upstream)
        {
            upstream.Downstream = null;
            target.Upstream = null;
            Connections.RemoveAll(c => c.Source == upstream && c.Target == target);
            InvalidateDownstream(target.Owner);
        }
    }

    /// <summary>
    /// Clears the run status of <paramref name="start"/> and of every node downstream of it: a
    /// structural change (or a changed value) means those nodes' last results no longer reflect the
    /// current graph, so they must not keep showing a stale colour.
    /// </summary>
    internal void InvalidateDownstream(Node start)
    {
        if (start is null) return;
        var seen = new HashSet<Node>();
        var queue = new Queue<Node>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!seen.Add(current)) continue;
            current.ClearState();
            foreach (var port in current.Outputs)
            {
                var next = (port as OutputPort)?.Downstream?.Owner;
                if (next is not null) queue.Enqueue(next);
            }
        }
    }

    private void RemoveConnectionInternal(Connection connection)
    {
        connection.Source.Downstream = null;
        connection.Target.Upstream = null;
        Connections.Remove(connection);
    }

    /// <summary>Whether <paramref name="to"/> is reachable from <paramref name="from"/> following data flow.</summary>
    internal static bool CanReach(Node from, Node to)
    {
        var seen = new HashSet<Node>();
        var queue = new Queue<Node>();
        queue.Enqueue(from);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!seen.Add(current)) continue;
            foreach (var port in current.Outputs)
            {
                var next = (port as OutputPort)?.Downstream?.Owner;
                if (next is null) continue;
                if (ReferenceEquals(next, to)) return true;
                if (seen.Add(next)) queue.Enqueue(next);
            }
        }
        return false;
    }

    /// <summary>
    /// Whether a value produced by <paramref name="source"/> can feed <paramref name="target"/>:
    /// identical types, or one side is Any (the concrete type is then checked when the value is
    /// consumed, at evaluation time). A scalar element type also matches an array of that element
    /// (and vice versa): a "To X" cast declares X but yields an X array when it is given one.
    /// </summary>
    internal static bool PortTypesCompatible(Port source, Port target)
    {
        if (source.IsAny || target.IsAny)
            return true;
        if (source.DataType == target.DataType)
            return true;
        return source.DataType == target.DataType.GetElementType()
            || target.DataType == source.DataType.GetElementType();
    }

    /// <summary>Validates the whole graph (connection types and acyclicity), throwing on the first problem.</summary>
    public void Validate()
    {
        foreach (var connection in Connections)
            if (!PortTypesCompatible(connection.Source, connection.Target))
                throw new TypeMismatchException(connection.Source, connection.Target);
        foreach (var node in Nodes)
            if (CanReach(node, node))
                throw new CycleException(node, node);
    }
}
