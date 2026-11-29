using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>The built-in node types available out of the box.</summary>
public static class StandardNodes
{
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

        // Extents (min/max) for comparable element types
        registry.Register(new ExtentsNodeType<Int16[,], Int16>("extents.int16"));
        registry.Register(new ExtentsNodeType<Int32[,], Int32>("extents.int32"));
        registry.Register(new ExtentsNodeType<float[,], float>("extents.float32"));
        registry.Register(new ExtentsNodeType<double[,], double>("extents.float64"));
        registry.Register(new ExtentsNodeType<UInt4[,], UInt4>("extents.uint4"));
        registry.Register(new ExtentsNodeType<UInt32[,], UInt32>("extents.uint32"));
        registry.Register(new ExtentsNodeType<Int8[,], Int8>("extents.int8"));
        registry.Register(new ExtentsNodeType<UInt8[,], UInt8>("extents.uint8"));

        // Channel previews
        registry.Register(new PreviewNodeType<Int16>("preview.int16"));
        registry.Register(new PreviewNodeType<float>("preview.float32"));
        registry.Register(new PreviewNodeType<double>("preview.float64"));
        registry.Register(new PreviewNodeType<UInt4>("preview.uint4"));
        registry.Register(new PreviewNodeType<UInt32>("preview.uint32"));
        registry.Register(new PreviewNodeType<UInt8>("preview.uint8"));

        return registry;
    }
}
