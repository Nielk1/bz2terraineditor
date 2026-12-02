using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Color ramp used by the channel preview node.</summary>
public enum PreviewColorMode
{
    /// <summary>Black -> white.</summary>
    Greyscale,

    /// <summary>Hue wheel (0..360 degrees).</summary>
    Hue,
}

/// <summary>Renders one channel of a numeric 2D array as an 8-bit image map (for previews and export).</summary>
public sealed class PreviewNode<T> : Node where T : struct
{
    internal PreviewNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var array = ctx.GetInput<T[,]>("value");

        double min = ctx.GetInput<double>("min");
        double max = ctx.GetInput<double>("max");
        if (min < 0 || max < 0 || max <= min)
        {
            (min, max) = RangeOf(array);
            if (max - min < double.Epsilon) max = min + 1;
        }
        var mode = ctx.GetInput<PreviewColorMode>("colorMode");

        int rows = array.GetLength(0), cols = array.GetLength(1);
        var isHue = mode == PreviewColorMode.Hue;
        var pixels = isHue ? new byte[cols * rows * 3] : new byte[cols * rows];
        double range = max - min;

        for (int y = 0; y < rows; y++)
        {
            cancellation.ThrowIfCancellationRequested();
            for (int x = 0; x < cols; x++)
            {
                double value = Convert.ToDouble(array[y, x]);
                double t = Math.Clamp((value - min) / range, 0.0, 1.0);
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

    private static (double Min, double Max) RangeOf(T[,] array)
    {
        double min = double.MaxValue, max = double.MinValue;
        for (int y = 0; y < array.GetLength(0); y++)
            for (int x = 0; x < array.GetLength(1); x++)
            {
                double v = Convert.ToDouble(array[y, x]);
                if (v < min) min = v;
                if (v > max) max = v;
            }
        if (min == double.MaxValue) { min = 0; max = 1; }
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

/// <summary>The type of a <see cref="PreviewNode{T}"/> for numeric element type <typeparamref name="T"/>.</summary>
public sealed class PreviewNodeType<T> : NodeType where T : struct
{
    public PreviewNodeType(string id) : base(id) { }

    public override string Name => $"Channel Preview ({TypeDisplay.Name(typeof(T))})";
    public override string? Description => "Renders a 2D numeric array as an 8-bit image map.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("value", typeof(T[,]), "A 2D numeric array to render."),
        new PortSpec("min", typeof(double), -1.0, new NumberEditor(), "Display minimum (< 0 = auto)."),
        new PortSpec("max", typeof(double), -1.0, new NumberEditor(), "Display maximum (< 0 = auto)."),
        new PortSpec("colorMode", typeof(PreviewColorMode), PreviewColorMode.Greyscale, new EnumEditor(), "Color ramp used for the preview."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("image", typeof(ImageMap8)),
    };

    public override Node Create() => new PreviewNode<T>(this);
}
