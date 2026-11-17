using Bz2TerFile;
using BZTerrainEditor.Records;
using BZTerrainEditor.Types;
using BZTerrainEditor.ViewModels.Editors;
using ControlzEx.Standard;
using DynamicData;
using NodeNetwork;
using NodeNetwork.Toolkit.ValueNode;
using NodeNetwork.ViewModels;
using NodeNetwork.Views;
using ReactiveUI;
using Splat;
using System;
using System.Diagnostics;
using System.IO;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Windows.Media.Media3D;

namespace BZTerrainEditor.ViewModels.Nodes;

public class BattlezoneTerNode : NodeViewModel, IDisposable
{
    [NodeRegistration]
    public static void RegisterNode(GlobalNodeManager manager)
    {
        manager.Register(typeof(BattlezoneTerNode), "Battlezone TER Import", "TER import from BZ2 or BZCC", () => { return new BattlezoneTerNode(); });
    }

    public ValueNodeInputViewModel<string?> FilePath { get; } = new() { Name = "File Path" };

    public ValueNodeOutputViewModel<Int16[,]?> Height { get; } = new() { Name = $"Height ({typeof(Int16[,]).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<float[,]?> HeightFloat { get; } = new() { Name = $"Height ({typeof(float[,]).GetNiceTypeName()})" };
    //public ValueNodeOutputViewModel<FlagsMap<TerFlags>> NodeFlags { get; } = new() { Name = "Node Flags" };
    public ValueNodeOutputViewModel<UInt4[,]?> TextureLayer0 { get; } = new() { Name = $"Layer 0 Texture Index ({typeof(UInt4[,]).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<UInt4[,]?> TextureLayer1 { get; } = new() { Name = $"Layer 1 Texture Index ({typeof(UInt4[,]).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<UInt4[,]?> TextureLayer2 { get; } = new() { Name = $"Layer 2 Texture Index ({typeof(UInt4[,]).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<UInt4[,]?> TextureLayer3 { get; } = new() { Name = $"Layer 3 Texture Index ({typeof(UInt4[,]).GetNiceTypeName()})" };
    // The raw per-cluster info word array (source of truth). Exposed so the graph can
    // map the underlying data directly (visibility, owner, build type are packed here).
    public ValueNodeOutputViewModel<UInt32[,]?> Info { get; } = new() { Name = $"Cluster Info Word ({typeof(UInt32[,]).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<ColorMapRgb24?> Color { get; } = new() { Name = $"Color ({typeof(ColorMapRgb24).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<AlphaMap8?> AlphaLayer1 { get; } = new() { Name = $"Layer 1 Alpha ({typeof(AlphaMap8).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<AlphaMap8?> AlphaLayer2 { get; } = new() { Name = $"Layer 2 Alpha ({typeof(AlphaMap8).GetNiceTypeName()})" };
    public ValueNodeOutputViewModel<AlphaMap8?> AlphaLayer3 { get; } = new() { Name = $"Layer 3 Alpha ({typeof(AlphaMap8).GetNiceTypeName()})" };

    private readonly CompositeDisposable _disposables = new();
    private FileSystemWatcher? _watcher;
    private readonly Subject<Unit> _fileChanged = new();

    static BattlezoneTerNode()
    {
        Locator.CurrentMutable.Register(() => new NodeView(), typeof(IViewFor<BattlezoneTerNode>));
    }

    public BattlezoneTerNode()
    {
        Name = "Battlezone TER Import";

        FilePath.Editor = new FilePathEditorViewModel
        {
            //Filter = "All files (*.*)|*.*"
        };
        FilePath.Port.IsVisible = true;

        //Height.Value = Observable.Return<Int16[,]>(null); // temporary
        //HeightFloat.Value = Observable.Return<float[,]>(null); // temporary

        Inputs.Add(FilePath);

        Outputs.Add(Height);
        Outputs.Add(HeightFloat);
        //Outputs.Add(NodeFlags);
        Outputs.Add(TextureLayer0);
        Outputs.Add(TextureLayer1);
        Outputs.Add(TextureLayer2);
        Outputs.Add(TextureLayer3);
        Outputs.Add(Info);
        Outputs.Add(Color);
        Outputs.Add(AlphaLayer1);
        Outputs.Add(AlphaLayer2);
        Outputs.Add(AlphaLayer3);

        var filePathObservable = FilePath.WhenAnyValue(vm => vm.Value);

        // Set up file watcher when file path changes
        filePathObservable.Subscribe(path =>
        {
            if (_watcher != null)
            {
                _watcher.Dispose();
                _watcher = null;
            }
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                string directory = Path.GetDirectoryName(path);
                string fileName = Path.GetFileName(path);
                _watcher = new FileSystemWatcher(directory, fileName);
                _watcher.Changed += (s, e) => _fileChanged.OnNext(Unit.Default);
                _watcher.EnableRaisingEvents = true;
            }
        }).DisposeWith(_disposables);

        // Combine file path changes with file change events
        var combinedObservable = filePathObservable.Merge(_fileChanged.Select(_ => FilePath.Value));

        var terObservable = combinedObservable
            .Where(value => value != null)
            .Select(value => Observable.Start(() =>
            {
                // All heavy work (file I/O, parsing, array creation) happens here
                try
                {
                    var lastWrite = File.GetLastWriteTime(value);
                    var ter = TerFileBase.Read(value); // This is the heavy part
                    return (path: value, lastWrite, ter);
                }
                catch
                {
                    return (path: value, lastWrite: DateTime.MinValue, ter: null as TerFileBase);
                }
            }, RxApp.TaskpoolScheduler))
            .Switch()
            .DistinctUntilChanged(tuple => (tuple.path, tuple.lastWrite))
            .ObserveOn(RxApp.MainThreadScheduler) // Only UI update after this
            .Replay(1)
            .RefCount();

        Height.Value = terObservable
            .Select(tuple => tuple.ter is BZ2TerFile bz2ter ? bz2ter.HeightMap : null);

        HeightFloat.Value = terObservable
            .Select(tuple => tuple.ter is BZCCTerFile bzccter ? bzccter.HeightMap : null);

        // The per-layer texture-index grids are derived from the single source of truth
        // (the packed per-cluster Info word) via TerFile's array-form accessor, rather than
        // reading the removed redundant per-layer arrays.
        TextureLayer0.Value = terObservable.Select(tuple => ToUInt4Map(tuple.ter?.GetTextureLayerMap(0)));
        TextureLayer1.Value = terObservable.Select(tuple => ToUInt4Map(tuple.ter?.GetTextureLayerMap(1)));
        TextureLayer2.Value = terObservable.Select(tuple => ToUInt4Map(tuple.ter?.GetTextureLayerMap(2)));
        TextureLayer3.Value = terObservable.Select(tuple => ToUInt4Map(tuple.ter?.GetTextureLayerMap(3)));

        // Raw per-cluster info word array (source of truth), exposed as a mappable 2D grid.
        Info.Value = terObservable.Select(tuple => tuple.ter?.Info);

        // Color and alpha maps (vertex-resolution), flattened from the TER's 2D grids.
        Color.Value = terObservable.Select(tuple => ToColorMap(tuple.ter?.ColorMap));
        AlphaLayer1.Value = terObservable.Select(tuple => ToAlphaMap(tuple.ter?.Alpha[0]));
        AlphaLayer2.Value = terObservable.Select(tuple => ToAlphaMap(tuple.ter?.Alpha[1]));
        AlphaLayer3.Value = terObservable.Select(tuple => ToAlphaMap(tuple.ter?.Alpha[2]));

        // Keep outputs visible but update names to indicate active/inactive status
        terObservable.Select(tuple => tuple.ter is BZ2TerFile)
            .Subscribe(isActive => Height.Name = isActive ? $"Height ({typeof(Int16[,]).GetNiceTypeName()})" : $"[Inactive] Height ({typeof(Int16[,]).GetNiceTypeName()})")
            .DisposeWith(_disposables);
        terObservable.Select(tuple => tuple.ter is BZCCTerFile)
            .Subscribe(isActive => HeightFloat.Name = isActive ? $"Height ({typeof(float[,]).GetNiceTypeName()})" : $"[Inactive] Height ({typeof(float[,]).GetNiceTypeName()})")
            .DisposeWith(_disposables);

        // Reset names if no file is loaded
        filePathObservable
            .Select(value => string.IsNullOrWhiteSpace(value))
            .Subscribe(isEmpty =>
            {
                if (isEmpty)
                {
                    Height.Name = $"Height ({typeof(Int16[,]).GetNiceTypeName()})";
                    HeightFloat.Name = $"Height ({typeof(float[,]).GetNiceTypeName()})";
                }
            }).DisposeWith(_disposables);
    }
    public static UInt4[,]? ConvertToUInt4Array(byte[,]? source)
    {
        if (source == null) return null;
        int height = source.GetLength(0);
        int width = source.GetLength(1);
        var result = new UInt4[height, width];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                result[y, x] = new UInt4(source[y, x]);
        return result;
    }

    /// <summary>Converts a TerFile per-layer byte grid into a <see cref="UInt4"/> grid (null-safe).</summary>
    public static UInt4[,]? ToUInt4Map(byte[,]? source)
        => source is { } map ? ConvertToUInt4Array(map) : null;

    /// <summary>Flattens the TerFile <see cref="Color24"/> grid into a packed RGB map (null-safe).</summary>
    public static ColorMapRgb24? ToColorMap(Bz2TerFile.Color24[,]? source)
    {
        if (source == null) return null;
        int height = source.GetLength(0);
        int width = source.GetLength(1);
        var rgb = new byte[width * height * 3];
        int i = 0;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var c = source[y, x];
                rgb[i++] = c.R;
                rgb[i++] = c.G;
                rgb[i++] = c.B;
            }
        return new ColorMapRgb24(width, height, rgb);
    }

    /// <summary>Flattens a TerFile alpha layer into an 8-bit alpha map (null-safe).</summary>
    public static AlphaMap8? ToAlphaMap(byte[,]? source)
    {
        if (source == null) return null;
        int height = source.GetLength(0);
        int width = source.GetLength(1);
        var a = new byte[width * height];
        int i = 0;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                a[i++] = source[y, x];
        return new AlphaMap8(width, height, a);
    }

    void Dispose(bool disposing)
    {
        if (disposing)
        {
            _watcher?.Dispose();
            _disposables.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
