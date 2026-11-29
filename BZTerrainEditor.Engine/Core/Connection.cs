namespace BZTerrainEditor.Engine.Core;

/// <summary>A directed, typed link from an output port to an input port.</summary>
public sealed class Connection
{
    internal Connection(OutputPort source, InputPort target)
    {
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Target = target ?? throw new ArgumentNullException(nameof(target));
    }

    public OutputPort Source { get; }
    public InputPort Target { get; }
    public Node SourceNode => Source.Owner;
    public Node TargetNode => Target.Owner;

    public override string ToString() => $"{Source.FullName} -> {Target.FullName}";
}
