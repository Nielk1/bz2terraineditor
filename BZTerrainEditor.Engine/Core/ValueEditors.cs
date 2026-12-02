namespace BZTerrainEditor.Engine.Core;

/// <summary>
/// A UI-agnostic descriptor of HOW a slot's inline value is presented and edited. It is attached to
/// the slot (see <see cref="PortSpec.Editor"/>) rather than derived from the data type, so the same
/// type (e.g. string) can be edited as plain text, a file path, a color, and so on. The engine only
/// carries the descriptor; the editor UI maps each concrete type to a control.
/// </summary>
public interface IValueEditor { }

/// <summary>A plain text field.</summary>
public sealed class TextEditor : IValueEditor { }

/// <summary>A numeric field (integral or floating point).</summary>
public sealed class NumberEditor : IValueEditor { }

/// <summary>A yes/no toggle.</summary>
public sealed class BooleanEditor : IValueEditor { }

/// <summary>A dropdown over the enum's defined values.</summary>
public sealed class EnumEditor : IValueEditor { }

/// <summary>A color picker.</summary>
public sealed class ColorEditor : IValueEditor { }

/// <summary>A file path field with a browse dialog (open or save, optional file-type filter).</summary>
public sealed class FilePathEditor : IValueEditor
{
    /// <summary>Use a save dialog (true) instead of an open dialog (false).</summary>
    public bool IsSave { get; init; }

    /// <summary>Browse for a directory instead of a file.</summary>
    public bool IsDirectory { get; init; }

    /// <summary>Optional file-type filter (e.g. "TER files (*.ter)|*.ter").</summary>
    public string? Filter { get; init; }
}

/// <summary>Helpers for choosing a sensible editor for a data type.</summary>
public static class ValueEditors
{
    /// <summary>A reasonable default editor for <paramref name="type"/> (falling back to text).</summary>
    public static IValueEditor EditorFor(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));
        if (type == typeof(string)) return new TextEditor();
        if (type == typeof(bool)) return new BooleanEditor();
        if (type.IsEnum) return new EnumEditor();
        if (type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(byte)
            || type == typeof(uint) || type == typeof(ulong) || type == typeof(ushort) || type == typeof(sbyte)
            || type == typeof(float) || type == typeof(double) || type == typeof(decimal) || type == typeof(char))
            return new NumberEditor();
        return new TextEditor();
    }
}