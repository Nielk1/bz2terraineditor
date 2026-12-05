using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

/// <summary>
/// Null data must flow through the graph, not abort it: a TER Import's unused height output
/// (height16 for BZCC files, height32 for BZ2 files) is null by design, and every node in the
/// branch that carries it (Extents, Rasterize, Image Preview) has to emit a null output instead
/// of throwing — so a Coalesce node can select the branch that actually has data.
/// </summary>
public class NullFlowTests
{
    /// <summary>A source whose "value" output is null (like TER Import's unused height output).</summary>
    private static Node NullInt16Source(Graph graph)
        => graph.AddNode(new TestFunctionNodeType("test.nullint16", null,
            new[] { new PortSpec("value", typeof(Int16[,])) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = null })).Create());

    private static string FindTestFile(params string[] relativeParts)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "test");
            var full = Path.Combine(new[] { candidate }.Concat(relativeParts).ToArray());
            if (File.Exists(full))
                return full;
        }
        throw new FileNotFoundException($"test file not found: {string.Join('/', relativeParts)}");
    }

    [Fact]
    public async Task Extents_NullInput_EmitsNullMinMax_WithoutThrowing()
    {
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = NullInt16Source(graph);
        var extents = graph.AddNode(registry["extents.int16"].Create());
        graph.Connect(source.Output<Int16[,]>("value"), extents.Input<Int16[,]>("value"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullNodeAsync(extents); // throws if the node faults on the null input
        Assert.Null(evaluator.TryGetOutput(extents, "min"));
        Assert.Null(evaluator.TryGetOutput(extents, "max"));
    }

    [Fact]
    public async Task Extents_NullInput_FeedsRasterize_WhichEmitsNullImage_WithoutThrowing()
    {
        // The dead branch of the pipeline: null array -> Extents (null min/max) -> Rasterize (null image).
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = NullInt16Source(graph);
        var extents = graph.AddNode(registry["extents.int16"].Create());
        var rasterize = graph.AddNode(registry["rasterize.int16"].Create());
        graph.Connect(source.Output<Int16[,]>("value"), extents.Input<Int16[,]>("value"));
        graph.Connect(extents.Output<Int16>("min"), rasterize.Input<Int16>("min"));
        graph.Connect(extents.Output<Int16>("max"), rasterize.Input<Int16>("max"));
        graph.Connect(source.Output<Int16[,]>("value"), rasterize.Input<Int16[,]>("value"));

        var image = await new GraphEvaluator(graph).PullAsync<ImageMap8>(rasterize.Output<ImageMap8>("image"));
        Assert.Null(image);
    }

    [Fact]
    public async Task ImagePreview_NullImage_PassesNullThrough_WithoutThrowing()
    {
        // A null ImageMap8 (e.g. the dead branch of a rasterize pair) must pass through, not abort.
        var nullImage = new TestFunctionNodeType("test.nullimage", null,
            new[] { new PortSpec("value", typeof(ImageMap8)) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = null }));

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var source = graph.AddNode(nullImage.Create());
        var preview = graph.AddNode(registry["image.preview"].Create());
        graph.Connect(source.Output<ImageMap8>("value"), preview.Input<ImageMap8>("image"));

        var image = await new GraphEvaluator(graph).PullAsync<ImageMap8>(preview.Output<ImageMap8>("image"));
        Assert.Null(image);
    }

    /// <summary>
    /// Builds the reported pipeline for a TER file: Import -> (Extents + Rasterize) for both the
    /// Int16 and the float height -> Coalesce over the two images. Returns the Int16-branch image
    /// (pulled directly) and the coalesced result.
    /// </summary>
    private static async Task<(ImageMap8? int16Image, ImageMap8? floatImage, ImageMap8? coalesced)> RunImportPipeline(string file)
    {
        var registry = StandardNodes.Create();
        var graph = new Graph();
        var import = graph.AddNode(registry["battlezone.ter.import"].Create());
        import.SetValue("path", file);

        // Int16 branch.
        var ext16 = graph.AddNode(registry["extents.int16"].Create());
        var ras16 = graph.AddNode(registry["rasterize.int16"].Create());
        graph.Connect(import.Output<Int16[,]>("height16"), ext16.Input<Int16[,]>("value"));
        graph.Connect(ext16.Output<Int16>("min"), ras16.Input<Int16>("min"));
        graph.Connect(ext16.Output<Int16>("max"), ras16.Input<Int16>("max"));
        graph.Connect(import.Output<Int16[,]>("height16"), ras16.Input<Int16[,]>("value"));

        // Float branch.
        var ext32 = graph.AddNode(registry["extents.float32"].Create());
        var ras32 = graph.AddNode(registry["rasterize.float32"].Create());
        graph.Connect(import.Output<float[,]>("height32"), ext32.Input<float[,]>("value"));
        graph.Connect(ext32.Output<float>("min"), ras32.Input<float>("min"));
        graph.Connect(ext32.Output<float>("max"), ras32.Input<float>("max"));
        graph.Connect(import.Output<float[,]>("height32"), ras32.Input<float[,]>("value"));

        var coalesce = graph.AddNode(registry["null.coalesce"].Create());
        graph.Connect(ras16.Output<ImageMap8>("image"), coalesce.Input<object>("value"));
        graph.Connect(ras32.Output<ImageMap8>("image"), coalesce.Input<object>("fallback"));

        var evaluator = new GraphEvaluator(graph);
        var int16Image = await evaluator.PullAsync<ImageMap8>(ras16.Output<ImageMap8>("image"));
        var floatImage = await evaluator.PullAsync<ImageMap8>(ras32.Output<ImageMap8>("image"));
        var coalesced = await evaluator.PullAsync<object>(coalesce.Output<object>("value")) as ImageMap8;
        return (int16Image, floatImage, coalesced);
    }

    [Fact]
    public async Task Import_BZ2_NullFloatBranch_CoalesceYieldsInt16Image()
    {
        // BZ2 file: height16 has data, height32 is null — the null branch must not abort the run.
        var (int16Image, floatImage, coalesced) = await RunImportPipeline(FindTestFile("TERR 3", "river.ter"));

        Assert.NotNull(int16Image);
        Assert.Null(floatImage);
        Assert.NotNull(coalesced);
        Assert.Same(int16Image, coalesced); // coalesce picked the branch that has data
    }

    [Fact]
    public async Task Import_BZCC_NullInt16Branch_CoalesceYieldsFloatImage()
    {
        // BZCC file: height32 has data, height16 is null — mirror of the BZ2 case.
        var (int16Image, floatImage, coalesced) = await RunImportPipeline(FindTestFile("TERR 5", "hotshot.ter"));

        Assert.Null(int16Image);
        Assert.NotNull(floatImage);
        Assert.NotNull(coalesced);
        Assert.Same(floatImage, coalesced); // coalesce fell back to the branch that has data
    }
}