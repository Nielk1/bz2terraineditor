using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class StandardNodesTests
{
    [Fact]
    public void Palette_KeepsPerTypeExtentsAndPreviewVariants()
    {
        var registry = StandardNodes.Create();
        var expected = new[]
        {
            "value.string", "value.int", "value.float", "value.double", "value.bool", "value.previewcolormode",
            "ter.import", "ter.export", "convert.height",
            "null.isnull", "null.coalesce",
            "extents.int8", "extents.int16", "extents.int32", "extents.uint8", "extents.uint32", "extents.uint4", "extents.float32", "extents.float64",
            "preview.int16", "preview.uint8", "preview.uint32", "preview.uint4", "preview.float32", "preview.float64",
        };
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