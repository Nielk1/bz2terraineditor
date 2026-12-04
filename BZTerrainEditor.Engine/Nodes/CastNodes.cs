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

    public static object Element(object value, Type to)
    {
        if (to.IsInstanceOfType(value)) return value;
        if (value is not IConvertible convertible)
            throw new InvalidCastException($"Cannot cast {value.GetType().Name} to {to.Name}.");
        if (!Converters.TryGetValue(to, out var convert))
            throw new InvalidCastException($"No cast to {to.Name}.");
        return convert(convertible);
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
/// Casts a value from one scalar element type to another: a scalar, or an array (of any rank)
/// of scalars, element-wise, preserving shape. Null passes through as null.
/// </summary>
public sealed class CastNode : Node
{
    private readonly Type _from;
    private readonly Type _to;

    internal CastNode(NodeType type, Type from, Type to) : base(type)
    {
        _from = from;
        _to = to;
    }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (!ctx.TryGetInput<object>("value", out var value) || value is null)
            return NullValue(); // no data -> null output, never abort the run

        object converted = value switch
        {
            Array array => CastArray(array),
            _ => CastScalar(value),
        };
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = converted });
    }

    private object CastScalar(object value)
    {
        if (value.GetType() != _from)
            throw new NodeConfigurationException(this,
                $"'value' must be a {TypeDisplay.Name(_from)} scalar (got {TypeDisplay.Name(value.GetType())}).");
        return Convert(value, $"a {TypeDisplay.Name(_from)} scalar");
    }

    private object CastArray(global::System.Array array)
    {
        if (array.GetType().GetElementType() != _from)
            throw new NodeConfigurationException(this,
                $"'value' must be a {TypeDisplay.Name(_from)} array (got {TypeDisplay.Name(array.GetType())}).");
        return Convert(array, $"a {TypeDisplay.Name(_from)} array");
    }

    private object Convert(object value, string what)
    {
        try
        {
            return value is System.Array array
                ? CastConvert.CastArray(array, _to)
                : CastConvert.Element(value, _to);
        }
        catch (OverflowException)
        {
            throw new NodeConfigurationException(this, $"A value in {what} does not fit in {TypeDisplay.Name(_to)}.");
        }
        catch (ArgumentOutOfRangeException)
        {
            throw new NodeConfigurationException(this, $"A value in {what} does not fit in {TypeDisplay.Name(_to)}.");
        }
    }

    private static ValueTask<IReadOnlyDictionary<string, object?>> NullValue()
        => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = null });
}

/// <summary>The type of a <see cref="CastNode"/>: value (From) -> value (To), scalar or array of any rank.</summary>
public sealed class CastNodeType : NodeType
{
    private readonly Type _from;
    private readonly Type _to;

    public CastNodeType(string id, Type from, Type to) : base(id)
    {
        _from = from;
        _to = to;
    }

    public override string Name => $"Cast ({TypeDisplay.Name(_from)} to {TypeDisplay.Name(_to)})";
    public override string? Description =>
        $"Casts a {TypeDisplay.Name(_from)} value (a scalar, or an array of any rank) to {TypeDisplay.Name(_to)}, element-wise, preserving shape.";

    public override IReadOnlyList<PortSpec> Inputs => new[]
    {
        PortSpec.Any("value", $"A {TypeDisplay.Name(_from)} scalar or {TypeDisplay.Name(_from)} array (any rank)."),
    };

    public override IReadOnlyList<PortSpec> Outputs => new[]
    {
        PortSpec.Any("value", $"The value cast to {TypeDisplay.Name(_to)} (same shape as the input)."),
    };

    public override Node Create() => new CastNode(this, _from, _to);
}

/// <summary>Creates <see cref="CastNodeType"/> variants for element-type pairs, keeping the established id scheme ("cast." + short names).</summary>
public static class CastNodeTypes
{
    /// <summary>Creates the cast node type for an (from, to) pair of scalar element types.</summary>
    public static NodeType For(Type from, Type to)
    {
        if (from is null) throw new ArgumentNullException(nameof(from));
        if (to is null) throw new ArgumentNullException(nameof(to));
        if (from == to) throw new ArgumentException("Source and target element types must differ.", nameof(to));
        return new CastNodeType($"cast.{TypeDisplay.Name(from).ToLowerInvariant()}.{TypeDisplay.Name(to).ToLowerInvariant()}", from, to);
    }
}

