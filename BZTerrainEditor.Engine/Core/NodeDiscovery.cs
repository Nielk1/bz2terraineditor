using System.Reflection;

namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Finds node types to register by scanning assemblies for <c>[NodeExport]</c>-marked
/// <see cref="NodeType"/> classes. This keeps the registry decoupled from individual nodes: a
/// new node (built-in or plugin) enters the palette simply by existing, attributed, in a
/// scanned assembly. Parameterized families (Value, Extents, Rasterize, Cast) are not
/// discovered — their type arguments are supplied by the registering code (see StandardNodes).
/// </summary>
public static class NodeDiscovery
{
    /// <summary>
    /// The exported node types of the given assemblies (in the order given, stable within
    /// each), with duplicates removed.
    /// </summary>
    public static IEnumerable<Type> Discover(params Assembly[] assemblies)
    {
        if (assemblies is null) throw new ArgumentNullException(nameof(assemblies));
        var seen = new HashSet<Type>();
        foreach (var assembly in assemblies)
        {
            if (assembly is null) continue;

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                types = e.Types.Where(t => t is not null).Cast<Type>().ToArray();
            }

            foreach (var type in types.OrderBy(t => t.FullName, StringComparer.Ordinal))
                if (IsExportedNodeType(type) && seen.Add(type))
                    yield return type;
        }
    }

    private static bool IsExportedNodeType(Type type) =>
        type.IsClass && !type.IsAbstract && !type.IsGenericTypeDefinition &&
        typeof(NodeType).IsAssignableFrom(type) &&
        type.GetCustomAttribute<NodeExportAttribute>(inherit: false) is not null &&
        type.GetConstructor(Type.EmptyTypes) is not null;
}