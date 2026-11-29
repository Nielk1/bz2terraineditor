namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// The static description of a kind of node: its identity, ports and parameters.
/// Concrete node types declare their ports/parameters and create <see cref="Node"/> instances.
/// </summary>
public abstract class NodeType
{
    protected NodeType(string id)
    {
        Id = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException("Node type id must not be empty.", nameof(id)) : id;
    }

    /// <summary>Stable identifier used in workflow files and the registry (e.g. "ter.import").</summary>
    public string Id { get; }

    /// <summary>Display name shown in the editor.</summary>
    public abstract string Name { get; }

    public virtual string? Description => null;

    public virtual IReadOnlyList<PortSpec> Inputs { get; } = Array.Empty<PortSpec>();
    public virtual IReadOnlyList<PortSpec> Outputs { get; } = Array.Empty<PortSpec>();
    public virtual IReadOnlyList<ParameterSpec> Parameters { get; } = Array.Empty<ParameterSpec>();

    /// <summary>Creates a new, unconnected instance of this node.</summary>
    public abstract Node Create();
}
