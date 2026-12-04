namespace BZTerrainEditor.Engine.Core;

/// <summary>A named, typed connection point on a <see cref="Node"/> (input or output).</summary>
public abstract class Port
{
    public Port(string name, Type dataType, Node owner)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Port name must not be empty.", nameof(name)) : name;
        DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public string Name { get; }
    public Type DataType { get; }
    public Node Owner { get; }

    /// <summary>True when this port carries Any type: it accepts/produces any type, determined at run time by the connection.</summary>
    public bool IsAny { get; internal set; }

    /// <summary>"nodeId.portName" — the form used in workflow files and error messages.</summary>
    public string FullName => $"{Owner.Id}.{Name}";

    public override string ToString() => FullName;
}

/// <summary>A port data flows into. Carries the slot's configured value (inline or a pin) in addition to its connection.</summary>
public abstract class InputPort : Port
{
    protected InputPort(string name, Type dataType, Node owner) : base(name, dataType, owner) { }

    /// <summary>The connected upstream output, or null when the port is unconnected.</summary>
    public OutputPort? Upstream { get; internal set; }

    public bool IsConnected => Upstream is not null;

    /// <summary>
    /// The slot's stored value: a literal, or a <see cref="GlobalReference"/> (a pin to a global).
    /// Null when the slot has neither an inline value nor a pin.
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>The pin stored in this slot (a <see cref="GlobalReference"/>), or null.</summary>
    public GlobalReference? Pin => Value as GlobalReference;
}

/// <summary>An input port carrying values of type <typeparamref name="T"/>.</summary>
public sealed class InputPort<T> : InputPort
{
    internal InputPort(string name, Node owner) : base(name, typeof(T), owner) { }
}

/// <summary>A port data flows out of.</summary>
public abstract class OutputPort : Port
{
    protected OutputPort(string name, Type dataType, Node owner) : base(name, dataType, owner) { }

    /// <summary>The connected downstream input, or null when the port is unconnected.</summary>
    public InputPort? Downstream { get; internal set; }

    public bool IsConnected => Downstream is not null;
}

/// <summary>An output port carrying values of type <typeparamref name="T"/>.</summary>
public sealed class OutputPort<T> : OutputPort
{
    internal OutputPort(string name, Node owner) : base(name, typeof(T), owner) { }
}
