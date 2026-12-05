using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>A node that provides a constant value from its single "value" parameter.</summary>
public sealed class ValueNode : Node
{
    internal ValueNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var value = ctx.GetInput("value");
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = value });
    }
}

/// <summary>The type of a <see cref="ValueNode"/> for values of type <typeparamref name="T"/>.</summary>
public sealed class ValueNodeType<T> : NodeType
{
    private readonly string _name;

    public ValueNodeType(string id) : this(id, null) { }

    public ValueNodeType(string id, string? name = null) : base(id)
    {
        _name = name ?? $"Value ({TypeDisplay.Name(typeof(T))})";
    }

    public override string Name => _name;
    public override string Group => "Values";
    public override string? Description => "A constant value, set via the 'value' parameter or bound to a global input.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("value", typeof(T), default(T), ValueEditors.EditorFor(typeof(T)), "A constant value; wire a source, set it inline, or pin it to a global."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("value", typeof(T)),
    };

    public override Node Create() => new ValueNode(this);
}
