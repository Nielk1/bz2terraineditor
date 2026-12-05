using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>
/// Converts between BZ2 (Int16) and BZCC (float) vertex-height maps.
/// Provide either input; get both outputs (float -> Int16 rounds to nearest).
/// </summary>
public sealed class HeightConvertNode : Node
{
    internal HeightConvertNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var has16 = ctx.TryGetInput<Int16[,]>("height16", out var h16);
        var has32 = ctx.TryGetInput<float[,]>("height32", out var h32);
        if (!has16 && !has32)
            throw new NodeConfigurationException(this, "Provide a 'height16' or 'height32' input.");

        if (has16 && !has32)
        {
            int h = h16!.GetLength(0), w = h16.GetLength(1);
            var f = new float[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    f[y, x] = h16[y, x];
            h32 = f;
        }
        else if (has32 && !has16)
        {
            int h = h32!.GetLength(0), w = h32.GetLength(1);
            var s = new Int16[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    s[y, x] = (Int16)MathF.Round(h32[y, x]);
            h16 = s;
        }

        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["height16"] = h16,
                ["height32"] = h32,
            });
    }
}

/// <summary>The "convert.height" node type.</summary>
[NodeExport]
public sealed class HeightConvertNodeType : NodeType
{
    public HeightConvertNodeType() : base("convert.height") { }

    public override string Group => "Converters";

    public override string Name => "Height Convert";
    public override string? Description => "Converts BZ2 (Int16) and BZCC (float) height maps in either direction.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("height16", typeof(Int16[,]), "BZ2 vertex heights."),
        new PortSpec("height32", typeof(float[,]), "BZCC vertex heights."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("height16", typeof(Int16[,]), "BZ2 vertex heights."),
        new PortSpec("height32", typeof(float[,]), "BZCC vertex heights."),
    };

    public override Node Create() => new HeightConvertNode(this);
}
