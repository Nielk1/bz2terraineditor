using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>The rasterizer family: one per countable element type, the 3-channel RGB rasterizer, and the image decomposer.</summary>
public class RasterizeNodesTests
{
    /// <summary>A source node emitting a fixed 2D array on its "value" output.</summary>
    private static Node Source2D<T>(string id, T[,] data)
        => new TestFunctionNodeType(id, null,
            new[] { new PortSpec("value", typeof(T[,])) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = data })).Create();

    /// <summary>A source node with an object-typed "value" output carrying a boxed value (or null).</summary>
    private static Node Source(string id, object? value)
        => new TestFunctionNodeType(id, null,
            new[] { new PortSpec("value", typeof(object)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = value })).Create();

    /// <summary>A source node with an ImageMap8 "image" output.</summary>
    private static Node ImageSource(string id, ImageMap8? image)
        => new TestFunctionNodeType(id, null,
            new[] { new PortSpec("image", typeof(ImageMap8)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = image })).Create();

    private static async Task<ImageMap8> RenderAsync<T>(string rasterizeId, T[,] data)
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var source = graph.AddNode(Source2D<T>("test.ras-src", data));
        var rasterize = graph.AddNode(registry[rasterizeId].Create());
        graph.Connect(source.Output<T[,]>("value"), rasterize.Input<T[,]>("value"));
        return await new GraphEvaluator(graph).PullAsync<ImageMap8>(rasterize.Output<ImageMap8>("image"));
    }

    private static Graph RgbGraph(object? r, object? g, object? b, out Node rasterize)
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        rasterize = graph.AddNode(registry["rasterize.rgb"].Create());
        graph.Connect(graph.AddNode(Source("test.rgb-r", r)).Output<object>("value"), rasterize.Input<object>("r"));
        graph.Connect(graph.AddNode(Source("test.rgb-g", g)).Output<object>("value"), rasterize.Input<object>("g"));
        graph.Connect(graph.AddNode(Source("test.rgb-b", b)).Output<object>("value"), rasterize.Input<object>("b"));
        return graph;
    }

    [Fact]
    public void EveryCountableType_HasARasterizerWithTypedPorts()
    {
        var registry = StandardNodes.Create();
        var cases = new (string Id, Type Element)[]
        {
            ("rasterize.int8", typeof(sbyte)), ("rasterize.int16", typeof(short)), ("rasterize.int32", typeof(int)),
            ("rasterize.uint8", typeof(byte)), ("rasterize.uint32", typeof(uint)), ("rasterize.uint4", typeof(UInt4)),
            ("rasterize.float32", typeof(float)), ("rasterize.float64", typeof(double)),
        };
        foreach (var (id, element) in cases)
        {
            Assert.True(registry.Contains(id), $"missing {id}");
            var inputs = registry[id].Inputs;
            Assert.Equal(element.MakeArrayType(2), inputs.Single(p => p.Name == "value").DataType);
            Assert.Equal(element, inputs.Single(p => p.Name == "min").DataType);
            Assert.Equal(element, inputs.Single(p => p.Name == "max").DataType);
            Assert.Equal(typeof(ImageMap8), registry[id].Outputs.Single(o => o.Name == "image").DataType);
        }
    }

    [Fact]
    public async Task AllEightTypes_RenderMinMaxToBlackWhite()
    {
        async Task Check<T>(string id, T[,] data)
        {
            var image = await RenderAsync(id, data);
            Assert.Equal("gray8", image.Format);
            Assert.Equal(0, image.Pixels[0]);            // min -> black
            Assert.InRange(image.Pixels[1], 127, 128);   // mid -> ~half
            Assert.Equal(255, image.Pixels[2]);           // max -> white
        }
        await Check("rasterize.int8", new sbyte[,] { { 0, 1, 2 } });
        await Check("rasterize.int16", new short[,] { { 0, 1000, 2000 } });
        await Check("rasterize.int32", new int[,] { { 0, 1_000_000, 2_000_000 } });
        await Check("rasterize.uint8", new byte[,] { { 0, 128, 255 } });
        await Check("rasterize.uint32", new uint[,] { { 0, 1_000_000, 2_000_000 } });
        await Check("rasterize.uint4", new UInt4[,] { { new UInt4(0), new UInt4(7), new UInt4(14) } });
        await Check("rasterize.float32", new float[,] { { 0f, 1f, 2f } });
        await Check("rasterize.float64", new double[,] { { 0, 1, 2 } });
    }

    [Fact]
    public async Task Rgb_ThreeByteChannels_ProducesExactPixels()
    {
        var graph = RgbGraph(new byte[,] { { 255, 0 } }, new byte[,] { { 10, 20 } }, new byte[,] { { 1, 2 } }, out var rasterize);
        rasterize.SetValue("min", 0.0); // shared 0-255 range: byte channels pass through untouched
        rasterize.SetValue("max", 255.0);
        var image = await new GraphEvaluator(graph).PullAsync<ImageMap8>(rasterize.Output<ImageMap8>("image"));
        Assert.Equal("rgb24", image.Format);
        Assert.Equal(new byte[] { 255, 10, 1, 0, 20, 2 }, image.Pixels);
    }

    [Fact]
    public async Task Rgb_MixedTypes_EachChannelAutoScalesToFullRange()
    {
        // Different element type (and range) per channel; each must end up spanning 0..255 on its own.
        var graph = RgbGraph(
            new sbyte[,] { { 0, 1 } },
            new float[,] { { 0f, 1000f } },
            new UInt4[,] { { new UInt4(0), new UInt4(15) } },
            out var rasterize);
        var image = await new GraphEvaluator(graph).PullAsync<ImageMap8>(rasterize.Output<ImageMap8>("image"));
        Assert.Equal(new byte[] { 0, 0, 0, 255, 255, 255 }, image.Pixels);
    }

    [Fact]
    public async Task Rgb_SharedMinMaxClampsOutOfRangeValues()
    {
        var channel = new byte[,] { { 0, 5, 10, 20 } };
        var graph = RgbGraph(channel, channel, channel, out var rasterize);
        rasterize.SetValue("min", 0.0);
        rasterize.SetValue("max", 10.0);
        var image = await new GraphEvaluator(graph).PullAsync<ImageMap8>(rasterize.Output<ImageMap8>("image"));
        Assert.Equal(new byte[] { 0, 0, 0, 127, 127, 127, 255, 255, 255, 255, 255, 255 }, image.Pixels);
    }

    [Fact]
    public async Task Rgb_MissingChannel_IsNulled()
    {
        var graph = RgbGraph(new byte[,] { { 1, 2 } }, null, new byte[,] { { 3, 4 } }, out var rasterize);
        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(rasterize);
        Assert.Null(evaluator.TryGetOutput(rasterize, "image"));
        Assert.Equal(NodeStatus.Nulled, rasterize.Status);
    }

    [Fact]
    public async Task Rgb_ScalarChannel_IsNulled()
    {
        var graph = RgbGraph(42, new byte[,] { { 1 } }, new byte[,] { { 1 } }, out var rasterize);
        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullNodeAsync(rasterize));
        Assert.Equal(NodeStatus.Nulled, rasterize.Status); // an unusable input is a soft fault in this engine
        var nce = Assert.IsType<NodeConfigurationException>(ex);
        Assert.Contains("'r'", nce.Message);
        Assert.Contains("Int32", nce.Message);
    }

    [Fact]
    public async Task Rgb_NonCountableChannel_IsNulled()
    {
        var graph = RgbGraph(new bool[,] { { true } }, new byte[,] { { 1 } }, new byte[,] { { 1 } }, out var rasterize);
        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullNodeAsync(rasterize));
        Assert.Equal(NodeStatus.Nulled, rasterize.Status);
        var nce = Assert.IsType<NodeConfigurationException>(ex);
        Assert.Contains("'r'", nce.Message);
        Assert.Contains("2D array", nce.Message);
    }

    [Fact]
    public async Task Rgb_SizeMismatch_IsNulled()
    {
        var graph = RgbGraph(new byte[,] { { 1, 2 } }, new byte[,] { { 1 } }, new byte[,] { { 1 } }, out var rasterize);
        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullNodeAsync(rasterize));
        Assert.Equal(NodeStatus.Nulled, rasterize.Status);
        Assert.Contains("same size", Assert.IsType<NodeConfigurationException>(ex).Message);
    }

    private static Graph DecomposeGraph(ImageMap8? image, out Node decompose)
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        decompose = graph.AddNode(registry["image.decompose"].Create());
        graph.Connect(graph.AddNode(ImageSource("test.img-src", image)).Output<ImageMap8>("image"), decompose.Input<ImageMap8>("image"));
        return graph;
    }

    [Fact]
    public async Task Decompose_SplitsRgb24IntoByteChannels()
    {
        var graph = DecomposeGraph(new ImageMap8(2, 1, new byte[] { 10, 20, 30, 40, 50, 60 }, "rgb24"), out var decompose);
        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(decompose);
        var r = Assert.IsType<byte[,]>(evaluator.TryGetOutput(decompose, "r"));
        var g = Assert.IsType<byte[,]>(evaluator.TryGetOutput(decompose, "g"));
        var b = Assert.IsType<byte[,]>(evaluator.TryGetOutput(decompose, "b"));
        Assert.Equal((10, 40), (r[0, 0], r[0, 1]));
        Assert.Equal((20, 50), (g[0, 0], g[0, 1]));
        Assert.Equal((30, 60), (b[0, 0], b[0, 1]));
    }

    [Fact]
    public async Task Decompose_GreyImage_IsNulled()
    {
        var graph = DecomposeGraph(new ImageMap8(1, 1, new byte[] { 123 }, "gray8"), out var decompose);
        var ex = await Record.ExceptionAsync(async () => await new GraphEvaluator(graph).PullNodeAsync(decompose));
        Assert.Equal(NodeStatus.Nulled, decompose.Status);
        Assert.Contains("rgb24", Assert.IsType<NodeConfigurationException>(ex).Message);
    }

    [Fact]
    public async Task Decompose_NullImage_IsNulled()
    {
        var graph = DecomposeGraph(null, out var decompose);
        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(decompose);
        Assert.Null(evaluator.TryGetOutput(decompose, "r"));
        Assert.Null(evaluator.TryGetOutput(decompose, "b"));
        Assert.Equal(NodeStatus.Nulled, decompose.Status);
    }

    [Fact]
    public async Task Decompose_ThenRgbRasterize_RoundTrips()
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var decompose = graph.AddNode(registry["image.decompose"].Create());
        var rgb = graph.AddNode(registry["rasterize.rgb"].Create());
        rgb.SetValue("min", 0.0); // shared 0-255 range: the decomposed bytes pass through untouched
        rgb.SetValue("max", 255.0);
        var original = new ImageMap8(2, 1, new byte[] { 10, 20, 30, 40, 50, 60 }, "rgb24");
        graph.Connect(graph.AddNode(ImageSource("test.img-src", original)).Output<ImageMap8>("image"), decompose.Input<ImageMap8>("image"));
        graph.Connect(decompose.Output<byte[,]>("r"), rgb.Input<object>("r"));
        graph.Connect(decompose.Output<byte[,]>("g"), rgb.Input<object>("g"));
        graph.Connect(decompose.Output<byte[,]>("b"), rgb.Input<object>("b"));
        var image = await new GraphEvaluator(graph).PullAsync<ImageMap8>(rgb.Output<ImageMap8>("image"));
        Assert.Equal("rgb24", image.Format);
        Assert.Equal(original.Pixels, image.Pixels);
    }
}