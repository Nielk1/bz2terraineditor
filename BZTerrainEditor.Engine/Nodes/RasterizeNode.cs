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

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        // A null value (e.g. the unused height branch of a TER Import) means "no data": emit a null
        // image rather than aborting the run, so a Coalesce node can pick the branch that has data.
        if (!ctx.TryGetInput<T[,]>("value", out var array) || array is null)
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = null });

        // min/max share the array's element type; a negative bound (or a non-increasing range) means
        // "auto". They may be null when an upstream Extents node had no data — treat that as "auto" too.
        var hasMin = ctx.TryGetInput<T>("min", out var min);
        var hasMax = ctx.TryGetInput<T>("max", out var max);
        if (!hasMin || !hasMax || min < T.Zero || max < T.Zero || max <= min)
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

    public override string Name => $"Rasterize ({TypeDisplay.Name(typeof(T))})";
    public override string? Description => "Renders a 2D numeric array as an 8-bit image (ImageMap8) for previewing or saving.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("value", typeof(T[,]), "A 2D numeric array to render."),
        new PortSpec("min", typeof(T), T.Zero, new NumberEditor(), "Display minimum (negative, or a max <= min, = auto)."),
        new PortSpec("max", typeof(T), T.Zero, new NumberEditor(), "Display maximum (negative, or a max <= min, = auto)."),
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
        if (element == typeof(Int16)) return new RasterizeNodeType<Int16>("rasterize.int16");
        if (element == typeof(UInt8)) return new RasterizeNodeType<UInt8>("rasterize.uint8");
        if (element == typeof(UInt32)) return new RasterizeNodeType<UInt32>("rasterize.uint32");
        if (element == typeof(UInt4)) return new RasterizeNodeType<UInt4>("rasterize.uint4");
        if (element == typeof(float)) return new RasterizeNodeType<float>("rasterize.float32");
        if (element == typeof(double)) return new RasterizeNodeType<double>("rasterize.float64");
        throw new ArgumentException($"No Rasterize node for element type '{element.Name}'.", nameof(element));
    }
}
