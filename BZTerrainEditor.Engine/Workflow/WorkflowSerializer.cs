using System.Drawing;
using System.Globalization;
using System.Text.Json;
using BZTerrainEditor.Engine.Core;
using BZTerrainEditor.Engine.Nodes;

namespace BZTerrainEditor.Engine.Workflow;

/// <summary>JSON (de)serialization of workflows (nodes, parameters, connections, globals).</summary>
public static class WorkflowSerializer
{
    public const string FormatId = "bzter.workflow/1";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    private sealed class WorkflowDoc
    {
        public string Format { get; set; } = FormatId;
        public string? Name { get; set; }
        public List<GlobalDoc> Globals { get; set; } = new();
        public List<NodeDoc> Nodes { get; set; } = new();
        public List<ConnectionDoc> Connections { get; set; } = new();
    }

    private sealed class GlobalDoc
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "String";
        public string? Value { get; set; }
    }

    private sealed class NodeDoc
    {
        public string Id { get; set; } = "";
        public string Type { get; set; } = "";
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; } = 200f;
        public float Height { get; set; } = 96f;
        public float SplitRatio { get; set; } = 0.5f;
        public string? Text { get; set; }
        public Dictionary<string, string> Params { get; set; } = new();
    }

    private sealed class ConnectionDoc
    {
        public string From { get; set; } = "";
        public string To { get; set; } = "";
    }

    public static string Serialize(Graph graph)
    {
        if (graph is null) throw new ArgumentNullException(nameof(graph));
        var doc = new WorkflowDoc { Name = graph.Name };

        foreach (var global in graph.Globals)
            doc.Globals.Add(new GlobalDoc
            {
                Name = global.Name,
                Type = global.DataType.Name,
                Value = ValueToText(global.Value),
            });

        foreach (var node in graph.Nodes)
        {
            var nodeDoc = new NodeDoc
            {
                Id = node.Id,
                Type = node.Type.Id,
                X = node.Position.X,
                Y = node.Position.Y,
                Width = node.Width,
                Height = node.Height,
                SplitRatio = node.SplitRatio,
            };
            if (node is TextNode textNode)
                nodeDoc.Text = textNode.Text;
            foreach (var spec in node.Type.Inputs)
            {
                var raw = node.GetRawValue(spec.Name);
                if (raw is not null)
                    nodeDoc.Params[spec.Name] = ValueToText(raw);
            }
            doc.Nodes.Add(nodeDoc);
        }

        foreach (var connection in graph.Connections)
            doc.Connections.Add(new ConnectionDoc
            {
                From = connection.Source.FullName,
                To = connection.Target.FullName,
            });

        return JsonSerializer.Serialize(doc, Options);
    }

    /// <summary>
    /// Rebuilds a graph from serialized JSON. Structural problems (an unknown node type, a missing
    /// node id, or a connection to a port that no longer exists) are reported to
    /// <paramref name="reportError"/> and skipped, so a workflow saved against an older node set
    /// still opens when a node's plugs have since changed.
    /// </summary>
    public static Graph Deserialize(string json, NodeRegistry registry, Action<string>? reportError = null)
    {
        if (json is null) throw new ArgumentNullException(nameof(json));
        if (registry is null) throw new ArgumentNullException(nameof(registry));

        var doc = JsonSerializer.Deserialize<WorkflowDoc>(json, Options)
                  ?? throw new InvalidWorkflowException("Workflow file is empty.");
        if (!string.Equals(doc.Format, FormatId, StringComparison.Ordinal))
            throw new InvalidWorkflowException($"Unsupported workflow format '{doc.Format}' (expected '{FormatId}').");

        var graph = new Graph { Name = doc.Name };

        foreach (var globalDoc in doc.Globals)
        {
            if (string.IsNullOrWhiteSpace(globalDoc.Name))
                throw new InvalidWorkflowException("A global variable is missing its name.");
            var type = TypeByName(globalDoc.Type)
                ?? throw new InvalidWorkflowException($"Unknown global variable type '{globalDoc.Type}'.");
            graph.Globals.Add(new GlobalVariable
            {
                Name = globalDoc.Name,
                DataType = type,
                Value = globalDoc.Value is null ? null : ParseValue(globalDoc.Value, type),
            });
        }

        void Report(string message) => reportError?.Invoke(message);

        foreach (var nodeDoc in doc.Nodes)
        {
            if (string.IsNullOrWhiteSpace(nodeDoc.Id))
            {
                Report("A node is missing its id; it was skipped.");
                continue;
            }
            if (!registry.Contains(nodeDoc.Type))
            {
                Report($"Node '{nodeDoc.Id}' has unknown type '{nodeDoc.Type}'; it was skipped.");
                continue;
            }
            var node = registry.Get(nodeDoc.Type).Create();
            node.Id = nodeDoc.Id;
            node.Position = new PointF(nodeDoc.X, nodeDoc.Y);
            node.Width = nodeDoc.Width;
            node.Height = nodeDoc.Height;
            node.SplitRatio = Math.Clamp(nodeDoc.SplitRatio, 0f, 1f);
            if (node is TextNode textNode)
                textNode.Text = nodeDoc.Text ?? string.Empty;
            graph.AddNode(node);
            foreach (var spec in node.Type.Inputs)
            {
                if (nodeDoc.Params.TryGetValue(spec.Name, out var text) && text != "null")
                    node.SetValue(spec.Name, ParseParameter(text, spec.DataType));
            }
        }

        foreach (var connectionDoc in doc.Connections)
        {
            if (!TryResolveEndpoint(connectionDoc.From, graph, out var source, expectInput: false))
            {
                Report($"Connection source '{connectionDoc.From}' was not found; the connection was skipped.");
                continue;
            }
            if (!TryResolveEndpoint(connectionDoc.To, graph, out var target, expectInput: true))
            {
                Report($"Connection target '{connectionDoc.To}' was not found; the connection was skipped.");
                continue;
            }
            graph.Connect((OutputPort)source, (InputPort)target);
        }

        graph.Validate();
        return graph;
    }

    public static void Save(Graph graph, string path) => File.WriteAllText(path, Serialize(graph));

    public static Graph Load(string path, NodeRegistry registry, Action<string>? reportError = null) => Deserialize(File.ReadAllText(path), registry, reportError);

    private static bool TryResolveEndpoint(string? endpoint, Graph graph, out Port port, bool expectInput)
    {
        port = null!;
        if (string.IsNullOrEmpty(endpoint)) return false;
        var dot = endpoint.IndexOf('.');
        if (dot <= 0 || dot == endpoint.Length - 1) return false;
        var nodeId = endpoint[..dot];
        var portName = endpoint[(dot + 1)..];
        Node node;
        try { node = graph[nodeId]; }
        catch (NodeNotFoundException) { return false; }
        // Resolve by direction rather than through GetPort (which prefers inputs): a node may have an
        // input and an output sharing a name (e.g. a value node's "value" slot and its "value" output).
        IEnumerable<Port> candidates = expectInput
            ? node.Inputs.OfType<InputPort>()
            : node.Outputs.OfType<OutputPort>();
        port = candidates.FirstOrDefault(p => p.Name == portName);
        return port is not null;
    }

    private static string ValueToText(object? value) => value switch
    {
        null => "null",
        GlobalReference reference => reference.ToString(),
        string s => s,
        bool b => b ? "true" : "false",
        Enum e => e.ToString(),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "null",
    };

    private static object ParseValue(string text, Type type)
    {
        if (type == typeof(string)) return text;
        if (type == typeof(bool)) return bool.Parse(text);
        if (type.IsEnum) return Enum.Parse(type, text, ignoreCase: true);
        try
        {
            return Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
        }
        catch (OverflowException)
        {
            // A stored value that no longer fits the slot's type (e.g. a legacy negative 'auto'
            // sentinel loaded into a now-unsigned min/max) degrades to the type's default instead
            // of failing the whole load. Genuinely malformed values still throw (FormatException).
            return Activator.CreateInstance(type)!;
        }
    }

    private static object? ParseParameter(string text, Type type)
    {
        // A '$'-prefixed value is a pin to a global, regardless of the slot's data type.
        if (text.Length > 0 && text[0] == '$')
            return new GlobalReference(text[1..]);
        return ParseValue(text, type);
    }

    private static readonly Dictionary<string, Type> KnownTypes = new(StringComparer.Ordinal)
    {
        ["String"] = typeof(string),
        ["Int32"] = typeof(int),
        ["Int64"] = typeof(long),
        ["Int16"] = typeof(short),
        ["UInt16"] = typeof(ushort),
        ["Int8"] = typeof(sbyte),
        ["UInt8"] = typeof(byte),
        ["UInt32"] = typeof(uint),
        ["UInt64"] = typeof(ulong),
        ["Single"] = typeof(float),
        ["Double"] = typeof(double),
        ["Boolean"] = typeof(bool),
        ["Decimal"] = typeof(decimal),
        ["Char"] = typeof(char),
        ["PreviewColorMode"] = typeof(PreviewColorMode),
    };

    private static Type? TypeByName(string name) => KnownTypes.TryGetValue(name, out var type) ? type : null;
}
