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

    /// <summary>Resolves the value of an input slot: the connected upstream's value, else its pin/inline value. Throws when there is no value.</summary>
    public object? GetInput(string portName)
    {
        var value = ResolveInput(portName);
        if (value is null)
            throw new NodeConfigurationException(_node, $"Node '{_node.Id}' requested input '{portName}', but it has no value (it is not connected, or the connected value is null).");
        return value;
    }

    /// <summary>
    /// Like <see cref="GetInput(string)"/>, but typed: a runtime value of another type is converted when
    /// possible (this is how an Any-typed input feeds a typed consumer); when it can't be, the failure
    /// names both the expected and the actual type.
    /// </summary>
    public T GetInput<T>(string portName)
    {
        object? value = GetInput(portName);
        if (value is T typed)
            return typed;
        try
        {
            return (T)Convert.ChangeType(value!, typeof(T), System.Globalization.CultureInfo.InvariantCulture)!;
        }
        catch (Exception ex)
        {
            throw new NodeConfigurationException(_node,
                $"'{_node.Id}.{portName}' expects {TypeDisplay.Name(typeof(T))}, but the connected value is {TypeDisplay.Name(value!.GetType())}.",
                ex);
        }
    }

    /// <summary>Resolves an input slot's value; returns false (and default) when there is none.</summary>
    public bool TryGetInput<T>(string portName, out T value)
    {
        var raw = ResolveInput(portName);
        if (raw is null) { value = default!; return false; }
        if (raw is T typed) { value = typed; return true; }
        try { value = (T)Convert.ChangeType(raw, typeof(T), System.Globalization.CultureInfo.InvariantCulture); return true; }
        catch { value = default!; return false; }
    }

    /// <summary>The connected upstream's value, or the slot's configured (pin/inline) value when unconnected; null when there is none.</summary>
    private object? ResolveInput(string portName)
    {
        var input = _node.Inputs.OfType<InputPort>().FirstOrDefault(p => p.Name == portName);
        if (input is null)
            return null;
        if (input.Upstream is { } upstream)
            return _evaluator.GetCachedValue(upstream.Owner, upstream.Name);
        return _node.GetValue(portName);
    }
}
