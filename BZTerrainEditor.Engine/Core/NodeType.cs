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

    /// <summary>Stable identifier used in workflow files and the registry (e.g. "battlezone.ter.import").</summary>
    public string Id { get; }

    /// <summary>Display name shown in the editor.</summary>
    public abstract string Name { get; }

    public virtual string? Description => null;

    /// <summary>
    /// The palette group this node type appears under (e.g. "Values"). Defaults to the
    /// capitalized family segment of the id ("color.split.rgb24" -> "Color"); node types whose
    /// display family differs from their id override it (e.g. "null.isnull" -> "Null Handling").
    /// </summary>
    public virtual string Group
    {
        get
        {
            var dot = Id.IndexOf('.', StringComparison.Ordinal);
            var family = dot > 0 ? Id[..dot] : "other";
            return family == "other" ? "Other" : char.ToUpperInvariant(family[0]) + family[1..];
        }
    }

    public virtual IReadOnlyList<PortSpec> Inputs { get; } = Array.Empty<PortSpec>();
    public virtual IReadOnlyList<PortSpec> Outputs { get; } = Array.Empty<PortSpec>();

    /// <summary>Creates a new, unconnected instance of this node.</summary>
    public abstract Node Create();
}
