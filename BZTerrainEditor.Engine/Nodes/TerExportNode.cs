using Bz2TerFile;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>Writes a Battlezone TER file (BZ2 v0-3 or BZCC v4-6) from graph data.</summary>
public sealed class TerExportNode : Node
{
    internal TerExportNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        var path = ctx.GetInput<string>("path");
        if (string.IsNullOrWhiteSpace(path))
            throw new NodeConfigurationException(this, "The 'path' input is empty.");
        int version = ctx.GetInput<int>("version");
        if (version is < 0 or > 6)
            throw new NodeConfigurationException(this, $"Parameter 'version' must be 0-6 (got {version}).");

        var isBz2 = version < 4;
        var has16 = ctx.TryGetInput<Int16[,]>("height16", out var h16);
        var has32 = ctx.TryGetInput<float[,]>("height32", out var h32);
        if (isBz2 && !has16)
            throw new NodeConfigurationException(this, $"Writing version {version} (BZ2) requires a 'height16' input.");
        if (!isBz2 && !has32)
            throw new NodeConfigurationException(this, $"Writing version {version} (BZCC) requires a 'height32' input.");

        var height = isBz2 ? (System.Array)h16! : (System.Array)h32!;
        int rows = height.GetLength(0), cols = height.GetLength(1);
        int clusterSize = isBz2 ? 4 : 16;
        int tileRows = rows / clusterSize, tileCols = cols / clusterSize;
        if (tileRows < 1 || tileCols < 1)
            throw new NodeConfigurationException(this, $"Grid {cols}x{rows} is smaller than one {clusterSize}x{clusterSize} cluster.");

        var hasNormal = ctx.TryGetInput<byte[,]>("normal", out var normal);
        var hasInfo = ctx.TryGetInput<UInt32[,]>("info", out var info);
        var hasColor = ctx.TryGetInput<ColorMapRgb24>("color", out var color);
        var hasAlpha1 = ctx.TryGetInput<AlphaMap8>("alpha1", out var alpha1);
        var hasAlpha2 = ctx.TryGetInput<AlphaMap8>("alpha2", out var alpha2);
        var hasAlpha3 = ctx.TryGetInput<AlphaMap8>("alpha3", out var alpha3);
        var hasCell = ctx.TryGetInput<FlagsMap<CellType>>("cell", out var cell);

        if (hasNormal && (normal!.GetLength(0) != rows || normal.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'normal' grid {normal.GetLength(1)}x{normal.GetLength(0)} does not match the height grid {cols}x{rows}.");
        if (hasInfo && (info!.GetLength(0) != tileRows || info.GetLength(1) != tileCols))
            throw new NodeConfigurationException(this, $"'info' grid is {info.GetLength(1)}x{info.GetLength(0)} clusters, but version {version} expects {tileCols}x{tileRows} (cluster size {clusterSize}). Resample the cluster map first.");
        if (hasColor && (color!.W != cols || color.H != rows))
            throw new NodeConfigurationException(this, $"'color' map {color.W}x{color.H} does not match the height grid {cols}x{rows}.");
        if (hasAlpha1 && (alpha1!.W != cols || alpha1.H != rows))
            throw new NodeConfigurationException(this, $"'alpha1' map {alpha1.W}x{alpha1.H} does not match the height grid {cols}x{rows}.");
        if (hasAlpha2 && (alpha2!.W != cols || alpha2.H != rows))
            throw new NodeConfigurationException(this, $"'alpha2' map {alpha2.W}x{alpha2.H} does not match the height grid {cols}x{rows}.");
        if (hasAlpha3 && (alpha3!.W != cols || alpha3.H != rows))
            throw new NodeConfigurationException(this, $"'alpha3' map {alpha3.W}x{alpha3.H} does not match the height grid {cols}x{rows}.");
        if (hasCell && (cell!.W != cols || cell.H != rows))
            throw new NodeConfigurationException(this, $"'cell' map {cell.W}x{cell.H} does not match the height grid {cols}x{rows}.");

        TerFileBase ter = isBz2
            ? new BZ2TerFile((uint)version, 0, 0, (short)cols, (short)rows)
            : new BZCCTerFile((uint)version, 0, 0, (short)cols, (short)rows);

        var writeTask = Task.Run(() =>
        {
            cancellation.ThrowIfCancellationRequested();
            if (ter is BZ2TerFile bz2)
            {
                Copy(h16!, bz2.HeightMap);
                if (hasNormal) Copy(normal!, bz2.NormalMap);
            }
            else if (ter is BZCCTerFile bzcc)
            {
                Copy(h32!, bzcc.HeightMap);
            }
            if (hasInfo)
            {
                for (int y = 0; y < tileRows; y++)
                    for (int x = 0; x < tileCols; x++)
                        ter.Info[y, x] = info![y, x];
            }
            if (hasColor)
            {
                int i = 0;
                for (int y = 0; y < rows; y++)
                    for (int x = 0; x < cols; x++)
                        ter.ColorMap[y, x] = new Color24(color!.Rgb[i++], color.Rgb[i++], color.Rgb[i++]);
            }
            else
            {
                // A fresh TerFileBase has null Color24 elements; the writer dereferences them, so default to black.
                var black = new Color24(0, 0, 0);
                for (int y = 0; y < rows; y++)
                    for (int x = 0; x < cols; x++)
                        ter.ColorMap[y, x] = black;
            }
            if (hasAlpha1) UnpackAlpha(alpha1!, ter.Alpha[0]);
            if (hasAlpha2) UnpackAlpha(alpha2!, ter.Alpha[1]);
            if (hasAlpha3) UnpackAlpha(alpha3!, ter.Alpha[2]);
            if (hasCell)
            {
                int i = 0;
                for (int y = 0; y < rows; y++)
                    for (int x = 0; x < cols; x++)
                        ter.Cell[y, x] = cell!.Data[i++];
            }
            var dir = Path.GetDirectoryName(Path.GetFullPath(path!));
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            ter.Write(path!);
        }, cancellation);

        return CompleteAsync(writeTask, path);
    }

    private static async ValueTask<IReadOnlyDictionary<string, object?>> CompleteAsync(Task writeTask, string path)
    {
        await writeTask.ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal) { ["file"] = path };
    }

    private static void Copy<T>(T[,] source, T[,] destination)
    {
        int rows = source.GetLength(0), cols = source.GetLength(1);
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
                destination[y, x] = source[y, x];
    }

    private static void UnpackAlpha(AlphaMap8 map, byte[,] destination)
    {
        int i = 0;
        for (int y = 0; y < map.H; y++)
            for (int x = 0; x < map.W; x++)
                destination[y, x] = map.A[i++];
    }
}

/// <summary>The "ter.export" node type.</summary>
[NodeExport]
public sealed class TerExportNodeType : NodeType
{
    public TerExportNodeType() : base("ter.export") { }

    public override string Group => "Battlezone Combat Commander";

    public override string Name => "Battlezone TER Export";
    public override string? Description => "Writes a BZ2 (v0-3) or BZCC (v4-6) .TER file.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("height16", typeof(Int16[,]), "BZ2 vertex heights (required for BZ2 output)."),
        new PortSpec("height32", typeof(float[,]), "BZCC vertex heights (required for BZCC output)."),
        new PortSpec("normal", typeof(byte[,]), "BZ2 vertex normals (optional)."),
        new PortSpec("info", typeof(UInt32[,]), "Per-cluster info words (cluster space of the target)."),
        new PortSpec("color", typeof(ColorMapRgb24), "Vertex colors (optional)."),
        new PortSpec("alpha1", typeof(AlphaMap8), "Alpha of tile layer 1 (optional)."),
        new PortSpec("alpha2", typeof(AlphaMap8), "Alpha of tile layer 2 (optional)."),
        new PortSpec("alpha3", typeof(AlphaMap8), "Alpha of tile layer 3 (optional)."),
        new PortSpec("cell", typeof(FlagsMap<CellType>), "Per-vertex cell flags (optional)."),
        new PortSpec("path", typeof(string), null, new FilePathEditor { IsSave = true, Filter = "TER files (*.ter)|*.ter|All files (*.*)|*.*" }, "Output .TER file path."),
        new PortSpec("version", typeof(int), 3, new NumberEditor(), "TER version: 0-3 = BZ2, 4-6 = BZCC."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("file", typeof(string), "The path the file was written to."),
    };

    public override Node Create() => new TerExportNode(this);
}
