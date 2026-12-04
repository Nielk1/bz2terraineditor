using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Minimum and maximum of an array of comparable values (port of the old ExtentsValueNode).</summary>
public sealed class ExtentsNode<I, O> : Node where O : IComparable
{
    internal ExtentsNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var outputs = new Dictionary<string, object?>(StringComparer.Ordinal);

        // A null (or absent) input is "no data", not an error: emit null min/max so the null
        // propagates downstream (e.g. a Coalesce node picks the branch that has data) instead of
        // aborting the whole run. This is what makes "height16 or height32, whichever the TER file
        // carries" pipelines work.
        if (!ctx.TryGetInput<I>("value", out var input) || input is not Array array || array.Length == 0)
        {
            outputs["min"] = null;
            outputs["max"] = null;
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

/// <summary>Creates <see cref="ExtentsNodeType{I,O}"/> variants for element types at run time.</summary>
public static class ExtentsNodeTypes
{
    /// <summary>Creates the Extents node type for a comparable element type, keeping the established id scheme ("extents." + short name).</summary>
    public static NodeType For(Type element)
    {
        if (element is null) throw new ArgumentNullException(nameof(element));
        if (element == typeof(Int8)) return new ExtentsNodeType<Int8[,], Int8>("extents.int8");
        if (element == typeof(Int16)) return new ExtentsNodeType<Int16[,], Int16>("extents.int16");
        if (element == typeof(Int32)) return new ExtentsNodeType<Int32[,], Int32>("extents.int32");
        if (element == typeof(UInt8)) return new ExtentsNodeType<UInt8[,], UInt8>("extents.uint8");
        if (element == typeof(UInt32)) return new ExtentsNodeType<UInt32[,], UInt32>("extents.uint32");
        if (element == typeof(UInt4)) return new ExtentsNodeType<UInt4[,], UInt4>("extents.uint4");
        if (element == typeof(float)) return new ExtentsNodeType<float[,], float>("extents.float32");
        if (element == typeof(double)) return new ExtentsNodeType<double[,], double>("extents.float64");
        throw new ArgumentException($"No Extents node for element type '{element.Name}'.", nameof(element));
    }
}
