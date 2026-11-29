using System.Drawing;
using System.Globalization;
using BZTerrainEditor.Engine.Evaluation;

namespace BZTerrainEditor.Engine.Core;
/// <summary>
/// An instance of a <see cref="NodeType"/> placed in a <see cref="Graph"/>.
/// Computation is driven by the evaluator: a node produces its outputs in
/// <see cref="ComputeAsync"/> and pulls its inputs through the
/// <see cref="Evaluation.EvaluationContext"/>.
/// </summary>
public abstract class Node
{
    private readonly List<Port> _inputs = new();
    private readonly List<Port> _outputs = new();
    private readonly List<Port> _ports = new();
    private readonly Dictionary<string, Port> _inputLookup = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Port> _outputLookup = new(StringComparer.Ordinal);
    private readonly Dictionary<string, object?> _parameters = new(StringComparer.Ordinal);
    private readonly object _parameterSync = new();

    public Node(NodeType type)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        foreach (var spec in type.Inputs)
            AddPort(typeof(InputPort<>), spec, isInput: true);
        foreach (var spec in type.Outputs)
            AddPort(typeof(OutputPort<>), spec, isInput: false);
        foreach (var spec in type.Parameters)
            _parameters[spec.Name] = spec.DefaultValue;
    }

    private void AddPort(Type openGeneric, PortSpec spec, bool isInput)
    {
        var port = (Port)Activator.CreateInstance(
                openGeneric.MakeGenericType(spec.DataType),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                binder: null,
                args: new object[] { spec.Name, this },
                culture: null)!;
        var lookup = isInput ? _inputLookup : _outputLookup;
        if (!lookup.TryAdd(spec.Name, port))
            throw new ArgumentException($"Duplicate {(isInput ? "input" : "output")} port name '{spec.Name}' on node type '{Type.Id}'.");
        _ports.Add(port);
        (isInput ? _inputs : _outputs).Add(port);
    }

    /// <summary>The id of the node within its graph (assigned by <see cref="Graph.AddNode"/> when empty).</summary>
    public string Id { get; internal set; } = "";

    public NodeType Type { get; }

    /// <summary>Editor layout position (pixels in graph space). Ignored by the evaluator.</summary>
    public PointF Position { get; set; }

    /// <summary>The graph this node belongs to (null when detached).</summary>
    public Graph? Graph { get; internal set; }

    public IReadOnlyList<Port> Inputs => _inputs;
    public IReadOnlyList<Port> Outputs => _outputs;
    public IReadOnlyList<Port> Ports => _ports;

    /// <summary>Looks up a port by name (case-sensitive; inputs take precedence), throwing when absent.</summary>
    public Port GetPort(string name)
    {
        if (name is null) throw new ArgumentNullException(nameof(name));
        if (_inputLookup.TryGetValue(name, out var input))
            return input;
        if (_outputLookup.TryGetValue(name, out var output))
            return output;
        throw new PortNotFoundException(this, name);
    }

    /// <summary>Typed input-port lookup; throws when the port is missing or not an input of <typeparamref name="T"/>.</summary>
    public InputPort<T> Input<T>(string name)
    {
        if (name is null) throw new ArgumentNullException(nameof(name));
        if (!_inputLookup.TryGetValue(name, out var port))
            throw new PortNotFoundException(this, name);
        return port as InputPort<T> ?? throw new PortTypeMismatchException(port, $"input port of type {typeof(T).Name}");
    }

    /// <summary>Typed output-port lookup; throws when the port is missing or not an output of <typeparamref name="T"/>.</summary>
    public OutputPort<T> Output<T>(string name)
    {
        if (name is null) throw new ArgumentNullException(nameof(name));
        if (!_outputLookup.TryGetValue(name, out var port))
            throw new PortNotFoundException(this, name);
        return port as OutputPort<T> ?? throw new PortTypeMismatchException(port, $"output port of type {typeof(T).Name}");
    }

    #region Parameters

    public IReadOnlyList<ParameterSpec> Parameters => Type.Parameters;

    /// <summary>Gets the raw stored parameter value (a <see cref="GlobalReference"/> is not resolved).</summary>
    public object? GetRawParameter(string name)
    {
        var spec = GetParameterSpec(name);
        lock (_parameterSync) return _parameters[spec.Name];
    }

    /// <summary>Gets the value of a parameter, resolving any <see cref="GlobalReference"/> through the owning graph.</summary>
    public object? GetParameter(string name)
    {
        var spec = GetParameterSpec(name);
        object? raw;
        lock (_parameterSync) raw = _parameters[spec.Name];
        return ResolveParameter(spec, raw);
    }

    public T GetParameter<T>(string name)
    {
        var value = GetParameter(name);
        if (value is null) return default!;
        if (value is T typed) return typed;
        return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
    }

    /// <summary>Sets a parameter value (numbers/strings/bools/enum names are converted as needed).</summary>
    public void SetParameter(string name, object? value)
    {
        var spec = GetParameterSpec(name);
        object? stored;
        if (value is null)
        {
            if (spec.DataType.IsValueType)
                throw new ArgumentException($"Parameter '{spec.Name}' ({spec.DataType.Name}) cannot be set to null.", nameof(value));
            stored = null;
        }
        else if (value is GlobalReference)
        {
            stored = value;
        }
        else if (spec.DataType.IsAssignableFrom(value.GetType()))
        {
            stored = value;
        }
        else if (spec.DataType.IsEnum)
        {
            stored = value is string enumName
                ? Enum.Parse(spec.DataType, enumName, ignoreCase: true)
                : Enum.ToObject(spec.DataType, Convert.ToInt32(value, CultureInfo.InvariantCulture));
        }
        else
        {
            stored = Convert.ChangeType(value, spec.DataType, CultureInfo.InvariantCulture);
        }
        lock (_parameterSync) _parameters[spec.Name] = stored;
    }

    private ParameterSpec GetParameterSpec(string name)
        => Type.Parameters.FirstOrDefault(p => p.Name == name)
           ?? throw new UnknownParameterException(this, name);

    private object? ResolveParameter(ParameterSpec spec, object? raw)
    {
        if (raw is null)
        {
            if (spec.DataType.IsValueType)
                throw new NodeConfigurationException(this, $"Parameter '{spec.Name}' has no value.");
            return null;
        }
        if (raw is not GlobalReference reference)
            return raw;

        var graph = Graph
            ?? throw new NodeConfigurationException(this,
                $"Parameter '{spec.Name}' references global '{reference.Name}', but the node has no graph.");
        var global = graph.Globals.FirstOrDefault(g => string.Equals(g.Name, reference.Name, StringComparison.Ordinal))
            ?? throw new MissingGlobalVariableException(reference.Name, this);
        if (global.Value is null)
            throw new MissingGlobalVariableException(reference.Name, this);
        if (global.Value is object value && spec.DataType.IsAssignableFrom(value.GetType()))
            return value;
        return Convert.ChangeType(global.Value, spec.DataType, CultureInfo.InvariantCulture);
    }

    #endregion Parameters

    /// <summary>
    /// Extra content identity for the cache stamp (e.g. a file's last-write time).
    /// Override when a node's result depends on more than its parameters and inputs.
    /// </summary>
    public virtual object? GetContentFingerprint() => null;

    /// <summary>
    /// Produces the values for this node's outputs, keyed by output port name.
    /// Upstream inputs are pulled through <paramref name="ctx"/>. Implementations must honor
    /// <paramref name="cancellation"/> and may run on a thread-pool thread.
    /// </summary>
    public abstract ValueTask<IReadOnlyDictionary<string, object?>> ComputeAsync(EvaluationContext ctx, CancellationToken cancellation);
}
