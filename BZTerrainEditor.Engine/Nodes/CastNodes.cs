using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>
/// Element-wise conversion between scalar element types (via <see cref="IConvertible"/>, so the
/// engine's <see cref="UInt4"/> works too). A value that does not fit the target type raises an
/// <see cref="OverflowException"/> (mapped to a <see cref="NodeConfigurationException"/> by the node).
/// A converter table (rather than a long typeof-switch) keeps this independent of compiler
/// switch-lowering quirks and makes adding element types a one-line change.
/// </summary>
internal static class CastConvert
{
    private static readonly Dictionary<Type, Func<IConvertible, object>> Converters = new()
    {
        [typeof(sbyte)] = c => c.ToSByte(null),
        [typeof(byte)] = c => c.ToByte(null),
        [typeof(short)] = c => c.ToInt16(null),
        [typeof(int)] = c => c.ToInt32(null),
        [typeof(uint)] = c => c.ToUInt32(null),
        [typeof(float)] = c => c.ToSingle(null),
        [typeof(double)] = c => c.ToDouble(null),
        [typeof(UInt4)] = c => new UInt4((byte)c.ToByte(null)),
    };

    /// <summary>True when the engine table has a converter for the target element type.</summary>
    public static bool Supports(Type to) => Converters.ContainsKey(to);

    /// <summary>
    /// Converts via the engine table when <paramref name="to"/> is one of the table's element types
    /// (this is how <see cref="UInt4"/> — a custom struct the BCL's <c>Convert.ChangeType</c> cannot
    /// target — stays reachable); reports false otherwise so the caller can fall back.
    /// </summary>
    public static bool TryElement(IConvertible value, Type to, out object result)
    {
        if (Converters.TryGetValue(to, out var convert))
        {
            result = convert(value);
            return true;
        }
        result = default!;
        return false;
    }

    public static object Element(object value, Type to)
    {
        if (to.IsInstanceOfType(value)) return value;
        if (value is not IConvertible convertible)
            throw new InvalidCastException($"Cannot cast {value.GetType().Name} to {to.Name}.");
        if (TryElement(convertible, to, out var result))
            return result;
        // Not an engine element type: the BCL can still convert between its own standard types.
        return Convert.ChangeType(value, to, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Casts every element of an array (any rank) to <paramref name="to"/> into a new array of the same shape.</summary>
    public static global::System.Array CastArray(global::System.Array source, Type to)
    {
        int rank = source.Rank;
        var lengths = new int[rank];
        for (int d = 0; d < rank; d++)
            lengths[d] = source.GetLength(d);
        var target = global::System.Array.CreateInstance(to, lengths);
        var sourceEnumerator = source.GetEnumerator();
        var index = new int[rank];
        try
        {
            for (int n = 0; n < source.Length; n++)
            {
                sourceEnumerator.MoveNext();
                if (sourceEnumerator.Current is object element)
                    target.SetValue(Element(element, to), index);

                // Advance the row-major multi-dimensional index (the enumeration order).
                for (int d = rank - 1; d >= 0; d--)
                {
                    if (++index[d] < lengths[d]) break;
                    index[d] = 0;
                }
            }
        }
        finally
        {
            (sourceEnumerator as IDisposable)?.Dispose();
        }
        return target;
    }
}

/// <summary>
/// Converts a value to this node's target type: a scalar of any convertible type, or an array
/// (of any rank) of scalars, element-wise, preserving shape. Null (or an absent value) passes
/// through as null, and the node reports it as nulled. A value that cannot be converted, or that
/// does not fit the target type, faults the node red with a message naming both types.
/// </summary>
public sealed class CastNode : Node
{
    private readonly Type _to;

    internal CastNode(NodeType type, Type to) : base(type)
    {
        _to = to;
    }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (!ctx.TryGetInput<object>("value", out var value) || value is null)
            return NullValue(); // no data -> null output, the node reports nulled

        object converted;
        try
        {
            converted = value is System.Array array
                ? CastConvert.CastArray(array, _to)
                : CastConvert.Element(value, _to);
        }
        catch (Exception ex) when (ex is OverflowException or ArgumentOutOfRangeException or InvalidCastException or FormatException)
        {
            throw new InvalidOperationException(
                $"Cannot convert {TypeDisplay.Name(value.GetType())} to {TypeDisplay.Name(_to)}: {ex.Message}", ex);
        }
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = converted });
    }

    private static ValueTask<IReadOnlyDictionary<string, object?>> NullValue()
        => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = null });
}

/// <summary>The type of a <see cref="CastNode"/>: value (Any) -> value (To). The output declares the
/// target type; when the input was an array, the output carries an array of the same shape.</summary>
public sealed class CastNodeType : NodeType
{
    private readonly Type _to;

    public CastNodeType(string id, Type to) : base(id)
    {
        _to = to ?? throw new ArgumentNullException(nameof(to));
    }

    public override string Name => $"To {TypeDisplay.Name(_to)}";
    public override string? Description =>
        $"Converts a value to {TypeDisplay.Name(_to)}: a scalar of any convertible type, or an array of scalars (any rank), element-wise, preserving shape.";

    public override IReadOnlyList<PortSpec> Inputs => new[]
    {
        PortSpec.Any("value", $"Any convertible scalar, or an array of scalars (any rank)."),
    };

    public override IReadOnlyList<PortSpec> Outputs => new[]
    {
        new PortSpec("value", _to, $"The value as {TypeDisplay.Name(_to)} (an array of the same shape if the input was an array)."),
    };

    public override Node Create() => new CastNode(this, _to);
}

/// <summary>Creates the "To X" cast node type for a target element type, keeping the established id scheme ("cast." + short name).</summary>
public static class CastNodeTypes
{
    /// <summary>Creates the cast node type for a target element type.</summary>
    public static NodeType For(Type to)
    {
        if (to is null) throw new ArgumentNullException(nameof(to));
        return new CastNodeType($"cast.{TypeDisplay.Name(to).ToLowerInvariant()}", to);
    }
}

