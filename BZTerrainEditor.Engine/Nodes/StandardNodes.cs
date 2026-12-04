using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>The built-in node types available out of the box.</summary>
public static class StandardNodes
{
    /// <summary>The scalar element types the engine carries as data (heights, texture indices, info words).</summary>
    public static readonly IReadOnlyList<Type> ScalarElementTypes = new[]
    {
        typeof(Int8), typeof(Int16), typeof(Int32),
        typeof(UInt8), typeof(UInt32), typeof(UInt4),
        typeof(float), typeof(double),
    };

    /// <summary>The element types a Rasterize node can render (those that map sensibly onto 8-bit image pixels).</summary>
    public static readonly IReadOnlyList<Type> RasterElementTypes = new[]
    {
        typeof(Int16),
        typeof(UInt8), typeof(UInt32), typeof(UInt4),
        typeof(float), typeof(double),
    };

    public static NodeRegistry Create()
    {
        var registry = new NodeRegistry();

        // Values
        registry.Register(new ValueNodeType<string>("value.string"));
        registry.Register(new ValueNodeType<int>("value.int"));
        registry.Register(new ValueNodeType<float>("value.float"));
        registry.Register(new ValueNodeType<double>("value.double"));
        registry.Register(new ValueNodeType<bool>("value.bool"));
        registry.Register(new ValueNodeType<PreviewColorMode>("value.previewcolormode"));

        // Battlezone TER
        registry.Register(new TerImportNodeType());
        registry.Register(new TerExportNodeType());
        registry.Register(new HeightConvertNodeType());

        // Null handling (Any-typed: the concrete type is determined at run time by what's connected)
        registry.Register(new IsNullNodeType("null.isnull"));
        registry.Register(new CoalesceNodeType("null.coalesce"));

        // Extents (min/max) for each comparable scalar element type
        foreach (var element in ScalarElementTypes)
            if (typeof(IComparable).IsAssignableFrom(element))
                registry.Register(ExtentsNodeTypes.For(element));

        // Channel rasterizers for each rasterizable element type
        foreach (var element in RasterElementTypes)
            registry.Register(RasterizeNodeTypes.For(element));

        // Image viewing / saving
        registry.Register(new ImagePreviewNodeType());
        registry.Register(new SaveImageNodeType());

        return registry;
    }
}
