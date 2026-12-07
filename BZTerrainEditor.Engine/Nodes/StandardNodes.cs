using System.Reflection;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>
/// The built-in node set. Singleton node types are found by reflection (<c>[NodeExport]</c>,
/// see <see cref="NodeDiscovery"/>) — adding a node never requires touching this class.
/// Parameterized families (Value, Extents, Rasterize, Cast) are created here because their
/// type arguments are data, which reflection cannot infer.
/// </summary>
public static class StandardNodes
{
    /// <summary>The scalar element types the engine carries as data (heights, texture indices, info words).</summary>
    public static readonly IReadOnlyList<Type> ScalarElementTypes = new[]
    {
        typeof(Int8), typeof(Int16), typeof(Int32),
        typeof(UInt8), typeof(UInt32), typeof(UInt4),
        typeof(float), typeof(double),
    };

    /// <summary>The element types a Rasterize node can render — all of the countable scalar element types.</summary>
    public static readonly IReadOnlyList<Type> RasterElementTypes = new[]
    {
        typeof(Int8), typeof(Int16), typeof(Int32),
        typeof(UInt8), typeof(UInt32), typeof(UInt4),
        typeof(float), typeof(double),
    };

    /// <summary>The constant value types offered as Value nodes, with their stable ids.</summary>
    public static readonly IReadOnlyList<(Type Value, string Id)> ValueFamilies = new (Type, string)[]
    {
        (typeof(string), "value.string"),
        (typeof(int), "value.int"),
        (typeof(float), "value.float"),
        (typeof(double), "value.double"),
        (typeof(bool), "value.bool"),
        (typeof(PreviewColorMode), "value.previewcolormode"),
    };

    /// <summary>
    /// Creates the built-in registry: every <c>[NodeExport]</c> node type in the engine assembly,
    /// plus the parameterized families. Extra assemblies (e.g. plugin DLLs) may be passed to
    /// register their exported node types alongside the built-ins.
    /// </summary>
    public static NodeRegistry Create(params Assembly[] additionalAssemblies)
    {
        var registry = new NodeRegistry();

        // Built-ins first: on id clashes the engine's type wins.
        var assemblies = new[] { typeof(StandardNodes).Assembly }
            .Concat(additionalAssemblies ?? Array.Empty<Assembly>())
            .Where(a => a is not null)
            .Distinct()
            .ToArray();
        foreach (var type in NodeDiscovery.Discover(assemblies))
            registry.Register((NodeType)Activator.CreateInstance(type)!);

        // Parameterized families (reflection cannot choose their type arguments).
        // Note: Activator.CreateInstance never binds optional constructor parameters, so each
        // instantiated type must offer a constructor whose arity matches the arguments given.
        foreach (var (value, id) in ValueFamilies)
            registry.Register((NodeType)Activator.CreateInstance(typeof(ValueNodeType<>).MakeGenericType(value), id)!);

        // Extents (min/max) for each comparable scalar element type.
        foreach (var element in ScalarElementTypes)
            if (typeof(IComparable).IsAssignableFrom(element))
                registry.Register(ExtentsNodeTypes.For(element));

        // Channel rasterizers for each rasterizable element type.
        foreach (var element in RasterElementTypes)
            registry.Register(RasterizeNodeTypes.For(element));

        // Casts: one "To X" node per scalar element type (Any in; X — or an X array — out).
        foreach (var to in ScalarElementTypes)
            registry.Register(CastNodeTypes.For(to));

        // Type-triggered factories: node types that use data types on their ports can trigger the
        // creation of companion nodes (e.g. an enum gets a value node), iterating to a fixed point.
        NodeFactories.Apply(registry, assemblies);

        return registry;
    }
}
