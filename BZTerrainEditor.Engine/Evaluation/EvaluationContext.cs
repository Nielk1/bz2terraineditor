using BZTerrainEditor.Engine.Core;

namespace BZTerrainEditor.Engine.Evaluation;

/// <summary>
/// The evaluation-time environment handed to <see cref="Node.ComputeAsync"/>:
/// pull the value an upstream node produced for an input, or inspect the run's cancellation state.
/// </summary>
public sealed class EvaluationContext
{
    private readonly Node _node;
    private readonly GraphEvaluator _evaluator;
    private readonly EvaluationSession _session;

    internal EvaluationContext(Node node, GraphEvaluator evaluator, EvaluationSession session)
    {
        _node = node;
        _evaluator = evaluator;
        _session = session;
    }

    /// <summary>The node being computed.</summary>
    public Node Node => _node;

    /// <summary>The run's (linked) cancellation token.</summary>
    public CancellationToken CancellationToken => _session.Token;

    /// <summary>Pulls the value the upstream node produced for the given input port. Throws when unconnected.</summary>
    public T GetInput<T>(string portName)
    {
        var input = _node.Input<T>(portName);
        if (input.Upstream is not OutputPort<T> upstream)
            throw new InputNotConnectedException(_node, portName);
        if (_evaluator.GetCachedValue(upstream.Owner, upstream.Name) is not T value)
            throw new NodeEvaluationException(_node,
                $"Upstream '{upstream.FullName}' produced no value for input '{portName}'.", null);
        return value;
    }

    /// <summary>
    /// Like <see cref="GetInput{T}"/>, but returns false (and default) when the port is
    /// missing, unconnected, or the upstream produced no value.
    /// </summary>
    public bool TryGetInput<T>(string portName, out T value)
    {
        if (_node.Ports.OfType<InputPort>().FirstOrDefault(p => p.Name == portName) is not { Upstream: not null } input)
        {
            value = default!;
            return false;
        }
        if (input.Upstream is not OutputPort<T> upstream)
        {
            value = default!;
            return false;
        }
        if (_evaluator.GetCachedValue(upstream.Owner, upstream.Name) is not T v)
        {
            value = default!;
            return false;
        }
        value = v;
        return true;
    }
}
