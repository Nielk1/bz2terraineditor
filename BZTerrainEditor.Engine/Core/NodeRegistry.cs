namespace BZTerrainEditor.Engine.Core;

/// <summary>The catalog of node types available to a workflow (id -> type).</summary>
public sealed class NodeRegistry
{
    private readonly Dictionary<string, NodeType> _types = new(StringComparer.Ordinal);

    public NodeRegistry() { }

    public NodeRegistry(IEnumerable<NodeType> types)
    {
        foreach (var type in types)
            Register(type);
    }

    public int Count => _types.Count;

    /// <summary>Registers a node type; throws when its id is already taken.</summary>
    public void Register(NodeType type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));
        if (!_types.TryAdd(type.Id, type))
            throw new ArgumentException($"A node type with id '{type.Id}' is already registered.", nameof(type));
    }

    /// <summary>Looks up a node type by id, throwing when unknown.</summary>
    public NodeType Get(string id)
        => _types.TryGetValue(id ?? throw new ArgumentNullException(nameof(id)), out var type)
            ? type
            : throw new UnknownNodeTypeException(id);

    public NodeType this[string id] => Get(id);

    public bool Contains(string id) => id is not null && _types.ContainsKey(id);

    public IEnumerable<NodeType> All => _types.Values;
}
