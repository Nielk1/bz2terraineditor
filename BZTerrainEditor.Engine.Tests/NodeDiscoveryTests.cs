using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class NodeDiscoveryTests
{
    [Fact]
    public void Discover_FindsExactlyTheExportedSingletonTypes()
    {
        var names = NodeDiscovery.Discover(typeof(StandardNodes).Assembly)
                                .Select(t => t.Name)
                                .OrderBy(x => x, StringComparer.Ordinal)
                                .ToList();
        Assert.Equal(new[]
        {
            "CoalesceNodeType", "ImageDecomposeNodeType", "ImagePreviewNodeType", "IsNullNodeType",
            "NormalDecodeNodeType", "NormalEncodeNodeType", "NormalGenerateNodeType",
            "RasterizeRgbNodeType", "Rgb24ComposeNodeType", "Rgb24SplitNodeType", "RgbF32ComposeNodeType", "RgbF32SplitNodeType",
            "Rgba32ComposeNodeType", "Rgba32SplitNodeType", "RgbaF32ComposeNodeType", "RgbaF32SplitNodeType",
            "SaveImageNodeType", "TerExportNodeType", "TerImportNodeType", "TextNodeType", "UpsampleNodeType",
        }, names);
    }

    [Fact]
    public void Discover_IsStableAndDeduplicatedAcrossAssemblies()
    {
        var assembly = typeof(StandardNodes).Assembly;
        var once = NodeDiscovery.Discover(assembly).Select(t => t.FullName).ToList();
        var twice = NodeDiscovery.Discover(assembly, assembly).Select(t => t.FullName).ToList();
        Assert.Equal(once, twice);
    }

    [Fact]
    public void StandardNodes_ContainsDiscoveredTypesPlusFamilies()
    {
        var registry = StandardNodes.Create();
        // 21 discovered + 6 values + 8 extents + 8 rasterize + 8 casts
        // + 5 value nodes auto-created by the [NodeFactory] enum factory (ImageFormat, UVMode,
        // TileSymmetry, TileScale and UpsampleMode appear on built-in node ports).
        Assert.Equal(21 + 6 + 8 + 8 + 8 + 5, registry.Count);
    }

    [Fact]
    public void Group_ComesFromTheNodeType()
    {
        var registry = StandardNodes.Create();
        Assert.Equal("Values", registry["value.int"].Group);
        Assert.Equal("Null Handling", registry["null.isnull"].Group);
        Assert.Equal("Null Handling", registry["null.coalesce"].Group);
        Assert.Equal("Meta", registry["meta.note"].Group);
        Assert.Equal("Battlezone", registry["battlezone.ter.import"].Group);
        Assert.Equal("Battlezone", registry["battlezone.upsample"].Group);
        Assert.Equal("Battlezone", registry["battlezone.ter.normal.decode"].Group);
        Assert.Equal("Extents", registry["extents.int16"].Group);
        Assert.Equal("Rasterize", registry["rasterize.int16"].Group);
        Assert.Equal("Image", registry["image.preview"].Group);
        Assert.Equal("Color", registry["color.split.rgb24"].Group);
        Assert.Equal("Cast", registry["cast.float32"].Group);
    }

    [Fact]
    public void ImagePreview_CapabilityIsExposedByTheNodeType()
    {
        var registry = StandardNodes.Create();
        Assert.True(registry["image.preview"] is IImagePreviewNodeType);
        Assert.Equal("image", ((IImagePreviewNodeType)registry["image.preview"]).ImageOutput);
        Assert.False(registry["image.save"] is IImagePreviewNodeType);
    }
}

/// <summary>A stand-in for a node type that lives in a plugin assembly.</summary>
[NodeExport]
public sealed class PluginNodeType : NodeType
{
    public PluginNodeType() : base("plugin.example") { }

    public override string Name => "Plugin Example";

    public override string Group => "Plugins";

    public override Node Create() => throw new NotSupportedException("The test plugin node is only registered, never run.");
}

public class PluginRegistrationTests
{
    [Fact]
    public void Nodes_FromAnExtraAssembly_AreRegistered()
    {
        var registry = StandardNodes.Create(typeof(PluginNodeType).Assembly);
        var type = registry["plugin.example"];
        Assert.Equal("Plugin Example", type.Name);
        Assert.Equal("Plugins", type.Group);
    }

    [Fact]
    public void Extra_Assembly_Nodes_DoNotLeakIntoTheBuiltinRegistry()
    {
        Assert.False(StandardNodes.Create().Contains("plugin.example"));
    }
}