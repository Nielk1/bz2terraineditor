namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// A named workflow input (e.g. a file path or a numeric setting) that can be pinned
/// from the UI or the command line. Node parameters bind to it via a <see cref="GlobalReference"/>.
/// </summary>
public sealed class GlobalVariable
{
    public string Name { get; set; } = "";
    public Type DataType { get; set; } = typeof(string);
    public object? Value { get; set; }
}

/// <summary>A marker stored in a node parameter that binds it to a <see cref="GlobalVariable"/> by name.</summary>
public sealed class GlobalReference
{
    public GlobalReference(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Global name must not be empty.", nameof(name)) : name;
    }

    public string Name { get; }

    public override string ToString() => "$" + Name;
}
