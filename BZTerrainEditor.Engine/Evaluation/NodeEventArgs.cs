using BZTerrainEditor.Engine.Core;

namespace BZTerrainEditor.Engine.Evaluation;

/// <summary>Event info for a node that started or finished evaluation.</summary>
public class NodeEventArgs(Node node) : EventArgs
{
    public Node Node { get; } = node ?? throw new ArgumentNullException(nameof(node));
}

/// <summary>Raised when a node finishes; <see cref="FromCache"/> indicates a cache hit (no recompute).</summary>
public sealed class NodeFinishedEventArgs(Node node, bool fromCache, TimeSpan duration) : NodeEventArgs(node)
{
    public bool FromCache { get; } = fromCache;
    public TimeSpan Duration { get; } = duration;
}

/// <summary>Raised for the node that caused the run to fail.</summary>
public sealed class NodeFailedEventArgs(Node node, Exception error) : NodeEventArgs(node)
{
    public Exception Error { get; } = error ?? throw new ArgumentNullException(nameof(error));
}
