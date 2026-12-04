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

    public Node(NodeType type)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        foreach (var spec in type.Inputs)
            AddPort(typeof(InputPort<>), spec, isInput: true);
        foreach (var spec in type.Outputs)
            AddPort(typeof(OutputPort<>), spec, isInput: false);
        // Seed each settable input slot with its declared inline default value.
        foreach (var spec in type.Inputs)
            if (spec.DefaultValue is not null)
                GetInputPort(spec.Name).Value = spec.DefaultValue;
    }

    private void AddPort(Type openGeneric, PortSpec spec, bool isInput)
    {
        var port = (Port)Activator.CreateInstance(
                openGeneric.MakeGenericType(spec.DataType),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                binder: null,
                args: new object[] { spec.Name, this },
                culture: null)!;
        port.IsAny = spec.IsAny;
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

    #region Input slots (value)

    /// <summary>The spec of the input slot by that name, throwing when absent.</summary>
    private PortSpec GetInputSpec(string name)
        => Type.Inputs.FirstOrDefault(p => p.Name == name)
           ?? throw new UnknownParameterException(this, name);

    /// <summary>The input port by that name, throwing when absent.</summary>
    private InputPort GetInputPort(string name)
    {
        if (name is null) throw new ArgumentNullException(nameof(name));
        if (_inputLookup.TryGetValue(name, out var port) && port is InputPort input)
            return input;
        throw new UnknownParameterException(this, name);
    }

    /// <summary>Gets the slot's stored value without resolving a pin (a literal, or a <see cref="GlobalReference"/>).</summary>
    public object? GetRawValue(string name) => GetInputPort(name).Value;

    /// <summary>Gets the slot's configured value, resolving a pin through the owning graph (the connection, if any, is excluded).</summary>
    public object? GetValue(string name)
    {
        var spec = GetInputSpec(name);
        var raw = GetRawValue(name);
        return raw is GlobalReference reference ? ResolvePin(spec, reference) : raw;
    }

    /// <summary>Gets the slot's configured value as <typeparamref name="T"/>, resolving a pin.</summary>
    public T GetValue<T>(string name)
    {
        var value = GetValue(name);
        if (value is null) return default!;
        if (value is T typed) return typed;
        return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
    }

    /// <summary>Sets the slot's inline value (numbers/strings/bools/enum names are converted as needed; a <see cref="GlobalReference"/> becomes a pin).</summary>
    public void SetValue(string name, object? value)
    {
        var spec = GetInputSpec(name);
        object? stored;
        if (value is null)
        {
            if (spec.DataType.IsValueType)
                throw new ArgumentException($"Input '{spec.Name}' ({spec.DataType.Name}) cannot be set to null.", nameof(value));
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
        GetInputPort(name).Value = stored;
    }

    /// <summary>Pins the slot to the named global (its value is then read from that global).</summary>
    public void SetPin(string name, string globalName) => SetValue(name, new GlobalReference(globalName));

    /// <summary>Unpins the slot, restoring its declared default value (or null for a value type with none).</summary>
    public void ClearPin(string name)
    {
        var spec = GetInputSpec(name);
        GetInputPort(name).Value = spec.DefaultValue;
    }

    private object? ResolvePin(PortSpec spec, GlobalReference reference)
    {
        var graph = Graph
            ?? throw new NodeConfigurationException(this,
                $"Input '{spec.Name}' references global '{reference.Name}', but the node has no graph.");
        var global = graph.Globals.FirstOrDefault(g => string.Equals(g.Name, reference.Name, StringComparison.Ordinal))
            ?? throw new MissingGlobalVariableException(reference.Name, this);
        if (global.Value is null)
            throw new MissingGlobalVariableException(reference.Name, this);
        if (global.Value is object value && spec.DataType.IsAssignableFrom(value.GetType()))
            return value;
        return Convert.ChangeType(global.Value, spec.DataType, CultureInfo.InvariantCulture);
    }

    #endregion Input slots (value)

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
