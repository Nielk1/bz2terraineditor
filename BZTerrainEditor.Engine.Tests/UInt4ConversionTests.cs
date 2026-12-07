using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using BZTerrainEditor.Engine.Workflow;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>
/// <see cref="UInt4"/> is a custom struct the BCL's <c>Convert.ChangeType</c> cannot target (it
/// routes through the <b>source</b>'s <c>IConvertible.ToType</c>, which only knows the built-in
/// TypeCodes — <c>ChangeType("7", typeof(UInt4))</c> throws even though UInt4 implements IConvertible).
/// The engine therefore routes every value conversion through <see cref="ValueConvert"/>, and UInt4
/// carries a <see cref="UInt4TypeConverter"/> for TypeDescriptor-based consumers. These tests pin
/// that bridge down at each layer.
/// </summary>
public class UInt4ConversionTests
{
    // ── Type-level API ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public void TryParse_TwoArg_MatchesBclShape()
    {
        Assert.True(UInt4.TryParse("7", out var v));
        Assert.Equal(new UInt4(7), v);
        Assert.False(UInt4.TryParse("16", out _));  // out of range
        Assert.False(UInt4.TryParse("abc", out _));
        Assert.False(UInt4.TryParse(null, out _));
    }

    [Fact]
    public void TypeDescriptor_BuildsAndRenders_Strings()
    {
        var conv = System.ComponentModel.TypeDescriptor.GetConverter(typeof(UInt4));
        Assert.IsType<UInt4TypeConverter>(conv);
        Assert.Equal(new UInt4(9), (UInt4)conv.ConvertFromInvariantString("9"));
        Assert.Equal("12", conv.ConvertToInvariantString(new UInt4(12)));
    }

    [Fact]
    public void Bcl_ChangeType_StillCannotTarget_UInt4()
    {
        // Documents the limitation that exists ValueConvert for. If the BCL ever gains custom-struct
        // targets, delete this test (ValueConvert's table-lookup path stays valid either way).
        Assert.ThrowsAny<Exception>(() => Convert.ChangeType("7", typeof(UInt4), System.Globalization.CultureInfo.InvariantCulture));
    }

    // ── ValueConvert: the engine's conversion bridge ────────────────────────────────────────────

    [Theory]
    [InlineData("0", 0)]
    [InlineData("7", 7)]
    [InlineData("15", 15)]
    public void ValueConvert_String_To_UInt4(string text, int expected)
    {
        object result = ValueConvert.Change(text, typeof(UInt4));
        Assert.IsType<UInt4>(result);
        Assert.Equal(new UInt4((byte)expected), (UInt4)result);
    }

    [Fact]
    public void ValueConvert_Int_To_UInt4()
    {
        object result = ValueConvert.Change(5, typeof(UInt4));
        Assert.IsType<UInt4>(result);
        Assert.Equal(new UInt4(5), (UInt4)result);
    }

    [Fact]
    public void ValueConvert_OutOfRange_UInt4_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => ValueConvert.Change("99", typeof(UInt4)));

    [Fact]
    public void ValueConvert_Array_To_UInt4_ElementWise()
    {
        var result = (UInt4[,])ValueConvert.Change(new byte[,] { { 1, 2 }, { 3, 4 } }, typeof(UInt4[,]))!;
        Assert.Equal(new UInt4(1), result[0, 0]);
        Assert.Equal(new UInt4(4), result[1, 1]);
    }

    [Fact]
    public void ValueConvert_StandardTypes_StillUseBcl()
    {
        Assert.Equal(42, ValueConvert.Change("42", typeof(int)));
        Assert.Equal("7", ValueConvert.Change(7, typeof(string)));
    }

    // ── Engine surfaces that used to fail on UInt4 ──────────────────────────────────────────────

    [Fact]
    public void NodeSetValue_Text_On_UInt4Slot_StoresUInt4()
    {
        // The path the GUI hits when the user types into a UInt4 slot (Node.SetValue).
        var node = StandardNodes.Create()["rasterize.uint4"].Create();
        node.SetValue("min", "7");
        Assert.Equal(new UInt4(7), (UInt4)node.GetRawValue("min")!);
    }

    [Fact]
    public void GetValue_Typed_ReadsSlotText_AsUInt4()
    {
        var node = StandardNodes.Create()["rasterize.uint4"].Create();
        node.SetValue("min", "7");
        Assert.Equal(new UInt4(7), node.GetValue<UInt4>("min"));
    }

    [Fact]
    public void Workflow_RoundTrips_UInt4_Parameters()
    {
        // Workflow load parses stored text back into the slot type — this threw InvalidCastException
        // for UInt4 before the conversion went through ValueConvert.
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var node = graph.AddNode(registry["rasterize.uint4"].Create());
        node.SetValue("min", "3");
        node.SetValue("max", "11");

        var json = WorkflowSerializer.Serialize(graph);
        var restored = WorkflowSerializer.Deserialize(json, StandardNodes.Create());

        var restoredNode = restored.Nodes.Single();
        Assert.Equal(new UInt4(3), restoredNode.GetValue<UInt4>("min"));
        Assert.Equal(new UInt4(11), restoredNode.GetValue<UInt4>("max"));
    }
}