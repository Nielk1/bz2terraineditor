using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Minimum and maximum of an array of comparable values (port of the old ExtentsValueNode).</summary>
public sealed class ExtentsNode<I, O> : Node where O : IComparable
{
    internal ExtentsNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var input = ctx.GetInput<I>("value");
        var outputs = new Dictionary<string, object?>(StringComparer.Ordinal);

        if (input is not Array array || array.Length == 0)
        {
            outputs["min"] = default(O);
            outputs["max"] = default(O);
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(outputs);
        }

        var enumerator = array.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            outputs["min"] = default(O);
            outputs["max"] = default(O);
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(outputs);
        }

        O min = (O)enumerator.Current;
        O max = min;
        while (enumerator.MoveNext())
        {
            var item = (O)enumerator.Current;
            if (item.CompareTo(min) < 0) min = item;
            if (item.CompareTo(max) > 0) max = item;
        }

        outputs["min"] = min;
        outputs["max"] = max;
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(outputs);
    }
}

/// <summary>The type of an <see cref="ExtentsNode{I,O}"/> for an <typeparamref name="I"/> array of <typeparamref name="O"/> elements.</summary>
public sealed class ExtentsNodeType<I, O> : NodeType where O : IComparable
{
    public ExtentsNodeType(string id) : base(id) { }

    public override string Name => $"Extents ({TypeDisplay.Name(typeof(O))})";
    public override string? Description => "Minimum and maximum of an array of comparable values.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("value", typeof(I)),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("min", typeof(O)),
        new PortSpec("max", typeof(O)),
    };

    public override Node Create() => new ExtentsNode<I, O>(this);
}
