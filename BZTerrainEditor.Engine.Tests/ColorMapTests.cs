using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>The color map types (UInt8/Float32 RGB and RGBA) and the nodes that split/compose their channel maps.</summary>
public class ColorMapTests
{
    [Fact]
    public void MapRecords_ValidatePayloadLength()
    {
        Assert.Throws<ArgumentException>(() => new ColorMapRgbF32(2, 2, new float[5]));
        Assert.Throws<ArgumentException>(() => new ColorMapRgba32(2, 2, new byte[7]));
        Assert.Throws<ArgumentException>(() => new ColorMapRgbaF32(2, 2, new float[9]));
        Assert.Throws<ArgumentException>(() => new ColorMapRgb24(2, 2, new byte[5]));

        Assert.Equal(12, new ColorMapRgbF32(2, 2, new float[12]).Rgb.Length);
        Assert.Equal(16, new ColorMapRgba32(2, 2, new byte[16]).Rgba.Length);
        Assert.Equal(16, new ColorMapRgbaF32(2, 2, new float[16]).Rgba.Length);
    }

    private static ValueTask<IReadOnlyDictionary<string, object?>> Value(string name, object? value)
        => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { [name] = value });

    [Fact]
    public async Task Rgb24_SplitThenCompose_RoundTrips()
    {
        byte[] rgb = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110, 120 }; // 2x2
        var map = new ColorMapRgb24(2, 2, rgb);

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(new TestFunctionNodeType("test.rgb24", null,
            new[] { new PortSpec("color", typeof(ColorMapRgb24)) }, (ctx, ct) => Value("color", map)).Create());
        var split = graph.AddNode(registry["color.split.rgb24"].Create());
        var compose = graph.AddNode(registry["color.compose.rgb24"].Create());
        graph.Connect(source.Output<ColorMapRgb24>("color"), split.Input<ColorMapRgb24>("color"));
        graph.Connect(split.Output<byte[,]>("r"), compose.Input<byte[,]>("r"));
        graph.Connect(split.Output<byte[,]>("g"), compose.Input<byte[,]>("g"));
        graph.Connect(split.Output<byte[,]>("b"), compose.Input<byte[,]>("b"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(split);
        Assert.Equal(10, ((byte[,])evaluator.TryGetOutput(split, "r")!)[0, 0]); // first pixel's red
        var roundTripped = (ColorMapRgb24)await evaluator.PullAsync<ColorMapRgb24>(compose.Output<ColorMapRgb24>("color"));
        Assert.Equal(rgb, roundTripped.Rgb);
    }

    [Fact]
    public async Task Rgba32_SplitThenCompose_RoundTrips()
    {
        byte[] rgba = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 }; // 2x2
        var map = new ColorMapRgba32(2, 2, rgba);

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(new TestFunctionNodeType("test.rgba32", null,
            new[] { new PortSpec("color", typeof(ColorMapRgba32)) }, (ctx, ct) => Value("color", map)).Create());
        var split = graph.AddNode(registry["color.split.rgba32"].Create());
        var compose = graph.AddNode(registry["color.compose.rgba32"].Create());
        graph.Connect(source.Output<ColorMapRgba32>("color"), split.Input<ColorMapRgba32>("color"));
        graph.Connect(split.Output<byte[,]>("r"), compose.Input<byte[,]>("r"));
        graph.Connect(split.Output<byte[,]>("g"), compose.Input<byte[,]>("g"));
        graph.Connect(split.Output<byte[,]>("b"), compose.Input<byte[,]>("b"));
        graph.Connect(split.Output<byte[,]>("a"), compose.Input<byte[,]>("a"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(split);
        Assert.Equal(16, ((byte[,])evaluator.TryGetOutput(split, "a")!)[1, 1]); // last pixel's alpha
        var roundTripped = (ColorMapRgba32)await evaluator.PullAsync<ColorMapRgba32>(compose.Output<ColorMapRgba32>("color"));
        Assert.Equal(rgba, roundTripped.Rgba);
    }

    [Fact]
    public async Task RgbF32_SplitThenCompose_RoundTrips()
    {
        float[] rgb = { 0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f, 0.9f, 1.0f, 0.5f, 0.25f }; // 2x2
        var map = new ColorMapRgbF32(2, 2, rgb);

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(new TestFunctionNodeType("test.rgbf32", null,
            new[] { new PortSpec("color", typeof(ColorMapRgbF32)) }, (ctx, ct) => Value("color", map)).Create());
        var split = graph.AddNode(registry["color.split.rgbf32"].Create());
        var compose = graph.AddNode(registry["color.compose.rgbf32"].Create());
        graph.Connect(source.Output<ColorMapRgbF32>("color"), split.Input<ColorMapRgbF32>("color"));
        graph.Connect(split.Output<float[,]>("r"), compose.Input<float[,]>("r"));
        graph.Connect(split.Output<float[,]>("g"), compose.Input<float[,]>("g"));
        graph.Connect(split.Output<float[,]>("b"), compose.Input<float[,]>("b"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(split);
        Assert.Equal(0.6f, ((float[,])evaluator.TryGetOutput(split, "b")!)[0, 1]); // first row, second pixel
        var roundTripped = (ColorMapRgbF32)await evaluator.PullAsync<ColorMapRgbF32>(compose.Output<ColorMapRgbF32>("color"));
        Assert.Equal(rgb, roundTripped.Rgb);
    }

    [Fact]
    public async Task RgbaF32_SplitThenCompose_RoundTrips()
    {
        float[] rgba = { 0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f, 0.9f, 0.8f, 0.7f, 0.6f, 0.5f, 0.4f, 0.3f, 0.2f }; // 2x2
        var map = new ColorMapRgbaF32(2, 2, rgba);

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(new TestFunctionNodeType("test.rgbaF32", null,
            new[] { new PortSpec("color", typeof(ColorMapRgbaF32)) }, (ctx, ct) => Value("color", map)).Create());
        var split = graph.AddNode(registry["color.split.rgbaf32"].Create());
        var compose = graph.AddNode(registry["color.compose.rgbaf32"].Create());
        graph.Connect(source.Output<ColorMapRgbaF32>("color"), split.Input<ColorMapRgbaF32>("color"));
        graph.Connect(split.Output<float[,]>("r"), compose.Input<float[,]>("r"));
        graph.Connect(split.Output<float[,]>("g"), compose.Input<float[,]>("g"));
        graph.Connect(split.Output<float[,]>("b"), compose.Input<float[,]>("b"));
        graph.Connect(split.Output<float[,]>("a"), compose.Input<float[,]>("a"));

        var roundTripped = (ColorMapRgbaF32)await new GraphEvaluator(graph).PullAsync<ColorMapRgbaF32>(compose.Output<ColorMapRgbaF32>("color"));
        Assert.Equal(rgba, roundTripped.Rgba);
    }

    [Fact]
    public async Task Compose_MismatchedChannelSizes_Fails()
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var red = graph.AddNode(new TestFunctionNodeType("test.red", null,
            new[] { new PortSpec("r", typeof(byte[,])) }, (ctx, ct) => Value("r", new byte[2, 2])).Create());
        var green = graph.AddNode(new TestFunctionNodeType("test.green", null,
            new[] { new PortSpec("g", typeof(byte[,])) }, (ctx, ct) => Value("g", new byte[2, 3])).Create());
        var blue = graph.AddNode(new TestFunctionNodeType("test.blue", null,
            new[] { new PortSpec("b", typeof(byte[,])) }, (ctx, ct) => Value("b", new byte[2, 3])).Create());
        var compose = graph.AddNode(registry["color.compose.rgb24"].Create());
        graph.Connect(red.Output<byte[,]>("r"), compose.Input<byte[,]>("r"));
        graph.Connect(green.Output<byte[,]>("g"), compose.Input<byte[,]>("g"));
        graph.Connect(blue.Output<byte[,]>("b"), compose.Input<byte[,]>("b"));

        var evaluator = new GraphEvaluator(graph);
        await Assert.ThrowsAsync<NodeConfigurationException>(async () => await evaluator.PullNodeAsync(compose));
    }

    [Fact]
    public async Task Split_NullInput_EmitsNullChannels_WithoutThrowing()
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(new TestFunctionNodeType("test.nullcolor", null,
            new[] { new PortSpec("color", typeof(ColorMapRgbF32)) }, (ctx, ct) => Value("color", null)).Create());
        var split = graph.AddNode(registry["color.split.rgbf32"].Create());
        graph.Connect(source.Output<ColorMapRgbF32>("color"), split.Input<ColorMapRgbF32>("color"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(split);
        Assert.Null(evaluator.TryGetOutput(split, "r"));
        Assert.Null(evaluator.TryGetOutput(split, "g"));
        Assert.Null(evaluator.TryGetOutput(split, "b"));
    }

    [Fact]
    public void Color_Names()
    {
        var registry = StandardNodes.Create();
        Assert.Equal("Split UInt8 RGB", registry["color.split.rgb24"].Name);
        Assert.Equal("Compose UInt8 RGB", registry["color.compose.rgb24"].Name);
        Assert.Equal("Split UInt8 RGBA", registry["color.split.rgba32"].Name);
        Assert.Equal("Compose UInt8 RGBA", registry["color.compose.rgba32"].Name);
        Assert.Equal("Split Float32 RGB", registry["color.split.rgbf32"].Name);
        Assert.Equal("Compose Float32 RGB", registry["color.compose.rgbf32"].Name);
        Assert.Equal("Split Float32 RGBA", registry["color.split.rgbaf32"].Name);
        Assert.Equal("Compose Float32 RGBA", registry["color.compose.rgbaf32"].Name);
    }
}