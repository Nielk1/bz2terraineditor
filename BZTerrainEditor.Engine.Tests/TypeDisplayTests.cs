using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class TypeDisplayTests
{
    [Fact]
    public void Name_MapsClrAliasesToFriendlyNames()
    {
        Assert.Equal("Float32", TypeDisplay.Name(typeof(float)));
        Assert.Equal("Float64", TypeDisplay.Name(typeof(double)));
        Assert.Equal("Int16", TypeDisplay.Name(typeof(short)));
        Assert.Equal("UInt8", TypeDisplay.Name(typeof(byte)));
        Assert.Equal("Bool", TypeDisplay.Name(typeof(bool)));
        Assert.Equal("String", TypeDisplay.Name(typeof(string)));
        Assert.Equal("Int16[,]", TypeDisplay.Name(typeof(short[,])));
        Assert.Equal("UInt4", TypeDisplay.Name(typeof(UInt4)));
    }

    [Fact]
    public void GenericNodeNames_AreTypeSpecific()
    {
        var registry = StandardNodes.Create();
        Assert.Equal("Extents (Int16)", registry["extents.int16"].Name);
        Assert.Equal("Extents (Float32)", registry["extents.float32"].Name);
        Assert.Equal("Rasterize (Int16)", registry["rasterize.int16"].Name);
        Assert.Equal("Rasterize (Float32)", registry["rasterize.float32"].Name);
        Assert.Equal("Value (Float32)", registry["value.float"].Name);
        Assert.Equal("Value (String)", registry["value.string"].Name);
    }

    [Fact]
    public void DistinctGenericTypes_HaveDistinctNames()
    {
        var registry = StandardNodes.Create();
        Assert.NotEqual(registry["extents.int16"].Name, registry["extents.float32"].Name);
        Assert.NotEqual(registry["rasterize.uint4"].Name, registry["rasterize.uint32"].Name);
        Assert.NotEqual(registry["value.float"].Name, registry["value.double"].Name);
    }
}