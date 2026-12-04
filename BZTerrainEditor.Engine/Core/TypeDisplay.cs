namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// Consistent, human-friendly short names for data types (e.g. <c>float</c> → "Float32",
/// <c>Int16[,]</c> → "Int16[,]"). Used for node display names and port labels so a type reads the
/// same everywhere instead of leaking CLR names such as "Single".
/// </summary>
public static class TypeDisplay
{
    public static string Name(Type type)
    {
        if (type is null) return string.Empty;
        if (type.IsArray)
        {
            var element = Name(type.GetElementType()!);
            return $"{element}[{new string(',', type.GetArrayRank() - 1)}]";
        }
        return type.Name switch
        {
            "Object" => "Any",
            "Single" => "Float32",
            "Double" => "Float64",
            "SByte" => "Int8",
            "Byte" => "UInt8",
            "Boolean" => "Bool",
            _ => type.Name,
        };
    }
}