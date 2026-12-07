using System.Numerics;

namespace BZTerrainEditor.Engine.Types;

/// <summary>
/// The min/max of an <see cref="INumber{T}"/> element type. <see cref="INumber{T}"/> itself carries no
/// bounds, but every engine element type (including <see cref="UInt4"/>) defines the conventional
/// static <c>MinValue</c>/<c>MaxValue</c> members — so they are read once per type via reflection.
/// Fault-tolerant on purpose: a type that lacks one of those members simply gets <c>default(T)</c>
/// for that bound instead of throwing.
/// </summary>
public static class NumberMinMax
{
    private static readonly object _lock = new();
    private static readonly Dictionary<Type, (object Min, object Max)> _cache = new();

    /// <summary>(MinValue, MaxValue) for <typeparamref name="T"/>, resolved once and cached.</summary>
    public static (T Min, T Max) Of<T>() where T : struct, INumber<T>
    {
        var key = typeof(T);
        lock (_lock)
        {
            if (_cache.TryGetValue(key, out var cached))
                return ((T)cached.Min, (T)cached.Max);
            cached = (
                (object)((T?)GetBound(key, "MinValue") ?? default(T)),
                (object)((T?)GetBound(key, "MaxValue") ?? default(T)));
            _cache[key] = cached;
            return ((T)cached.Min, (T)cached.Max);
        }
    }

    /// <summary>The type's minimum value (its static <c>MinValue</c>; <c>default(T)</c> if it has none).</summary>
    public static T Min<T>() where T : struct, INumber<T> => Of<T>().Min;

    /// <summary>The type's maximum value (its static <c>MaxValue</c>; <c>default(T)</c> if it has none).</summary>
    public static T Max<T>() where T : struct, INumber<T> => Of<T>().Max;

    private static object? GetBound(Type type, string fieldName)
        => type.GetField(fieldName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
}