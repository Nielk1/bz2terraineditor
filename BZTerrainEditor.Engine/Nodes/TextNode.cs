using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Nodes;

/// <summary>
/// A passive annotation node: a multi-line comment box placed anywhere in the flow. It has no
/// inputs, outputs or computation — its text lives on the node itself and is saved/loaded with
/// the workflow file (the serializer special-cases it, since it is not a port value).
/// </summary>
public sealed class TextNode : Node
{
    internal TextNode(NodeType type) : base(type) { }

    /// <summary>The comment text (plain multi-line text; editable in the canvas).</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>A text node computes nothing and produces no outputs (it is never coloured by a run).</summary>
    public override ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation)
        => ValueTask.FromResult<IReadOnlyDictionary<string, object?>>(new Dictionary<string, object?>(StringComparer.Ordinal));
}

/// <summary>The type of a <see cref="TextNode"/>: no ports, no computation — just a place to write comments in the flow.</summary>
[NodeExport]
public sealed class TextNodeType : NodeType
{
    public TextNodeType() : base("meta.note") { }

    public override string Name => "Text Note";
    public override string? Description => "A multi-line comment for the workflow. It has no inputs or outputs and does nothing when the graph runs.";

    public override Node Create() => new TextNode(this);
}
