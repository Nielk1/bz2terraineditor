namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Marks a static method as a type-triggered node registration factory. The method must have the
/// signature <c>static void Name(NodeRegistry registry, Type type)</c>. When a registry is built
/// (<see cref="NodeFactories.Apply"/>, which <c>StandardNodes.Create</c> runs), the method is
/// invoked for every data type used on the ports of the node types registered so far — and again
/// for any new types that those calls introduce, until the registry stabilises (a fixed-point
/// loop). This is how a node type can *trigger* the creation of companion node types: a plugin
/// enum that appears on a node's port automatically gains, e.g., a matching value node. Factories
/// run across assemblies, so one plugin's node types can trigger another plugin's factories.
/// </summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class NodeFactoryAttribute : Attribute { }