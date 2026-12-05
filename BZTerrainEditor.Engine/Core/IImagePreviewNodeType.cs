namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Implemented by node types whose image output the canvas can render as a live thumbnail and
/// open in a full-size preview window. This capability marker replaces hard-coded node-id
/// checks in the UI, so any node (built-in or plugin) can opt in.
/// </summary>
public interface IImagePreviewNodeType
{
    /// <summary>The name of the output port carrying the preview image (an ImageMap8).</summary>
    string ImageOutput { get; }
}