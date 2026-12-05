using Bz2TerFile;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Nodes.Battlezone;

/// <summary>
/// Upsamples BZ2 (low-resolution) vertex heights to a BZCC 16-wide float height grid using the
/// game's polyphase kernel (<see cref="TerrainMath.UpsampleCluster"/>): each 16x16 destination
/// cluster is resampled from the 3x3 neighborhood of source clusters, clamped at the map edge.
/// The cluster count is preserved, so the map grows 4x per dimension (or 2x for an 8-wide
/// legacy source).
/// </summary>
public sealed class UpsampleNode : Node
{
    /// <summary>The BZCC cluster width: 16x16 vertices per destination cluster.</summary>
    private const int DstClusterSize = 16;

    internal UpsampleNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        var has16 = ctx.TryGetInput<Int16[,]>("height16", out var h16);
        var has32 = ctx.TryGetInput<float[,]>("height32", out var h32);
        if (!has16 && !has32)
            throw new NodeConfigurationException(this, "Provide a 'height16' or 'height32' input.");

        var mode = ctx.GetInput<TerrainMath.UpsampleMode>("mode");
        var srcCluster = ctx.GetInput<int>("srcClusterSize");
        if (srcCluster is not (4 or 8))
            throw new NodeConfigurationException(this, $"'srcClusterSize' must be 4 (BZ2) or 8 (legacy), got {srcCluster}.");

        int rows, cols;
        if (has16) { rows = h16!.GetLength(0); cols = h16.GetLength(1); }
        else { rows = h32!.GetLength(0); cols = h32.GetLength(1); }
        if (rows < srcCluster || cols < srcCluster || rows % srcCluster != 0 || cols % srcCluster != 0)
            throw new NodeConfigurationException(this,
                $"'height' grid {cols}x{rows} must cover whole {srcCluster}x{srcCluster} clusters ('srcClusterSize' is {srcCluster}).");

        var task = Task.Run(() =>
        {
            int tileW = cols / srcCluster, tileH = rows / srcCluster;
            var dst = new float[tileH * DstClusterSize, tileW * DstClusterSize];
            int numCols = 3 * srcCluster;
            var region = new float[numCols * numCols];
            var clusterOut = new float[DstClusterSize * DstClusterSize];

            for (int ty = 0; ty < tileH; ty++)
            {
                cancellation.ThrowIfCancellationRequested();
                for (int tx = 0; tx < tileW; tx++)
                {
                    // Gather the 3x3 neighborhood of source clusters (clamped at the map edge).
                    for (int cz = 0; cz < 3; cz++)
                        for (int cx = 0; cx < 3; cx++)
                        {
                            int sy = (ty + cz - 1) * srcCluster;
                            int sx = (tx + cx - 1) * srcCluster;
                            for (int gy = 0; gy < srcCluster; gy++)
                                for (int gx = 0; gx < srcCluster; gx++)
                                {
                                    int iy = Math.Clamp(sy + gy, 0, rows - 1);
                                    int ix = Math.Clamp(sx + gx, 0, cols - 1);
                                    region[(cz * srcCluster + gy) * numCols + (cx * srcCluster + gx)] =
                                        has16 ? h16![iy, ix] : h32![iy, ix];
                                }
                        }

                    TerrainMath.UpsampleCluster(region, srcCluster, DstClusterSize, mode, clusterOut);
                    for (int z = 0; z < DstClusterSize; z++)
                        for (int x = 0; x < DstClusterSize; x++)
                            dst[ty * DstClusterSize + z, tx * DstClusterSize + x] = clusterOut[z * DstClusterSize + x];
                }
            }

            return (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["height32"] = dst,
            };
        }, cancellation);

        return new ValueTask<IReadOnlyDictionary<string, object?>>(task);
    }
}

/// <summary>The "battlezone.upsample" node type: BZ2 vertex heights -> a BZCC 16-wide float height grid.</summary>
[NodeExport]
public sealed class UpsampleNodeType : NodeType
{
    public UpsampleNodeType() : base("battlezone.upsample") { }

    public override string Name => "BZCC Upsample";
    public override string? Description =>
        "Upsamples BZ2 (4x4 or 8x8 cluster) vertex heights to a BZCC 16x16 float height grid with the game's polyphase kernel (Smooth or Tesselate).";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("height16", typeof(Int16[,]), "BZ2 vertex heights (Int16[,])."),
        new PortSpec("height32", typeof(float[,]), "Float vertex heights (alternative to 'height16')."),
        new PortSpec("mode", typeof(TerrainMath.UpsampleMode), TerrainMath.UpsampleMode.Smooth, new EnumEditor(), "The game's upsample mode: Smooth (default) or Tesselate."),
        new PortSpec("srcClusterSize", typeof(int), 4, new NumberEditor(), "Source cluster size in vertices: 4 (BZ2) or 8 (legacy)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("height32", typeof(float[,]), "BZCC vertex heights (float[,], 16x16 per cluster)."),
    };

    public override Node Create() => new UpsampleNode(this);
}