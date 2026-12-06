using Bz2TerFile;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes.Battlezone;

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
        var hasColor = ctx.TryGetInput<ColorMapRgb24>("color", out var color);
        var hasAlpha1 = ctx.TryGetInput<AlphaMap8>("alpha1", out var alpha1);
        var hasAlpha2 = ctx.TryGetInput<AlphaMap8>("alpha2", out var alpha2);
        var hasAlpha3 = ctx.TryGetInput<AlphaMap8>("alpha3", out var alpha3);
        var tileLayers = new UInt4[,]?[TerFileBase.TILE_LAYERS];
        var uvModes = new EnumMap<UVMode>?[TerFileBase.TILE_LAYERS];
        var symmetries = new EnumMap<TileSymmetry>?[TerFileBase.TILE_LAYERS];
        var scales = new EnumMap<TileScale>?[TerFileBase.TILE_LAYERS];
        for (int layer = 0; layer < TerFileBase.TILE_LAYERS; layer++)
        {
            ctx.TryGetInput<UInt4[,]>($"layer{layer}", out tileLayers[layer]);
            ctx.TryGetInput<EnumMap<UVMode>>($"uvMode{layer}", out uvModes[layer]);
            ctx.TryGetInput<EnumMap<TileSymmetry>>($"symmetry{layer}", out symmetries[layer]);
            ctx.TryGetInput<EnumMap<TileScale>>($"scale{layer}", out scales[layer]);
        }
        var hasCliff = ctx.TryGetInput<bool[,]>("cliff", out var cliff);
        var hasWater = ctx.TryGetInput<bool[,]>("water", out var water);
        var hasBuilding = ctx.TryGetInput<bool[,]>("building", out var building);
        var hasLava = ctx.TryGetInput<bool[,]>("lava", out var lava);
        var hasSloped = ctx.TryGetInput<bool[,]>("sloped", out var sloped);

        if ((uvModes.Any(m => m is not null) || symmetries.Any(m => m is not null) || scales.Any(m => m is not null)) && version < 6)
            throw new NodeConfigurationException(this, "The uvMode/symmetry/scale inputs require version 6: LayerConfig is stored only in TER v6 files.");
        if ((hasCliff || hasWater || hasBuilding || hasLava || hasSloped) && version == 0)
            throw new NodeConfigurationException(this, "Version 0 files store no cell data: remove the cell flag inputs.");

        if (hasNormal && (normal!.GetLength(0) != rows || normal.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'normal' grid {normal.GetLength(1)}x{normal.GetLength(0)} does not match the height grid {cols}x{rows}.");
        for (int layer = 0; layer < TerFileBase.TILE_LAYERS; layer++)
        {
            if (tileLayers[layer] is { } tile && (tile.GetLength(0) != tileRows || tile.GetLength(1) != tileCols))
                throw new NodeConfigurationException(this, $"'layer{layer}' is {tile.GetLength(1)}x{tile.GetLength(0)} clusters, but version {version} expects {tileCols}x{tileRows} (cluster size {clusterSize}). Resample the cluster map first.");
            if (uvModes[layer] is { } uv && (uv.W != tileCols || uv.H != tileRows))
                throw new NodeConfigurationException(this, $"'uvMode{layer}' is {uv.W}x{uv.H} clusters, but version {version} expects {tileCols}x{tileRows}.");
            if (symmetries[layer] is { } sym && (sym.W != tileCols || sym.H != tileRows))
                throw new NodeConfigurationException(this, $"'symmetry{layer}' is {sym.W}x{sym.H} clusters, but version {version} expects {tileCols}x{tileRows}.");
            if (scales[layer] is { } sc && (sc.W != tileCols || sc.H != tileRows))
                throw new NodeConfigurationException(this, $"'scale{layer}' is {sc.W}x{sc.H} clusters, but version {version} expects {tileCols}x{tileRows}.");
        }
        if (cliff is { } cliffGrid && (cliffGrid.GetLength(0) != rows || cliffGrid.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'cliff' grid {cliffGrid.GetLength(1)}x{cliffGrid.GetLength(0)} does not match the height grid {cols}x{rows}.");
        if (water is { } waterGrid && (waterGrid.GetLength(0) != rows || waterGrid.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'water' grid {waterGrid.GetLength(1)}x{waterGrid.GetLength(0)} does not match the height grid {cols}x{rows}.");
        if (building is { } buildingGrid && (buildingGrid.GetLength(0) != rows || buildingGrid.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'building' grid {buildingGrid.GetLength(1)}x{buildingGrid.GetLength(0)} does not match the height grid {cols}x{rows}.");
        if (lava is { } lavaGrid && (lavaGrid.GetLength(0) != rows || lavaGrid.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'lava' grid {lavaGrid.GetLength(1)}x{lavaGrid.GetLength(0)} does not match the height grid {cols}x{rows}.");
        if (sloped is { } slopedGrid && (slopedGrid.GetLength(0) != rows || slopedGrid.GetLength(1) != cols))
            throw new NodeConfigurationException(this, $"'sloped' grid {slopedGrid.GetLength(1)}x{slopedGrid.GetLength(0)} does not match the height grid {cols}x{rows}.");
        if (hasColor && (color!.W != cols || color.H != rows))
            throw new NodeConfigurationException(this, $"'color' map {color.W}x{color.H} does not match the height grid {cols}x{rows}.");
        if (hasAlpha1 && (alpha1!.W != cols || alpha1.H != rows))
            throw new NodeConfigurationException(this, $"'alpha1' map {alpha1.W}x{alpha1.H} does not match the height grid {cols}x{rows}.");
        if (hasAlpha2 && (alpha2!.W != cols || alpha2.H != rows))
            throw new NodeConfigurationException(this, $"'alpha2' map {alpha2.W}x{alpha2.H} does not match the height grid {cols}x{rows}.");
        if (hasAlpha3 && (alpha3!.W != cols || alpha3.H != rows))
            throw new NodeConfigurationException(this, $"'alpha3' map {alpha3.W}x{alpha3.H} does not match the height grid {cols}x{rows}.");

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
            // Tile indices -> per-cluster info words (v0-2 stores them as nibbles in the legacy
            // tile block; v3+ writes the word). Visibility/owner/build bits are left zero.
            for (int y = 0; y < tileRows; y++)
                for (int x = 0; x < tileCols; x++)
                {
                    uint word = 0;
                    if (tileLayers[0] is { } t0) word |= (uint)t0[y, x];
                    if (tileLayers[1] is { } t1) word |= (uint)t1[y, x] << 4;
                    if (tileLayers[2] is { } t2) word |= (uint)t2[y, x] << 8;
                    if (tileLayers[3] is { } t3) word |= (uint)t3[y, x] << 12;
                    ter.Info[y, x] = word;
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
            // Cell flags -> per-vertex CellType byte (OR of the provided flag maps).
            if (hasCliff || hasWater || hasBuilding || hasLava || hasSloped)
            {
                for (int y = 0; y < rows; y++)
                    for (int x = 0; x < cols; x++)
                    {
                        byte cellValue = 0;
                        if (hasCliff && cliff![y, x]) cellValue |= (byte)CellType.Cliff;
                        if (hasWater && water![y, x]) cellValue |= (byte)CellType.Water;
                        if (hasBuilding && building![y, x]) cellValue |= (byte)CellType.Building;
                        if (hasLava && lava![y, x]) cellValue |= (byte)CellType.Lava;
                        if (hasSloped && sloped![y, x]) cellValue |= (byte)CellType.Sloped;
                        ter.Cell[y, x] = (CellType)cellValue;
                    }
            }

            // Layer config (v6) -> per-cluster MMRRRTTT byte decoded from the enum maps.
            for (int layer = 0; layer < TerFileBase.TILE_LAYERS; layer++)
            {
                if (uvModes[layer] is null && symmetries[layer] is null && scales[layer] is null)
                    continue;
                for (int y = 0; y < tileRows; y++)
                    for (int x = 0; x < tileCols; x++)
                    {
                        byte config = 0;
                        if (uvModes[layer] is { } uv) config |= (byte)((byte)uv.Data[y * uv.W + x] << 6);
                        if (symmetries[layer] is { } sym) config |= (byte)((byte)sym.Data[y * sym.W + x] << 3);
                        if (scales[layer] is { } sc) config |= (byte)sc.Data[y * sc.W + x];
                        ter.LayerConfig[layer][y, x] = config;
                    }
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

/// <summary>The "battlezone.ter.export" node type.</summary>
[NodeExport]
public sealed class TerExportNodeType : NodeType
{
    public TerExportNodeType() : base("battlezone.ter.export") { }

    public override string Name => "BZ2/BZCC TER Export";
    public override string? Description => "Writes a BZ2 (v0-3) or BZCC (v4-6) .TER file.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("height16", typeof(Int16[,]), "BZ2 vertex heights (required for BZ2 output)."),
        new PortSpec("height32", typeof(float[,]), "BZCC vertex heights (required for BZCC output)."),
        new PortSpec("normal", typeof(byte[,]), "BZ2 vertex normals (optional)."),
        new PortSpec("layer0", typeof(UInt4[,]), "Tile indices for layer 0 (cluster space, optional)."),
        new PortSpec("layer1", typeof(UInt4[,]), "Tile indices for layer 1 (cluster space, optional)."),
        new PortSpec("layer2", typeof(UInt4[,]), "Tile indices for layer 2 (cluster space, optional)."),
        new PortSpec("layer3", typeof(UInt4[,]), "Tile indices for layer 3 (cluster space, optional)."),
        new PortSpec("color", typeof(ColorMapRgb24), "Vertex colors (optional)."),
        new PortSpec("alpha1", typeof(AlphaMap8), "Alpha of tile layer 1 (optional)."),
        new PortSpec("alpha2", typeof(AlphaMap8), "Alpha of tile layer 2 (optional)."),
        new PortSpec("alpha3", typeof(AlphaMap8), "Alpha of tile layer 3 (optional)."),
        new PortSpec("cliff", typeof(bool[,]), "Cells flagged as cliff (optional)."),
        new PortSpec("water", typeof(bool[,]), "Cells flagged as water (optional)."),
        new PortSpec("building", typeof(bool[,]), "Cells flagged as building (optional)."),
        new PortSpec("lava", typeof(bool[,]), "Cells flagged as lava (optional)."),
        new PortSpec("sloped", typeof(bool[,]), "Cells flagged as sloped (optional)."),
        new PortSpec("uvMode0", typeof(EnumMap<UVMode>), "UV mode of layer 0 (v6 only; cluster space)."),
        new PortSpec("uvMode1", typeof(EnumMap<UVMode>), "UV mode of layer 1 (v6 only; cluster space)."),
        new PortSpec("uvMode2", typeof(EnumMap<UVMode>), "UV mode of layer 2 (v6 only; cluster space)."),
        new PortSpec("uvMode3", typeof(EnumMap<UVMode>), "UV mode of layer 3 (v6 only; cluster space)."),
        new PortSpec("symmetry0", typeof(EnumMap<TileSymmetry>), "Orientation of layer 0 (v6 only; cluster space)."),
        new PortSpec("symmetry1", typeof(EnumMap<TileSymmetry>), "Orientation of layer 1 (v6 only; cluster space)."),
        new PortSpec("symmetry2", typeof(EnumMap<TileSymmetry>), "Orientation of layer 2 (v6 only; cluster space)."),
        new PortSpec("symmetry3", typeof(EnumMap<TileSymmetry>), "Orientation of layer 3 (v6 only; cluster space)."),
        new PortSpec("scale0", typeof(EnumMap<TileScale>), "Tiling scale of layer 0 (v6 only; cluster space)."),
        new PortSpec("scale1", typeof(EnumMap<TileScale>), "Tiling scale of layer 1 (v6 only; cluster space)."),
        new PortSpec("scale2", typeof(EnumMap<TileScale>), "Tiling scale of layer 2 (v6 only; cluster space)."),
        new PortSpec("scale3", typeof(EnumMap<TileScale>), "Tiling scale of layer 3 (v6 only; cluster space)."),
        new PortSpec("path", typeof(string), null, new FilePathEditor { IsSave = true, Filter = "TER files (*.ter)|*.ter|All files (*.*)|*.*" }, "Output .TER file path."),
        new PortSpec("version", typeof(int), 3, new NumberEditor(), "TER version: 0-3 = BZ2, 4-6 = BZCC."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("file", typeof(string), "The path the file was written to."),
    };

    public override Node Create() => new TerExportNode(this);
}
