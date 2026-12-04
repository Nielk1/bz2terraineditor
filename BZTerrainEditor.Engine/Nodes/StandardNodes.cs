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

        // Battlezone Combat Commander (TER files and their stored-normal packing)
        registry.Register(new TerImportNodeType());
        registry.Register(new TerExportNodeType());
        registry.Register(new HeightConvertNodeType());
        registry.Register(new NormalDecodeNodeType());
        registry.Register(new NormalEncodeNodeType());
        registry.Register(new NormalGenerateNodeType());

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

        // Color maps: split/compose the component channel maps
        registry.Register(new Rgb24SplitNodeType());
        registry.Register(new Rgb24ComposeNodeType());
        registry.Register(new Rgba32SplitNodeType());
        registry.Register(new Rgba32ComposeNodeType());
        registry.Register(new RgbF32SplitNodeType());
        registry.Register(new RgbF32ComposeNodeType());
        registry.Register(new RgbaF32SplitNodeType());
        registry.Register(new RgbaF32ComposeNodeType());

        // Casts between every pair of scalar element types (scalars and arrays of any rank)
        foreach (var from in ScalarElementTypes)
            foreach (var to in ScalarElementTypes)
                if (from != to)
                    registry.Register(CastNodeTypes.For(from, to));

        return registry;
    }
}
