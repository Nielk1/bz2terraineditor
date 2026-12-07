using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>
/// The type-triggered factory mechanism ("factory call cycles"): a data type used on a node's ports
/// triggers the creation of companion node types, iterating to a fixed point — across assemblies,
/// so one plugin's node types can trigger another plugin's factories.
/// </summary>
public class NodeFactoriesTests
{
    // ── "Plugin" fixtures: the test assembly plays the role of a plugin assembly. ──

    public enum PluginColor { Red, Green, Blue }
    public enum PluginSize { Small, Large }

    /// <summary>A discovered node that uses <see cref="PluginColor"/> on its ports — the trigger.</summary>
    [NodeExport]
    public sealed class PluginColorNodeType : NodeType
    {
        public PluginColorNodeType() : base("plugin.color") { }
        public override string Name => "Plugin Color";
        public override IReadOnlyList<PortSpec> Inputs { get; } = new[] { new PortSpec("color", typeof(PluginColor)) };
        public override IReadOnlyList<PortSpec> Outputs { get; } = new[] { new PortSpec("color", typeof(PluginColor)) };
        public override Node Create() => throw new NotSupportedException("Test fixture: only registered, never run.");
    }

    /// <summary>Created when PluginColor appears; exposes PluginSize — the next link in the chain.</summary>
    public sealed class PluginSizerNodeType : NodeType
    {
        public PluginSizerNodeType() : base("plugin.sizer") { }
        public override string Name => "Plugin Sizer";
        public override IReadOnlyList<PortSpec> Inputs { get; } = new[] { new PortSpec("size", typeof(PluginSize)) };
        public override Node Create() => throw new NotSupportedException("Test fixture: only registered, never run.");
    }

    /// <summary>Created when PluginSize appears — only reachable on a second factory cycle.</summary>
    public sealed class PluginSizerUserNodeType : NodeType
    {
        public PluginSizerUserNodeType() : base("plugin.sizeruser") { }
        public override string Name => "Plugin Sizer User";
        public override IReadOnlyList<PortSpec> Outputs { get; } = new[] { new PortSpec("user", typeof(PluginSize)) };
        public override Node Create() => throw new NotSupportedException("Test fixture: only registered, never run.");
    }

    [NodeFactory]
    public static void RegisterSizerForColor(NodeRegistry registry, Type type)
    {
        if (type != typeof(PluginColor) || registry.Contains("plugin.sizer")) return;
        registry.Register(new PluginSizerNodeType());
    }

    [NodeFactory]
    public static void RegisterSizerUserForSize(NodeRegistry registry, Type type)
    {
        if (type != typeof(PluginSize) || registry.Contains("plugin.sizeruser")) return;
        registry.Register(new PluginSizerUserNodeType());
    }

    [NodeFactory]
    public static void BrokenFactory(NodeRegistry registry, Type type)
    {
        if (type != typeof(PluginColor)) return;
        throw new InvalidOperationException("A factory that must not break the palette.");
    }

    // ── Tests ──

    [Fact]
    public void BuiltinEnumsOnPorts_GetValueNodes()
    {
        var registry = StandardNodes.Create();
        // UVMode & co. appear (as UVMode[,]) on the TER import/export ports -> value nodes are created.
        Assert.True(registry.Contains("value.uvmode"));
        Assert.True(registry.Contains("value.tilesymmetry"));
        Assert.True(registry.Contains("value.tilescale"));

        var uvmode = registry["value.uvmode"];
        Assert.Equal(typeof(UVMode), uvmode.Inputs[0].DataType);
        Assert.Equal(typeof(UVMode), uvmode.Outputs[0].DataType);
        // and it carries the enum editor, like the other value nodes.
        Assert.IsType<EnumEditor>(uvmode.Inputs[0].Editor);
    }

    [Fact]
    public void PluginType_OnAPort_TriggersCompanionNodesAcrossCycles()
    {
        var pluginAssembly = typeof(PluginColorNodeType).Assembly;
        var registry = StandardNodes.Create(pluginAssembly);

        // Cycle 1: PluginColor (on plugin.color's ports) triggers:
        Assert.True(registry.Contains("plugin.sizer")); // a factory in the "plugin" assembly
        Assert.True(registry.Contains("value.plugincolor")); // the engine's built-in enum factory

        // Cycle 2: plugin.sizer exposes PluginSize -> triggers only on a later cycle:
        Assert.True(registry.Contains("plugin.sizeruser"));
        Assert.True(registry.Contains("value.pluginsize"));
    }

    [Fact]
    public void BrokenFactory_DoesNotBreakTheRest()
    {
        var registry = StandardNodes.Create(typeof(PluginColorNodeType).Assembly);
        // The throwing factory above runs for PluginColor; the other factories must still have run.
        Assert.True(registry.Contains("plugin.sizer"));
        Assert.True(registry.Contains("value.plugincolor"));
        Assert.True(registry.Contains("plugin.sizeruser"));
    }

    [Fact]
    public void FactoryCreatedNodes_DoNotLeakIntoTheBuiltinRegistry()
    {
        var registry = StandardNodes.Create(); // engine assembly only
        Assert.False(registry.Contains("plugin.color"));
        Assert.False(registry.Contains("value.plugincolor"));
        Assert.False(registry.Contains("plugin.sizer"));
    }
}