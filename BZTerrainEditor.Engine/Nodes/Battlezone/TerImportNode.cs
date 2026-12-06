using Bz2TerFile;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes.Battlezone;

/// <summary>
/// Reads a Battlezone TER file (BZ2 v0-3 or BZCC v4-6) and exposes its data as typed outputs.
/// The file's last-write time/length participate in the cache stamp, so an edited file is picked up.
/// </summary>
public sealed class TerImportNode : Node
{
    internal TerImportNode(NodeType type) : base(type) { }

    public override object? GetContentFingerprint()
    {
        var path = GetValue<string>("path");
        if (string.IsNullOrWhiteSpace(path))
            return "empty-path";
        var info = new FileInfo(path);
        return info.Exists ? (info.LastWriteTimeUtc, info.Length) : "missing-file";
    }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        var path = ctx.GetInput<string>("path");
        if (string.IsNullOrWhiteSpace(path))
            throw new NodeConfigurationException(this, "The 'path' input is empty.");
        if (!File.Exists(path))
            throw new NodeConfigurationException(this, $"TER file not found: {path}");

        var task = Task.Run(() =>
        {
            var ter = TerFileBase.Read(path);
            cancellation.ThrowIfCancellationRequested();
            return BuildOutputs(ter);
        }, cancellation);

        return new ValueTask<IReadOnlyDictionary<string, object?>>(task);
    }

    private static IReadOnlyDictionary<string, object?> BuildOutputs(TerFileBase ter)
    {
        var outputs = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["height16"] = ter is BZ2TerFile bz2 ? bz2.HeightMap : null,
            ["height32"] = ter is BZCCTerFile bzcc ? bzcc.HeightMap : null,
            ["normal"] = ter is BZ2TerFile { } bz2n ? bz2n.NormalMap : null,
            ["layer0"] = ToUInt4Map(ter.GetTextureLayerMap(0)),
            ["layer1"] = ToUInt4Map(ter.GetTextureLayerMap(1)),
            ["layer2"] = ToUInt4Map(ter.GetTextureLayerMap(2)),
            ["layer3"] = ToUInt4Map(ter.GetTextureLayerMap(3)),
            ["color"] = ToColorMap(ter.ColorMap),
            ["alpha1"] = ToAlphaMap(ter.Alpha[0]),
            ["alpha2"] = ToAlphaMap(ter.Alpha[1]),
            ["alpha3"] = ToAlphaMap(ter.Alpha[2]),
            ["cliff"] = ToFlagMap(ter.Cell, CellType.Cliff),
            ["water"] = ToFlagMap(ter.Cell, CellType.Water),
            ["building"] = ToFlagMap(ter.Cell, CellType.Building),
            ["lava"] = ToFlagMap(ter.Cell, CellType.Lava),
            ["sloped"] = ToFlagMap(ter.Cell, CellType.Sloped),
        };
        // Per-layer tile transforms (UV mode, orientation, scale) exist only in TER v6; null
        // otherwise, so Coalesce/IsNull workflows keep working on v0-5 files.
        bool haveLayerConfig = ter.Version >= 6;
        for (int layer = 0; layer < TerFileBase.TILE_LAYERS; layer++)
        {
            var config = haveLayerConfig ? ter.LayerConfig[layer] : null;
            outputs[$"uvMode{layer}"] = config is null ? null : ToEnumMap(config, b => (UVMode)((b >> 6) & 0x3));
            outputs[$"symmetry{layer}"] = config is null ? null : ToEnumMap(config, b => (TileSymmetry)((b >> 3) & 0x7));
            outputs[$"scale{layer}"] = config is null ? null : ToEnumMap(config, b => (TileScale)(b & 0x7));
        }
        return outputs;
    }

    // ---- map converters (moved from the old editor's BattlezoneTerNode) ----

    public static UInt4[,]? ToUInt4Map(byte[,]? source)
    {
        if (source is null) return null;
        int h = source.GetLength(0), w = source.GetLength(1);
        var result = new UInt4[h, w];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                result[y, x] = new UInt4(source[y, x]);
        return result;
    }

    public static ColorMapRgb24? ToColorMap(Color24[,]? source)
    {
        if (source is null) return null;
        int h = source.GetLength(0), w = source.GetLength(1);
        var rgb = new byte[w * h * 3];
        int i = 0;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var c = source[y, x];
                rgb[i++] = c.R;
                rgb[i++] = c.G;
                rgb[i++] = c.B;
            }
        return new ColorMapRgb24(w, h, rgb);
    }

    public static AlphaMap8? ToAlphaMap(byte[,]? source)
    {
        if (source is null) return null;
        int h = source.GetLength(0), w = source.GetLength(1);
        var a = new byte[w * h];
        int i = 0;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                a[i++] = source[y, x];
        return new AlphaMap8(w, h, a);
    }

    /// <summary>Unpacks one bit of the per-vertex <see cref="CellType"/> into a per-vertex boolean map.</summary>
    public static bool[,] ToFlagMap(CellType[,] source, CellType flag)
    {
        int h = source.GetLength(0), w = source.GetLength(1);
        var map = new bool[h, w];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                map[y, x] = source[y, x].HasFlag(flag);
        return map;
    }

    /// <summary>Decodes one field of the per-cluster LayerConfig byte into a per-cluster enum map.</summary>
    public static EnumMap<T> ToEnumMap<T>(byte[,] source, Func<byte, T> decode) where T : unmanaged, Enum
    {
        int h = source.GetLength(0), w = source.GetLength(1);
        var data = new T[w * h];
        int i = 0;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                data[i++] = decode(source[y, x]);
        return new EnumMap<T>(w, h, data);
    }
}

/// <summary>The "battlezone.ter.import" node type.</summary>
[NodeExport]
public sealed class TerImportNodeType : NodeType
{
    public TerImportNodeType() : base("battlezone.ter.import") { }

    public override string Name => "BZ2/BZCC TER Import";
    public override string? Description => "Reads a BZ2 (v0-3) or BZCC (v4-6) .TER file from disk.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("path", typeof(string), null, new FilePathEditor { IsSave = false, Filter = "TER files (*.ter)|*.ter|All files (*.*)|*.*" }, "Path to the .TER file."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("height16", typeof(Int16[,]), "BZ2 vertex heights (Int16[,], null for BZCC files)."),
        new PortSpec("height32", typeof(float[,]), "BZCC vertex heights (float[,], null for BZ2 files)."),
        new PortSpec("normal", typeof(byte[,]), "BZ2 vertex normals (byte[,], null for BZCC files)."),
        new PortSpec("layer0", typeof(UInt4[,]), "Texture index map, layer 0 (cluster space)."),
        new PortSpec("layer1", typeof(UInt4[,]), "Texture index map, layer 1 (cluster space)."),
        new PortSpec("layer2", typeof(UInt4[,]), "Texture index map, layer 2 (cluster space)."),
        new PortSpec("layer3", typeof(UInt4[,]), "Texture index map, layer 3 (cluster space)."),
        new PortSpec("color", typeof(ColorMapRgb24), "Vertex colors."),
        new PortSpec("alpha1", typeof(AlphaMap8), "Alpha of tile layer 1."),
        new PortSpec("alpha2", typeof(AlphaMap8), "Alpha of tile layer 2."),
        new PortSpec("alpha3", typeof(AlphaMap8), "Alpha of tile layer 3."),
        new PortSpec("cliff", typeof(bool[,]), "Cells flagged as cliff (vertex space)."),
        new PortSpec("water", typeof(bool[,]), "Cells flagged as water (vertex space)."),
        new PortSpec("building", typeof(bool[,]), "Cells flagged as building (vertex space)."),
        new PortSpec("lava", typeof(bool[,]), "Cells flagged as lava (vertex space)."),
        new PortSpec("sloped", typeof(bool[,]), "Cells flagged as sloped (vertex space)."),
        new PortSpec("uvMode0", typeof(EnumMap<UVMode>), "UV mode of layer 0 per cluster (v6 only; null otherwise)."),
        new PortSpec("uvMode1", typeof(EnumMap<UVMode>), "UV mode of layer 1 per cluster (v6 only; null otherwise)."),
        new PortSpec("uvMode2", typeof(EnumMap<UVMode>), "UV mode of layer 2 per cluster (v6 only; null otherwise)."),
        new PortSpec("uvMode3", typeof(EnumMap<UVMode>), "UV mode of layer 3 per cluster (v6 only; null otherwise)."),
        new PortSpec("symmetry0", typeof(EnumMap<TileSymmetry>), "Orientation of layer 0 per cluster (v6 only; null otherwise)."),
        new PortSpec("symmetry1", typeof(EnumMap<TileSymmetry>), "Orientation of layer 1 per cluster (v6 only; null otherwise)."),
        new PortSpec("symmetry2", typeof(EnumMap<TileSymmetry>), "Orientation of layer 2 per cluster (v6 only; null otherwise)."),
        new PortSpec("symmetry3", typeof(EnumMap<TileSymmetry>), "Orientation of layer 3 per cluster (v6 only; null otherwise)."),
        new PortSpec("scale0", typeof(EnumMap<TileScale>), "Tiling scale of layer 0 per cluster (v6 only; null otherwise)."),
        new PortSpec("scale1", typeof(EnumMap<TileScale>), "Tiling scale of layer 1 per cluster (v6 only; null otherwise)."),
        new PortSpec("scale2", typeof(EnumMap<TileScale>), "Tiling scale of layer 2 per cluster (v6 only; null otherwise)."),
        new PortSpec("scale3", typeof(EnumMap<TileScale>), "Tiling scale of layer 3 per cluster (v6 only; null otherwise)."),
    };

    public override Node Create() => new TerImportNode(this);
}
