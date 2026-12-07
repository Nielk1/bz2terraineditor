using System.Numerics;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Color ramp used by the rasterize node.</summary>
public enum PreviewColorMode
{
    /// <summary>Black -> white.</summary>
    Greyscale,

    /// <summary>Hue wheel (0..360 degrees).</summary>
    Hue,
}

/// <summary>Renders one channel of a numeric 2D array as an 8-bit image (an <see cref="ImageMap8"/>).</summary>
public sealed class RasterizeNode<T> : Node where T : struct, INumber<T>
{
    internal RasterizeNode(NodeType type) : base(type) { }

    // "Auto" detection compares against the slot defaults — the type's own MinValue/MaxValue
    // (INumber<T> carries no bounds; see NumberMinMax for how they're obtained).
    private static readonly T TypeMin = NumberMinMax.Min<T>();
    private static readonly T TypeMax = NumberMinMax.Max<T>();

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        // A null value (e.g. the unused height branch of a TER Import) means "no data": emit a null
        // image rather than aborting the run, so a Coalesce node can pick the branch that has data.
        if (!ctx.TryGetInput<T[,]>("value", out var array) || array is null)
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = null });

        // min/max share the array's element type. Left at their defaults — the type's own
        // MinValue/MaxValue — they mean "auto": use the data's actual range. Any other pair is
        // taken literally (a degenerate max <= min, e.g. 0/0, is also read as "auto").
        // They may be null when an upstream Extents node had no data — treat that as "auto" too.
        var hasMin = ctx.TryGetInput<T>("min", out var min);
        var hasMax = ctx.TryGetInput<T>("max", out var max);
        if (!hasMin || !hasMax || max <= min || (min == TypeMin && max == TypeMax))
            (min, max) = RangeOf(array);

        double minD = Convert.ToDouble(min);
        double maxD = Convert.ToDouble(max);
        if (maxD <= minD)
            maxD = minD + 1;
        double range = maxD - minD;

        var mode = ctx.GetInput<PreviewColorMode>("colorMode");

        int rows = array.GetLength(0), cols = array.GetLength(1);
        var isHue = mode == PreviewColorMode.Hue;
        var pixels = isHue ? new byte[cols * rows * 3] : new byte[cols * rows];

        for (int y = 0; y < rows; y++)
        {
            cancellation.ThrowIfCancellationRequested();
            for (int x = 0; x < cols; x++)
            {
                double value = Convert.ToDouble(array[y, x]);
                double t = Math.Clamp((value - minD) / range, 0.0, 1.0);
                if (isHue)
                {
                    HslToRgb(t * 360.0, 1.0, 0.5, out var r, out var g, out var b);
                    int i = (y * cols + x) * 3;
                    pixels[i] = r;
                    pixels[i + 1] = g;
                    pixels[i + 2] = b;
                }
                else
                {
                    pixels[y * cols + x] = (byte)Math.Clamp(t * 255, 0, 255);
                }
            }
        }

        var image = isHue
            ? new ImageMap8(cols, rows, pixels, "rgb24")
            : new ImageMap8(cols, rows, pixels, "gray8");
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = image });
    }

    private static (T Min, T Max) RangeOf(T[,] array)
    {
        if (array.Length == 0)
            return (T.Zero, T.One);
        T min = array[0, 0];
        T max = array[0, 0];
        for (int y = 0; y < array.GetLength(0); y++)
            for (int x = 0; x < array.GetLength(1); x++)
            {
                T v = array[y, x];
                if (v < min) min = v;
                if (v > max) max = v;
            }
        return (min, max);
    }

    private static void HslToRgb(double h, double s, double l, out byte r, out byte g, out byte b)
    {
        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        double m = l - c / 2;
        double rr, gg, bb;
        if (h < 60) { rr = c; gg = x; bb = 0; }
        else if (h < 120) { rr = x; gg = c; bb = 0; }
        else if (h < 180) { rr = 0; gg = c; bb = x; }
        else if (h < 240) { rr = 0; gg = x; bb = c; }
        else if (h < 300) { rr = x; gg = 0; bb = c; }
        else { rr = c; gg = 0; bb = x; }
        r = (byte)((rr + m) * 255);
        g = (byte)((gg + m) * 255);
        b = (byte)((bb + m) * 255);
    }
}

/// <summary>The type of a <see cref="RasterizeNode{T}"/> for numeric element type <typeparamref name="T"/>.</summary>
public sealed class RasterizeNodeType<T> : NodeType where T : struct, INumber<T>
{
    public RasterizeNodeType(string id) : base(id) { }

    // INumber<T> carries no bounds; the type's own static MinValue/MaxValue are read once
    // (fault-tolerant reflection, see NumberMinMax) and used as the min/max slot defaults.
    private static readonly T TypeMin = NumberMinMax.Min<T>();
    private static readonly T TypeMax = NumberMinMax.Max<T>();

    public override string Name => $"Rasterize ({TypeDisplay.Name(typeof(T))})";
    public override string? Description => "Renders a 2D numeric array as an 8-bit image (ImageMap8) for previewing or saving.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("value", typeof(T[,]), "A 2D numeric array to render."),
        new PortSpec("min", typeof(T), TypeMin, new NumberEditor(), "Display minimum (its default, the type's MinValue, = auto: the range is derived from the data itself)."),
        new PortSpec("max", typeof(T), TypeMax, new NumberEditor(), "Display maximum (its default, the type's MaxValue, = auto: the range is derived from the data itself)."),
        new PortSpec("colorMode", typeof(PreviewColorMode), PreviewColorMode.Greyscale, new EnumEditor(), "Color ramp used for the render."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("image", typeof(ImageMap8), "The rendered 8-bit image."),
    };

    public override Node Create() => new RasterizeNode<T>(this);
}

/// <summary>Creates <see cref="RasterizeNodeType{T}"/> variants for element types at run time.</summary>
public static class RasterizeNodeTypes
{
    /// <summary>Creates the Rasterize node type for a rasterizable element type, keeping the established id scheme ("rasterize." + short name).</summary>
    public static NodeType For(Type element)
    {
        if (element is null) throw new ArgumentNullException(nameof(element));
        if (element == typeof(Int8)) return new RasterizeNodeType<Int8>("rasterize.int8");
        if (element == typeof(Int16)) return new RasterizeNodeType<Int16>("rasterize.int16");
        if (element == typeof(Int32)) return new RasterizeNodeType<Int32>("rasterize.int32");
        if (element == typeof(UInt8)) return new RasterizeNodeType<UInt8>("rasterize.uint8");
        if (element == typeof(UInt32)) return new RasterizeNodeType<UInt32>("rasterize.uint32");
        if (element == typeof(UInt4)) return new RasterizeNodeType<UInt4>("rasterize.uint4");
        if (element == typeof(float)) return new RasterizeNodeType<float>("rasterize.float32");
        if (element == typeof(double)) return new RasterizeNodeType<double>("rasterize.float64");
        throw new ArgumentException($"No Rasterize node for element type '{element.Name}'.", nameof(element));
    }
}

/// <summary>
/// Renders three 2D countable channels as one 8-bit RGB image (an <see cref="ImageMap8"/>,
/// "rgb24"). Each channel may be a 2D array of any of the engine's scalar element types —
/// the three channels may even be different types — and is normalized to the full 0-255
/// range using its own min/max, unless a shared min/max is given.
/// </summary>
public sealed class RasterizeRgbNode : Node
{
    internal RasterizeRgbNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var r = ctx.TryGetInput<object>("r", out var rObj) ? rObj : null;
        var g = ctx.TryGetInput<object>("g", out var gObj) ? gObj : null;
        var b = ctx.TryGetInput<object>("b", out var bObj) ? bObj : null;
        // A missing channel means "no data": emit a null image rather than aborting the run,
        // so a Coalesce node can pick the branch that has data.
        if (r is null || g is null || b is null)
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = null });

        var rArr = AsCountable2D(r, "r");
        var gArr = AsCountable2D(g, "g");
        var bArr = AsCountable2D(b, "b");
        if (rArr.GetLength(0) != gArr.GetLength(0) || rArr.GetLength(1) != gArr.GetLength(1) ||
            rArr.GetLength(0) != bArr.GetLength(0) || rArr.GetLength(1) != bArr.GetLength(1))
            throw new NodeConfigurationException(this, "'r', 'g' and 'b' must be the same size.");

        // A shared min >= 0 with max > min pins one display range for all channels; otherwise
        // every channel auto-scales to its own min..max (the usual case for mixed-type inputs).
        double minIn = ctx.GetInput<double>("min");
        double maxIn = ctx.GetInput<double>("max");
        var shared = minIn >= 0 && maxIn > minIn;

        int rows = rArr.GetLength(0), cols = rArr.GetLength(1);
        var rPx = ChannelBytes(rArr, ChannelRange(rArr, shared, minIn, maxIn), cancellation);
        var gPx = ChannelBytes(gArr, ChannelRange(gArr, shared, minIn, maxIn), cancellation);
        var bPx = ChannelBytes(bArr, ChannelRange(bArr, shared, minIn, maxIn), cancellation);

        var pixels = new byte[cols * rows * 3];
        int i = 0;
        for (int p = 0; p < rPx.Length; p++)
        {
            pixels[i++] = rPx[p];
            pixels[i++] = gPx[p];
            pixels[i++] = bPx[p];
        }

        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = new ImageMap8(cols, rows, pixels, "rgb24") });
    }

    /// <summary>Accepts a 2D array of one of the engine's countable scalar element types; anything else is a soft fault (the node goes nulled).</summary>
    private System.Array AsCountable2D(object value, string port)
    {
        if (value is System.Array array && array.Rank == 2 &&
            StandardNodes.ScalarElementTypes.Contains(array.GetType().GetElementType()))
            return array;
        throw new NodeConfigurationException(this,
            $"'{port}' must be a 2D array of a countable type (Int8..Float64); got {TypeDisplay.Name(value.GetType())}.");
    }

    /// <summary>The channel's (min, range): the shared display range when given, else the channel's own.</summary>
    private static (double Min, double Range) ChannelRange(System.Array array, bool shared, double sharedMin, double sharedMax)
    {
        if (shared)
            return (sharedMin, sharedMax - sharedMin);
        if (array.Length == 0)
            return (0, 1);
        var e = array.GetEnumerator();
        e.MoveNext();
        double min = Convert.ToDouble(e.Current!), max = min;
        while (e.MoveNext())
        {
            double v = Convert.ToDouble(e.Current!);
            if (v < min) min = v;
            if (v > max) max = v;
        }
        (e as IDisposable)?.Dispose();
        if (max <= min) max = min + 1;
        return (min, max - min);
    }

    /// <summary>Normalizes one channel's values to 0-255 bytes, row-major (the enumeration order of a 2D array).</summary>
    private static byte[] ChannelBytes(System.Array array, (double Min, double Range) range, CancellationToken cancellation)
    {
        var pixels = new byte[array.Length];
        var e = array.GetEnumerator();
        try
        {
            for (int i = 0; i < pixels.Length; i++)
            {
                if ((i & 0xFFF) == 0)
                    cancellation.ThrowIfCancellationRequested();
                e.MoveNext();
                double t = (Convert.ToDouble(e.Current!) - range.Min) / range.Range;
                pixels[i] = (byte)Math.Clamp(t * 255, 0, 255);
            }
        }
        finally
        {
            (e as IDisposable)?.Dispose();
        }
        return pixels;
    }
}

/// <summary>The "rasterize.rgb" node type: three countable 2D channels -> one 8-bit RGB image.</summary>
[NodeExport]
public sealed class RasterizeRgbNodeType : NodeType
{
    public RasterizeRgbNodeType() : base("rasterize.rgb") { }

    public override string Name => "Rasterize (RGB)";
    public override string? Description =>
        "Renders three countable 2D channels (any mix of the engine's scalar element types) as one 8-bit RGB image (ImageMap8).";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        PortSpec.Any("r", "Red channel: a 2D array of any countable element type."),
        PortSpec.Any("g", "Green channel: a 2D array of any countable element type."),
        PortSpec.Any("b", "Blue channel: a 2D array of any countable element type."),
        new PortSpec("min", typeof(double), 0.0, new NumberEditor(), "Shared display minimum (negative, or a max <= min, = auto per channel)."),
        new PortSpec("max", typeof(double), 0.0, new NumberEditor(), "Shared display maximum (negative, or a max <= min, = auto per channel)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("image", typeof(ImageMap8), "The rendered 8-bit RGB image."),
    };

    public override Node Create() => new RasterizeRgbNode(this);
}
