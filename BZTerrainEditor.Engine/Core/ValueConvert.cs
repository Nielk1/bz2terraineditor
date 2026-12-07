namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// The engine's single value-conversion bridge. The BCL's <see cref="Convert.ChangeType"/> cannot
/// <i>target</i> a custom struct such as <see cref="Types.UInt4"/> (it routes through the <b>source</b>'s
/// <c>IConvertible.ToType</c>, which only knows the built-in TypeCodes — so
/// <c>ChangeType("7", typeof(UInt4))</c> throws even though UInt4 implements IConvertible). Every
/// conversion site (Node.SetValue, pin resolution, EvaluationContext input fetching, workflow loading,
/// the editor UI) therefore goes through here: the engine's numeric converter table (which knows
/// UInt4) is tried first, arrays are converted element-wise preserving shape, and everything else
/// falls back to <see cref="Convert.ChangeType"/>.
/// </summary>
public static class ValueConvert
{
    /// <summary>Converts <paramref name="value"/> to <paramref name="to"/> (null stays null; arrays element-wise, preserving shape).</summary>
    public static object? Change(object? value, Type to)
    {
        if (to is null) throw new ArgumentNullException(nameof(to));
        if (value is null)
            return to.IsValueType && Nullable.GetUnderlyingType(to) is null
                ? Activator.CreateInstance(to)
                : null;
        if (to.IsInstanceOfType(value)) return value;
        if (value is System.Array array && to.IsArray)
            return Nodes.CastConvert.CastArray(array, to.GetElementType()!);
        if (value is IConvertible convertible && Nodes.CastConvert.TryElement(convertible, to, out var result))
            return result;
        return Convert.ChangeType(value, to, System.Globalization.CultureInfo.InvariantCulture);
    }
}