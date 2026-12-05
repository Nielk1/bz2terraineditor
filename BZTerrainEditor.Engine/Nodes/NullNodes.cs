using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Whether an input of any type is null (or absent).</summary>
public sealed class IsNullNode : Node
{
    internal IsNullNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var isNull = !ctx.TryGetInput<object>("value", out _);
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["isNull"] = isNull });
    }
}

/// <summary>The type of an <see cref="IsNullNode"/>: value (Any) -> isNull (Bool).</summary>
[NodeExport]
public sealed class IsNullNodeType : NodeType
{
    public IsNullNodeType() : base("null.isnull") { }

    public override string Group => "Null Handling";

    public override string Name => "Is Null";
    public override string? Description => "Whether an input of any type is null.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        PortSpec.Any("value", "The value to test (any type)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("isNull", typeof(bool)),
    };

    public override Node Create() => new IsNullNode(this);
}

/// <summary>
/// The first non-null of two Any-typed inputs. The output carries whatever concrete type the chosen
/// input had, so it feeds any downstream port that type can satisfy (checked when the value is consumed).
/// </summary>
public sealed class CoalesceNode : Node
{
    internal CoalesceNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        object? value = ctx.TryGetInput<object>("value", out var first) ? first : null;
        if (value is null && ctx.TryGetInput<object>("fallback", out var fallback))
            value = fallback;
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = value });
    }
}

/// <summary>The type of a <see cref="CoalesceNode"/>: the first non-null of value/fallback (both Any).</summary>
[NodeExport]
public sealed class CoalesceNodeType : NodeType
{
    public CoalesceNodeType() : base("null.coalesce") { }

    public override string Group => "Null Handling";

    public override string Name => "Coalesce";
    public override string? Description => "The first non-null of two inputs; the runtime type flows through to the output.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        PortSpec.Any("value", "Preferred; used when it is not null."),
        PortSpec.Any("fallback", "Used when 'value' is null."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        PortSpec.Any("value", "The first non-null input (its type flows through)."),
    };

    public override Node Create() => new CoalesceNode(this);
}