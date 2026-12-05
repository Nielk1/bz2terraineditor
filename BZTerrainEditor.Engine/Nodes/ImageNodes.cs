using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;
using BZTerrainEditor.Engine.IO;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>
/// Passes an image through unchanged. In the editor, the node shows a thumbnail of the image and
/// clicking it opens a full-size preview window (restored from the old preview node's behavior).
/// </summary>
public sealed class ImagePreviewNode : Node
{
    internal ImagePreviewNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        // A null image passes through as null (the editor shows "no image yet"); only genuinely
        // missing data in a branch should never abort the run.
        var image = ctx.TryGetInput<ImageMap8>("image", out var map) ? map : null;
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["image"] = image });
    }
}

/// <summary>The "image.preview" node type.</summary>
[NodeExport]
public sealed class ImagePreviewNodeType : NodeType, IImagePreviewNodeType
{
    public ImagePreviewNodeType() : base("image.preview") { }

    public string ImageOutput => "image";

    public override string Name => "Image Preview";
    public override string? Description => "Shows the image on the node (click it for a full-size window) and passes it through unchanged.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("image", typeof(ImageMap8), "The image to preview (e.g. from a Rasterize node)."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("image", typeof(ImageMap8), "The same image, passed through."),
    };

    public override Node Create() => new ImagePreviewNode(this);
}

/// <summary>Writes an image to disk in a chosen format (PNG, BMP or PNM) using pure managed encoders.</summary>
public sealed class SaveImageNode : Node
{
    internal SaveImageNode(NodeType type) : base(type) { }

    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (!ctx.TryGetInput<ImageMap8>("image", out var image))
            throw new NodeConfigurationException(this, "The 'image' input is null; there is nothing to save.");
        var path = ctx.GetInput<string>("path");
        if (string.IsNullOrWhiteSpace(path))
            throw new NodeConfigurationException(this, "The 'path' input is empty.");
        var format = ctx.GetInput<ImageFormat>("format");

        var bytes = ImageEncoders.Encode(image, format);

        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllBytes(path, bytes);
        return ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["file"] = path });
    }
}

/// <summary>The "image.save" node type.</summary>
[NodeExport]
public sealed class SaveImageNodeType : NodeType
{
    public SaveImageNodeType() : base("image.save") { }

    public override string Name => "Image Save";
    public override string? Description => "Writes an image (ImageMap8) to disk as PNG, BMP or PNM.";

    public override IReadOnlyList<PortSpec> Inputs { get; } = new[]
    {
        new PortSpec("image", typeof(ImageMap8), "The image to save (e.g. from a Rasterize node)."),
        new PortSpec("path", typeof(string), null,
            new FilePathEditor
            {
                IsSave = true,
                Filter = "PNG files (*.png)|*.png|Bitmap files (*.bmp)|*.bmp|Pnm files (*.ppm, *.pnm, *.pbm)|*.*|All files (*.*)|*.*",
            },
            "Output image file path."),
        new PortSpec("format", typeof(ImageFormat), ImageFormat.Png, new EnumEditor(), "File format to encode the image as."),
    };

    public override IReadOnlyList<PortSpec> Outputs { get; } = new[]
    {
        new PortSpec("file", typeof(string), "The path the image was written to."),
    };

    public override Node Create() => new SaveImageNode(this);
}