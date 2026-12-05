using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;
using Bz2TerFile;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Shared output plumbing for the normal nodes: one Float32 RGB map (R=X, G=Y, B=Z) or null.</summary>
internal static class NormalOutputs
{
    public static ValueTask<IReadOnlyDictionary<string, object?>> Of(int w, int h, float[] rgb)
        => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["normal"] = new ColorMapRgbF32(w, h, rgb) });

    public static ValueTask<IReadOnlyDictionary<string, object?>> Null()
        => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["normal"] = null });
}

/// <summary>
/// Decodes a stored byte normal map (one byte per vertex, an index into the 256-entry BZ2
/// pitch/yaw table) into a Float32 RGB map (R=X, G=Y, B=Z; Y up) — the inverse of the byte
/// packing a BZ2 TER file uses.
/// </summary>
public sealed class NormalDecodeNode : Node
{
    internal NormalDecodeNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (!ctx.TryGetInput<byte[,]>("stored", out var stored))
            return NormalOutputs.Null(); // no data -> null output, never abort the run

        int h = stored.GetLength(0), w = stored.GetLength(1);
        var rgb = new float[w * h * 3];
        int i = 0;
        for (int y = 0; y < h; y++)
        {
            cancellation.ThrowIfCancellationRequested();
            for (int x = 0; x < w; x++)
            {
                var n = TerrainMath.DecodeStoredNormal(stored[y, x]);
                rgb[i++] = n.X;
                rgb[i++] = n.Y;
                rgb[i++] = n.Z;
            }
        }
        return NormalOutputs.Of(w, h, rgb);
    }
}

/// <summary>The "ter.normal.decode" node type: stored byte normals -> a Float32 RGB normal map.</summary>
[NodeExport]
public sealed class NormalDecodeNodeType : NodeType
{
    public NormalDecodeNodeType() : base("ter.normal.decode") { }

    public override string Group => "Battlezone Combat Commander";

    public override string Name => "Battlezone Combat Commander Normal Decode";
    public override string? Description =>
        "Decodes stored byte normals (one byte per vertex, an index into the 256-entry pitch/yaw table) into a Float32 RGB normal map (R=X, G=Y, B=Z; Y up).";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("stored", typeof(byte[,]), "The stored byte normal map (e.g. the 'normal' output of a TER Import)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("normal", typeof(ColorMapRgbF32), "Vertex normals as a Float32 RGB map (R=X, G=Y, B=Z)."),
    };

    public override Node Create() => new NormalDecodeNode(this);
}

/// <summary>
/// Encodes a Float32 RGB normal map (R=X, G=Y, B=Z; Y up) into a stored byte normal map: each
/// vertex takes the closest entry of the 256-entry BZ2 pitch/yaw table (the game's quantization).
/// </summary>
public sealed class NormalEncodeNode : Node
{
    internal NormalEncodeNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (!ctx.TryGetInput<ColorMapRgbF32>("normal", out var normal))
            return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["stored"] = null }); // no data -> null

        int h = normal.H, w = normal.W;
        var stored = new byte[h, w];
        int i = 0;
        for (int y = 0; y < h; y++)
        {
            cancellation.ThrowIfCancellationRequested();
            for (int x = 0; x < w; x++)
                stored[y, x] = TerrainMath.EncodeStoredNormal(normal.Rgb[i++], normal.Rgb[i++], normal.Rgb[i++]);
        }
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["stored"] = stored });
    }
}

/// <summary>The "ter.normal.encode" node type: a Float32 RGB normal map -> stored byte normals.</summary>
[NodeExport]
public sealed class NormalEncodeNodeType : NodeType
{
    public NormalEncodeNodeType() : base("ter.normal.encode") { }

    public override string Group => "Battlezone Combat Commander";

    public override string Name => "Battlezone Combat Commander Normal Encode";
    public override string? Description =>
        "Encodes a Float32 RGB normal map (R=X, G=Y, B=Z; Y up) into stored byte normals (the closest entry of the 256-entry pitch/yaw table).";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("normal", typeof(ColorMapRgbF32), "Vertex normals as a Float32 RGB map (R=X, G=Y, B=Z)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("stored", typeof(byte[,]), "The stored byte normal map (one byte per vertex)."),
    };

    public override Node Create() => new NormalEncodeNode(this);
}

/// <summary>
/// Computes a vertex normal per grid point from a float height map using the game's exact
/// six-neighbor triangle-normal average (<see cref="TerrainMath.GenerateNormal"/>).
/// </summary>
public sealed class NormalGenerateNode : Node
{
    internal NormalGenerateNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (!ctx.TryGetInput<float[,]>("height", out var height))
            return NormalOutputs.Null(); // no data -> null outputs, never abort the run

        float gridsPerMeter = ctx.GetInput<float>("gridsPerMeter");
        if (gridsPerMeter <= 0f)
            throw new NodeConfigurationException(this, $"'gridsPerMeter' must be positive (got {gridsPerMeter}).");

        int h = height.GetLength(0), w = height.GetLength(1);
        float HeightAt(int x, int z) => height[z, x];

        var rgb = new float[w * h * 3];
        int i = 0;
        for (int z = 0; z < h; z++)
            for (int x = 0; x < w; x++)
            {
                if ((x & 15) == 0)
                    cancellation.ThrowIfCancellationRequested();
                var n = TerrainMath.GenerateNormal(HeightAt, w, h, x, z, gridsPerMeter);
                rgb[i++] = n.X;
                rgb[i++] = n.Y;
                rgb[i++] = n.Z;
            }
        return NormalOutputs.Of(w, h, rgb);
    }
}

/// <summary>The "ter.normal.generate" node type: float height map -> a Float32 RGB normal map.</summary>
[NodeExport]
public sealed class NormalGenerateNodeType : NodeType
{
    public NormalGenerateNodeType() : base("ter.normal.generate") { }

    public override string Group => "Battlezone Combat Commander";

    public override string Name => "Battlezone Combat Commander Normal Generate";
    public override string? Description =>
        "Computes vertex normals from a float height map using the game's six-neighbor triangle-normal average, as a Float32 RGB map (R=X, G=Y, B=Z).";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("height", typeof(float[,]), "The vertex height map (e.g. a TER Import 'height32' output, or a Height Convert output)."),
        new PortSpec("gridsPerMeter", typeof(float), 0.5f, new NumberEditor(), "Grid units per meter (0.5 for the 16-wide grid the game uses)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("normal", typeof(ColorMapRgbF32), "Vertex normals as a Float32 RGB map (R=X, G=Y, B=Z)."),
    };

    public override Node Create() => new NormalGenerateNode(this);
}