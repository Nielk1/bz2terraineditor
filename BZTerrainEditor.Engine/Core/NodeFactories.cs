using System.Reflection;

namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Drives type-triggered node registration (the <c>[NodeFactory]</c> "factory call cycles"):
/// every factory method in the given assemblies is invoked for each data type used on the ports
/// of the registered node types, and the pass repeats as long as newly introduced types keep
/// triggering new node types — a fixed point. This lets a plugin's node types trigger companion
/// nodes (its own, or another plugin's) without any registry-building code naming them.
/// </summary>
public static class NodeFactories
{
    /// <summary>Safety bound on factory cycles; well-behaved registries stabilise in one or two.</summary>
    private const int MaxCycles = 16;

    /// <summary>
    /// Runs every <c>[NodeFactory]</c> method found in <paramref name="assemblies"/> against the
    /// data types in use by <paramref name="registry"/> (each factory sees every type at most
    /// once), repeating until no new node types appear. A faulty factory is skipped rather than
    /// allowed to break the rest of the palette.
    /// </summary>
    public static void Apply(NodeRegistry registry, params Assembly[] assemblies)
    {
        if (registry is null) throw new ArgumentNullException(nameof(registry));
        var factories = Discover(assemblies ?? Array.Empty<Assembly>());
        if (factories.Count == 0) return;

        var processed = new HashSet<Type>();
        for (var cycle = 0; cycle < MaxCycles; cycle++)
        {
            var fresh = PortTypesInUse(registry).Where(type => processed.Add(type)).ToList();
            if (fresh.Count == 0)
                return;

            var before = registry.Count;
            foreach (var factory in factories)
                foreach (var type in fresh)
                    Invoke(factory, registry, type);
            if (registry.Count == before)
                return; // nothing new was registered -> the registry is stable
        }
    }

    /// <summary>The <c>[NodeFactory]</c> methods of the given assemblies, in a stable order (assemblies first).</summary>
    private static List<Action<NodeRegistry, Type>> Discover(Assembly[] assemblies)
    {
        var factories = new List<Action<NodeRegistry, Type>>();
        var seen = new HashSet<MethodBase>();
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
                foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (method.GetCustomAttribute<NodeFactoryAttribute>(inherit: false) is null) continue;
                    if (!IsFactorySignature(method) || !seen.Add(method)) continue;
                    factories.Add((registry, t) => method.Invoke(null, new object[] { registry, t }));
                }
        }
        return factories;
    }

    /// <summary>The exact contract a factory method must fulfil: <c>static void (NodeRegistry, Type)</c>.</summary>
    private static bool IsFactorySignature(MethodInfo method)
    {
        var parameters = method.GetParameters();
        return parameters.Length == 2
            && parameters[0].ParameterType == typeof(NodeRegistry)
            && parameters[1].ParameterType == typeof(Type)
            && method.ReturnType == typeof(void);
    }

    private static void Invoke(Action<NodeRegistry, Type> factory, NodeRegistry registry, Type type)
    {
        try
        {
            factory(registry, type);
        }
        catch
        {
            // A factory is a trigger, not a dependency: one that faults must not break the palette.
        }
    }

    /// <summary>
    /// Every data type used on the input/output ports of the registered node types — including the
    /// element type of array ports (a <c>UVMode[,]</c> port triggers factories for <c>UVMode</c>).
    /// Any-typed (<c>object</c>) ports carry no specific type and are skipped.
    /// </summary>
    private static IEnumerable<Type> PortTypesInUse(NodeRegistry registry)
    {
        var types = new HashSet<Type>();
        foreach (var nodeType in registry.All)
            foreach (var spec in nodeType.Inputs.Concat(nodeType.Outputs))
            {
                if (spec.DataType != typeof(object))
                    types.Add(spec.DataType);
                var element = spec.DataType.GetElementType();
                if (element is not null && element != typeof(object))
                    types.Add(element);
            }
        return types;
    }
}