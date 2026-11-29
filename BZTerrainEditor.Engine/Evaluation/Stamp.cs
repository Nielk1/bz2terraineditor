namespace BZTerrainEditor.Engine.Evaluation;

/// <summary>
/// 64-bit FNV-1a style stamp mixing, used for cheap cache invalidation (not security).
/// </summary>
public static class Stamp
{
    private const ulong FnvOffsetBasis = 14695981039346656037UL;
    private const ulong FnvPrime = 1099511628211UL;

    /// <summary>The initial hash value to start a stamp stream.</summary>
    public static ulong New() => FnvOffsetBasis;

    public static ulong Mix(ulong hash, int value) => (hash ^ (uint)value) * FnvPrime;

    public static ulong Mix(ulong hash, long value) => Mix(Mix(hash, unchecked((int)value)), unchecked((int)(value >> 32)));

    public static ulong Mix(ulong hash, ulong value) => Mix(Mix(hash, (int)(value & 0xFFFFFFFFu)), (int)(value >> 32));

    public static ulong Mix(ulong hash, string? value)
    {
        if (value is null) return Mix(hash, -1);
        foreach (var c in value)
            hash = (hash ^ (uint)c) * FnvPrime;
        return hash;
    }

    /// <summary>Folds a small value (parameter, fingerprint, ...) into a hash stream.</summary>
    public static ulong ValueHash(object? value)
    {
        switch (value)
        {
            case null: return Mix(New(), "null");
            case string s: return Mix(1, s);
            case char c: return Mix(2, (int)c);
            case bool b: return Mix(3, b ? 1 : 0);
            case byte u8: return Mix(4, (int)u8);
            case sbyte i8: return Mix(4, (int)i8);
            case short i16: return Mix(4, (int)i16);
            case ushort u16: return Mix(4, (int)u16);
            case int i32: return Mix(4, i32);
            case uint u32: return Mix(4, unchecked((int)u32));
            case long i64: return Mix(4, i64);
            case ulong u64: return Mix(4, u64);
            case float f: return Mix(5, f.GetHashCode());
            case double d: return Mix(5, d.GetHashCode());
            case decimal m: return Mix(5, m.GetHashCode());
            case DateTime dt: return Mix(Mix(6, unchecked((int)dt.Ticks)), unchecked((int)(dt.Ticks >> 32)));
            case Enum e: return Mix(7, Convert.ToInt32(e));
            case Type t: return Mix(8, t.FullName);
            case Core.GlobalReference g: return Mix(9, g.Name);
            case (var a, var b) when value is ValueTuple: return Mix(Mix(10, ValueHash(a)), ValueHash(b));
            default: return Mix(0, value.ToString());
        }
    }
}
