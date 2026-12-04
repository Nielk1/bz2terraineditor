using Bz2TerFile;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.Nodes;
using BZTerrainEditor.Engine.Types;
using Xunit;

namespace BZTerrainEditor.Engine.Tests;

public class TerImportExportTests : IDisposable
{
    private readonly string _tempDir = Directory.CreateTempSubdirectory("bzter-tests-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_tempDir, true); } catch { /* best effort */ }
    }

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

    private static (Graph graph, Node import) MakeImportGraph(string path)
    {
        var graph = new Graph();
        var import = graph.AddNode(StandardNodes.Create()["ter.import"].Create());
        import.SetValue("path", path);
        return (graph, import);
    }

    [Fact]
    public async Task Import_BZ2_ExposesHeightsAndLayers()
    {
        var file = FindTestFile("TERR 3", "river.ter");
        var (graph, import) = MakeImportGraph(file);
        var evaluator = new GraphEvaluator(graph);

        var height16 = await evaluator.PullAsync<Int16[,]>(import.Output<Int16[,]>("height16"));
        Assert.NotNull(height16);

        var reference = TerFileBase.Read(file);
        Assert.Equal(reference.Width, height16!.GetLength(1));
        Assert.Equal(reference.Height, height16.GetLength(0));

        var height32 = await evaluator.PullAsync<float[,]>(import.Output<float[,]>("height32"));
        Assert.Null(height32); // BZ2 file has no float heights

        var color = await evaluator.PullAsync<ColorMapRgb24>(import.Output<ColorMapRgb24>("color"));
        Assert.Equal(reference.Width * reference.Height * 3, color!.Rgb.Length);

        var layer0 = await evaluator.PullAsync<UInt4[,]>(import.Output<UInt4[,]>("layer0"));
        Assert.Equal(reference.Height / reference.CLUSTER_SIZE, layer0!.GetLength(0));
        Assert.Equal(reference.Width / reference.CLUSTER_SIZE, layer0.GetLength(1));
    }

    [Fact]
    public async Task Import_BZCC_ExposesFloatHeights()
    {
        var file = FindTestFile("TERR 5", "hotshot.ter");
        var (graph, import) = MakeImportGraph(file);
        var evaluator = new GraphEvaluator(graph);

        var height32 = await evaluator.PullAsync<float[,]>(import.Output<float[,]>("height32"));
        Assert.NotNull(height32);
        var height16 = await evaluator.PullAsync<Int16[,]>(import.Output<Int16[,]>("height16"));
        Assert.Null(height16); // BZCC file has no short heights

        var reference = Assert.IsType<BZCCTerFile>(TerFileBase.Read(file));
        Assert.Equal(reference.HeightMap.Length, height32!.Length);
    }

    [Fact]
    public async Task Import_FileNotFound_Throws()
    {
        var missing = Path.Combine(_tempDir, "nope.ter");
        var (graph, import) = MakeImportGraph(missing);
        var ex = await Record.ExceptionAsync(async () => await
            new GraphEvaluator(graph).PullAsync<Int16[,]>(import.Output<Int16[,]>("height16")));
        Assert.IsType<NodeConfigurationException>(ex);
    }

    [Fact]
    public async Task Import_Recomputes_WhenFileChanges()
    {
        var original = FindTestFile("TERR 3", "river.ter");
        var variant = FindTestFile("TERR 3", "st_dunes.ter");
        var target = Path.Combine(_tempDir, "map.ter");
        File.Copy(original, target);

        var (graph, import) = MakeImportGraph(target);
        var evaluator = new GraphEvaluator(graph);

        var first = (Int16[,])await evaluator.PullAsync<Int16[,]>(import.Output<Int16[,]>("height16"))!;

        File.Copy(variant, target, overwrite: true);
        File.SetLastWriteTimeUtc(target, DateTime.UtcNow.AddMinutes(1)); // ensure a new fingerprint
        var second = (Int16[,])await evaluator.PullAsync<Int16[,]>(import.Output<Int16[,]>("height16"))!;

        Assert.False(GridsEqual(first, second), "the changed file should produce a different result");
    }

    [Fact]
    public async Task Import_Extents_EndToEnd()
    {
        var file = FindTestFile("TERR 3", "river.ter");
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetValue("path", file);
        var extents = graph.AddNode(registry["extents.int16"].Create());
        graph.Connect(import.Output<Int16[,]>("height16"), extents.Input<Int16[,]>("value"));

        var evaluator = new GraphEvaluator(graph);
        var min = await evaluator.PullAsync<Int16>(extents.Output<Int16>("min"));
        var max = await evaluator.PullAsync<Int16>(extents.Output<Int16>("max"));

        var reference = Assert.IsType<BZ2TerFile>(TerFileBase.Read(file));
        var (minRef, maxRef) = ShortMinMax(reference.HeightMap);
        Assert.Equal(minRef, min);
        Assert.Equal(maxRef, max);
    }

    [Fact]
    public async Task Export_BZ2_RoundTrip_PreservesData()
    {
        var file = FindTestFile("TERR 3", "river.ter");
        var outPath = Path.Combine(_tempDir, "out-bz2.ter");

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetValue("path", file);
        var export = graph.AddNode(registry["ter.export"].Create());
        export.SetValue("path", outPath);
        export.SetValue("version", 3);

        graph.Connect(import.Output<Int16[,]>("height16"), export.Input<Int16[,]>("height16"));
        graph.Connect(import.Output<UInt32[,]>("info"), export.Input<UInt32[,]>("info"));
        graph.Connect(import.Output<ColorMapRgb24>("color"), export.Input<ColorMapRgb24>("color"));
        graph.Connect(import.Output<AlphaMap8>("alpha1"), export.Input<AlphaMap8>("alpha1"));
        graph.Connect(import.Output<AlphaMap8>("alpha2"), export.Input<AlphaMap8>("alpha2"));
        graph.Connect(import.Output<AlphaMap8>("alpha3"), export.Input<AlphaMap8>("alpha3"));
        graph.Connect(import.Output<FlagsMap<CellType>>("cell"), export.Input<FlagsMap<CellType>>("cell"));
        graph.Connect(import.Output<byte[,]>("normal"), export.Input<byte[,]>("normal"));

        var evaluator = new GraphEvaluator(graph);
        var written = await evaluator.PullAsync<string>(export.Output<string>("file"));

        Assert.Equal(outPath, written);
        Assert.True(File.Exists(outPath));

        var reference = (BZ2TerFile)TerFileBase.Read(file);
        var roundTripped = (BZ2TerFile)TerFileBase.Read(outPath);
        Assert.Equal((uint)3, roundTripped.Version);
        AssertGridsEqual(reference.HeightMap, roundTripped.HeightMap);
        AssertGridsEqual(reference.Info, roundTripped.Info);
        AssertGridsEqual(reference.Cell, roundTripped.Cell);
        AssertGridsEqual(reference.NormalMap, roundTripped.NormalMap);
        for (int layer = 0; layer < 3; layer++)
            AssertGridsEqual(reference.Alpha[layer], roundTripped.Alpha[layer]);
        for (int y = 0; y < reference.ColorMap.GetLength(0); y++)
            for (int x = 0; x < reference.ColorMap.GetLength(1); x++)
                Assert.Equal(reference.ColorMap[y, x], roundTripped.ColorMap[y, x]);
    }

    [Fact]
    public async Task Export_BZ2_To_BZCC_ConvertsHeights()
    {
        var file = FindTestFile("TERR 3", "river.ter");
        var outPath = Path.Combine(_tempDir, "out-bzcc.ter");

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetValue("path", file);
        var convert = graph.AddNode(registry["convert.height"].Create());
        var export = graph.AddNode(registry["ter.export"].Create());
        export.SetValue("path", outPath);
        export.SetValue("version", 6);

        graph.Connect(import.Output<Int16[,]>("height16"), convert.Input<Int16[,]>("height16"));
        graph.Connect(convert.Output<float[,]>("height32"), export.Input<float[,]>("height32"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullAsync<string>(export.Output<string>("file"));

        var reference = (BZ2TerFile)TerFileBase.Read(file);
        var converted = (BZCCTerFile)TerFileBase.Read(outPath);
        Assert.Equal(reference.HeightMap.GetLength(0), converted.HeightMap.GetLength(0));
        Assert.Equal(reference.HeightMap.GetLength(1), converted.HeightMap.GetLength(1));
        for (int y = 0; y < reference.HeightMap.GetLength(0); y++)
            for (int x = 0; x < reference.HeightMap.GetLength(1); x++)
                Assert.Equal((float)reference.HeightMap[y, x], converted.HeightMap[y, x]);
    }

    [Fact]
    public async Task Export_BZCC_To_BZ2_RoundsTrip()
    {
        var file = FindTestFile("TERR 5", "hotshot.ter");
        var outPath = Path.Combine(_tempDir, "out-bz2.ter");

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetValue("path", file);
        var convert = graph.AddNode(registry["convert.height"].Create());
        var export = graph.AddNode(registry["ter.export"].Create());
        export.SetValue("path", outPath);
        export.SetValue("version", 3);

        graph.Connect(import.Output<float[,]>("height32"), convert.Input<float[,]>("height32"));
        graph.Connect(convert.Output<Int16[,]>("height16"), export.Input<Int16[,]>("height16"));

        var evaluator = new GraphEvaluator(graph);
        await evaluator.PullAsync<string>(export.Output<string>("file"));

        var reference = (BZCCTerFile)TerFileBase.Read(file);
        var converted = (BZ2TerFile)TerFileBase.Read(outPath);
        for (int y = 0; y < reference.HeightMap.GetLength(0); y++)
            for (int x = 0; x < reference.HeightMap.GetLength(1); x++)
                Assert.Equal((int)MathF.Round(reference.HeightMap[y, x]), (int)converted.HeightMap[y, x]);
    }

    [Fact]
    public async Task Export_MismatchedInfoGrid_Throws()
    {
        // A BZ2 info grid (4-vertex clusters) cannot be written to a BZCC file (16-vertex clusters).
        var file = FindTestFile("TERR 3", "river.ter");
        var outPath = Path.Combine(_tempDir, "out-bad.ter");

        var graph = new Graph();
        var registry = StandardNodes.Create();
        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetValue("path", file);
        var convert = graph.AddNode(registry["convert.height"].Create());
        var export = graph.AddNode(registry["ter.export"].Create());
        export.SetValue("path", outPath);
        export.SetValue("version", 6);

        graph.Connect(import.Output<Int16[,]>("height16"), convert.Input<Int16[,]>("height16"));
        graph.Connect(convert.Output<float[,]>("height32"), export.Input<float[,]>("height32"));
        graph.Connect(import.Output<UInt32[,]>("info"), export.Input<UInt32[,]>("info"));

        var ex = await Record.ExceptionAsync(async () => await
            new GraphEvaluator(graph).PullAsync<string>(export.Output<string>("file")));
        Assert.IsType<NodeConfigurationException>(ex);
        Assert.False(File.Exists(outPath));
    }

    [Fact]
    public async Task Rasterize_ProducesImage()
    {
        var file = FindTestFile("TERR 3", "river.ter");
        var graph = new Graph();
        var registry = StandardNodes.Create();
        var import = graph.AddNode(registry["ter.import"].Create());
        import.SetValue("path", file);
        var preview = graph.AddNode(registry["rasterize.int16"].Create());
        graph.Connect(import.Output<Int16[,]>("height16"), preview.Input<Int16[,]>("value"));

        var evaluator = new GraphEvaluator(graph);
        var image = await evaluator.PullAsync<ImageMap8>(preview.Output<ImageMap8>("image"));

        var reference = (BZ2TerFile)TerFileBase.Read(file);
        Assert.NotNull(image);
        Assert.Equal(reference.Height, image!.H);
        Assert.Equal(reference.Width, image.W);
        Assert.Equal("gray8", image.Format);
        Assert.Equal(image.W * image.H, image.Pixels.Length);
    }

    [Fact]
    public void Rasterize_MinMaxMatchElementType()
    {
        var registry = StandardNodes.Create();
        var cases = new (string Id, Type Element)[]
        {
            ("rasterize.int16", typeof(short)),
            ("rasterize.float32", typeof(float)),
            ("rasterize.float64", typeof(double)),
            ("rasterize.uint4", typeof(UInt4)),
            ("rasterize.uint32", typeof(uint)),
            ("rasterize.uint8", typeof(byte)),
        };
        foreach (var (id, element) in cases)
        {
            var inputs = registry[id].Inputs;
            Assert.Equal(element, inputs.Single(p => p.Name == "min").DataType);
            Assert.Equal(element, inputs.Single(p => p.Name == "max").DataType);
        }
    }

    [Fact]
    public async Task Rasterize_UInt4_ExplicitRangeDrivesOutput()
    {
        // A 2x2 channel: [[0, 15], [5, 10]]
        var data = new UInt4[2, 2] { { new UInt4(0), new UInt4(15) }, { new UInt4(5), new UInt4(10) } };
        var sourceType = new TestFunctionNodeType("test.uint4source", null,
            new[] { new PortSpec("value", typeof(UInt4[,])) },
            (ctx, ct) => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = data }));
        var registry = StandardNodes.Create();

        // Auto range (default 0/0 -> data range [0,15]).
        var autoGraph = new Graph();
        var autoSource = autoGraph.AddNode(sourceType.Create());
        var autoPreview = autoGraph.AddNode(registry["rasterize.uint4"].Create());
        autoGraph.Connect(autoSource.Output<UInt4[,]>("value"), autoPreview.Input<UInt4[,]>("value"));
        var autoImage = await new GraphEvaluator(autoGraph).PullAsync<ImageMap8>(autoPreview.Output<ImageMap8>("image"));
        Assert.Equal("gray8", autoImage.Format);
        Assert.Equal(0, autoImage.Pixels[0]);          // value 0 (min) -> black
        Assert.Equal(255, autoImage.Pixels[1]);        // value 15 (max) -> white
        Assert.InRange(autoImage.Pixels[2], 80, 90);   // value 5 -> ~1/3 through

        // Explicit UInt4 range [5,10]: below min -> black, at max -> white.
        var explicitGraph = new Graph();
        var explicitSource = explicitGraph.AddNode(sourceType.Create());
        var explicitPreview = explicitGraph.AddNode(registry["rasterize.uint4"].Create());
        explicitPreview.SetValue("min", new UInt4(5));
        explicitPreview.SetValue("max", new UInt4(10));
        explicitGraph.Connect(explicitSource.Output<UInt4[,]>("value"), explicitPreview.Input<UInt4[,]>("value"));
        var explicitImage = await new GraphEvaluator(explicitGraph).PullAsync<ImageMap8>(explicitPreview.Output<ImageMap8>("image"));
        Assert.Equal(0, explicitImage.Pixels[0]);      // value 0 (below min) -> black
        Assert.Equal(0, explicitImage.Pixels[2]);      // value 5 (= min) -> black
        Assert.Equal(255, explicitImage.Pixels[3]);    // value 10 (= max) -> white

        // The value-5 pixel differs between auto and explicit, proving the typed min/max drive output.
        Assert.NotEqual(autoImage.Pixels[2], explicitImage.Pixels[2]);
    }

    private static void AssertGridsEqual<T>(T[,] a, T[,] b)
    {
        Assert.Equal(a.GetLength(0), b.GetLength(0));
        Assert.Equal(a.GetLength(1), b.GetLength(1));
        for (int y = 0; y < a.GetLength(0); y++)
            for (int x = 0; x < a.GetLength(1); x++)
                Assert.Equal(a[y, x], b[y, x]);
    }

    private static (short Min, short Max) ShortMinMax(short[,] a)
    {
        short min = short.MaxValue, max = short.MinValue;
        for (int y = 0; y < a.GetLength(0); y++)
            for (int x = 0; x < a.GetLength(1); x++)
            {
                var v = a[y, x];
                if (v < min) min = v;
                if (v > max) max = v;
            }
        return (min, max);
    }

    private static bool GridsEqual<T>(T[,] a, T[,] b)
    {
        if (a.GetLength(0) != b.GetLength(0) || a.GetLength(1) != b.GetLength(1))
            return false;
        for (int y = 0; y < a.GetLength(0); y++)
            for (int x = 0; x < a.GetLength(1); x++)
                if (!Equals(a[y, x], b[y, x]))
                    return false;
        return true;
    }
}
