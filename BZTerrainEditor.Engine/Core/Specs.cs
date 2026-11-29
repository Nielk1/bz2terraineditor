namespace BZTerrainEditor.Engine.Core;

/// <summary>Declarative description of a node port (name + data type).</summary>
public sealed class PortSpec
{
    public PortSpec(string name, Type dataType, string? description = null)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Port name must not be empty.", nameof(name)) : name;
        DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
        Description = description;
    }

    public string Name { get; }
    public Type DataType { get; }
    public string? Description { get; }

    public override string ToString() => Name;
}

/// <summary>Declarative description of a node parameter (a settable configuration value).</summary>
public sealed class ParameterSpec
{
    public ParameterSpec(string name, Type dataType, object? defaultValue = null, string? description = null)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Parameter name must not be empty.", nameof(name)) : name;
        DataType = dataType ?? throw new ArgumentNullException(nameof(dataType));
        DefaultValue = defaultValue;
        Description = description;
    }

    public string Name { get; }
    public Type DataType { get; }
    public object? DefaultValue { get; }
    public string? Description { get; }
}
