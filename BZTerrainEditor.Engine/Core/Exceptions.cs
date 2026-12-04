namespace BZTerrainEditor.Engine.Core;

/// <summary>Base for problems with the structure of a <see cref="Graph"/>.</summary>
public class GraphException : Exception
{
    public GraphException(string message, Exception? innerException = null) : base(message, innerException) { }
}

/// <summary>Tried to connect two ports whose data types do not match.</summary>
public sealed class TypeMismatchException : GraphException
{
    public TypeMismatchException(OutputPort source, InputPort target)
        : base($"Cannot connect '{source.FullName}' ({source.DataType.Name}) to '{target.FullName}' ({target.DataType.Name}): port types do not match.")
    {
        SourcePort = source;
        TargetPort = target;
    }

    public OutputPort SourcePort { get; }
    public InputPort TargetPort { get; }
}

/// <summary>Tried to create a loop in the data flow.</summary>
public sealed class CycleException : GraphException
{
    public CycleException(Node from, Node to)
        : base($"Connecting '{from.Id}' -> '{to.Id}' would create a cycle in the graph.")
    {
        From = from;
        To = to;
    }

    public Node From { get; }
    public Node To { get; }
}

public sealed class DuplicateNodeIdException : GraphException
{
    public DuplicateNodeIdException(string id) : base($"A node with id '{id}' already exists in the graph.") { }
}

public sealed class NodeNotFoundException : GraphException
{
    public NodeNotFoundException(string id) : base($"No node with id '{id}' in the graph.") { }
}

public sealed class PortNotFoundException : GraphException
{
    public PortNotFoundException(Node node, string name) : base($"Node '{node.Id}' has no port named '{name}'.") { }
}

public sealed class PortTypeMismatchException : GraphException
{
    public PortTypeMismatchException(Port port, string expected)
        : base($"Port '{port.FullName}' is not an {expected}.") { }
}

public sealed class UnknownNodeTypeException : GraphException
{
    public UnknownNodeTypeException(string id) : base($"Unknown node type id '{id}'.") { }
}

/// <summary>
/// A problem with how a node is configured (missing parameter value, unconnected input,
/// unknown global, ...). Carries the node so the UI/CLI can point at it.
/// </summary>
public class NodeConfigurationException : Exception
{
    public NodeConfigurationException(Node? node, string message) : base(message)
    {
        Node = node;
    }

    public NodeConfigurationException(Node? node, string message, Exception innerException) : base(message, innerException)
    {
        Node = node;
    }

    public Node? Node { get; }
}

public sealed class MissingGlobalVariableException : NodeConfigurationException
{
    public MissingGlobalVariableException(string globalName, Node? node)
        : base(node, $"Global variable '{globalName}' is referenced but does not exist in the workflow or has no value.")
    {
        GlobalName = globalName;
    }

    public string GlobalName { get; }
}

public sealed class InputNotConnectedException : NodeConfigurationException
{
    public InputNotConnectedException(Node node, string portName)
        : base(node, $"Node '{node.Id}' requested input '{portName}', but it is not connected.")
    {
        PortName = portName;
    }

    public string PortName { get; }
}

public sealed class UnknownParameterException : NodeConfigurationException
{
    public UnknownParameterException(Node node, string name)
        : base(node, $"Node '{node.Id}' (type '{node.Type.Id}') has no parameter named '{name}'.")
    {
        ParameterName = name;
    }

    public string ParameterName { get; }
}

/// <summary>A node faulted while producing its outputs (wraps the original exception).</summary>
public sealed class NodeEvaluationException : Exception
{
    public NodeEvaluationException(Node? node, Exception innerException)
        : base($"Node '{node?.Id ?? "?"}' failed: {innerException.Message}", innerException)
    {
        Node = node;
    }

    public NodeEvaluationException(Node? node, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Node = node;
    }

    public Node? Node { get; }
}

/// <summary>The workflow file is malformed or has an unsupported format version.</summary>
public sealed class InvalidWorkflowException : Exception
{
    public InvalidWorkflowException(string message) : base(message) { }
}
