using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class StandardNodesTests
{
    [Fact]
    public void Palette_KeepsPerTypeExtentsAndRasterizeVariants()
    {
        var registry = StandardNodes.Create();
        var expected = new List<string>
        {
            "value.string", "value.int", "value.float", "value.double", "value.bool", "value.previewcolormode",
            "value.imageformat", "value.upsamplemode", "value.uvmode", "value.tilesymmetry", "value.tilescale",
            "battlezone.ter.import", "battlezone.ter.export", "battlezone.upsample",
            "battlezone.ter.normal.decode", "battlezone.ter.normal.encode", "battlezone.ter.normal.generate",
            "null.isnull", "null.coalesce",
            "extents.int8", "extents.int16", "extents.int32", "extents.uint8", "extents.uint32", "extents.uint4", "extents.float32", "extents.float64",
            "rasterize.int8", "rasterize.int16", "rasterize.int32", "rasterize.uint8", "rasterize.uint32", "rasterize.uint4", "rasterize.float32", "rasterize.float64",
            "rasterize.rgb",
            "image.decompose", "image.preview", "image.save",
            "meta.note",
            "color.split.rgb24", "color.compose.rgb24",
            "color.split.rgba32", "color.compose.rgba32",
            "color.split.rgbf32", "color.compose.rgbf32",
            "color.split.rgbaf32", "color.compose.rgbaf32",
        };

        // One "To X" cast node per scalar element type ("cast." + short name).
        var shortNames = new Dictionary<Type, string>
        {
            [typeof(sbyte)] = "int8", [typeof(short)] = "int16", [typeof(int)] = "int32",
            [typeof(byte)] = "uint8", [typeof(uint)] = "uint32", [typeof(UInt4)] = "uint4",
            [typeof(float)] = "float32", [typeof(double)] = "float64",
        };
        foreach (var to in shortNames)
            expected.Add($"cast.{to.Value}");

        Assert.Equal(expected.OrderBy(x => x), registry.All.Select(t => t.Id).OrderBy(x => x));
    }

    [Fact]
    public void ExtentsVariants_TakeAndProduceComparableElementTypes()
    {
        var registry = StandardNodes.Create();
        var extents = registry["extents.uint4"];
        Assert.Equal(typeof(UInt4[,]), extents.Inputs[0].DataType);
        Assert.Equal(typeof(UInt4), extents.Outputs[0].DataType);
        Assert.Equal(typeof(UInt4), extents.Outputs[1].DataType);
    }
}