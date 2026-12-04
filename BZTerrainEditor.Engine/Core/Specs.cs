namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Declarative description of a node slot: a named, typed value the node consumes (an input) or
/// produces (an output). A slot may additionally carry an <see cref="DefaultValue"/> and an
/// <see cref="Editor"/>; together they make it *settable* in the UI. This is the single concept
/// that unifies the former "input" (a wire) and "parameter" (an inline value or a pin).
/// </summary>
public sealed class PortSpec
{
    private readonly bool _isAny;

    /// <summary>A wire-only slot: value comes from a connection (or a pin). No inline default, no editor.</summary>
    public PortSpec(string name, Type dataType, string? description = null)
    {
        Name = ValidateName(name);
        DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
        Description = description;
    }

    /// <summary>
    /// Creates an Any-typed wire-only slot: it accepts and produces any type, and the concrete type is
    /// determined at run time by whatever is connected (e.g. a Coalesce node feeding a typed consumer).
    /// Any slots are never settable inline: no default, no editor.
    /// </summary>
    public static PortSpec Any(string name, string? description = null)
        => new PortSpec(name, typeof(object), any: true, description: description);

    /// <summary>A settable slot: has an inline <paramref name="defaultValue"/> and/or an <paramref name="editor"/>.</summary>
    public PortSpec(string name, Type dataType, object? defaultValue, IValueEditor? editor = null, string? description = null)
    {
        Name = ValidateName(name);
        DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
        DefaultValue = defaultValue;
        Editor = editor;
        Description = description;
    }

    private PortSpec(string name, Type dataType, bool any, string? description)
    {
        Name = ValidateName(name);
        DataType = dataType;
        _isAny = any;
        Description = description;
    }

    private static string ValidateName(string name) =>
        string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Port name must not be empty.", nameof(name)) : name;

    public string Name { get; }
    public Type DataType { get; }
    public string? Description { get; }

    /// <summary>The slot's inline value when nothing is connected or pinned. Null for wire-only slots.</summary>
    public object? DefaultValue { get; }

    /// <summary>
    /// How the UI presents and edits the inline value. Attached to the slot — not derived from the
    /// data type — so one type (e.g. string) can be edited as text, a file path, a color, and so on.
    /// Null means the slot is wire/pin-only (no inline editor).
    /// </summary>
    public IValueEditor? Editor { get; }

    /// <summary>True when the slot can be set inline in the UI (it has an editor or a default).</summary>
    public bool IsSettable => Editor is not null || DefaultValue is not null;

    /// <summary>True when this is an Any-typed slot: it carries any type, determined at run time by the connection.</summary>
    public bool IsAny => _isAny;

    public override string ToString() => Name;
}
