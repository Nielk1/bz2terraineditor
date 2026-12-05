namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Marks a concrete <see cref="NodeType"/> for registration by <see cref="NodeDiscovery"/>:
/// every attributed type in a scanned assembly (the engine's, or a plugin's) becomes part of
/// the node palette without any registry-building code naming it. Parameterized node families
/// do not use this — their type arguments are chosen by the registering code (StandardNodes).
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class NodeExportAttribute : Attribute { }