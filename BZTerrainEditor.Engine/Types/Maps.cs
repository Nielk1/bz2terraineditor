namespace BZTerrainEditor.Engine.Types;

/// <summary>Flattened 24-bit RGB vertex map (row-major, 3 bytes per pixel).</summary>
public sealed record ColorMapRgb24
{
    public int W { get; }
    public int H { get; }
    public byte[] Rgb { get; }

    public ColorMapRgb24(int w, int h, byte[] rgb)
    {
        W = w;
        H = h;
        Rgb = rgb ?? throw new ArgumentNullException(nameof(rgb));
        if (Rgb.Length != (long)W * H * 3)
            throw new ArgumentException($"Rgb length {Rgb.Length} does not match W*H*3 ({(long)W * H * 3}).", nameof(rgb));
    }
}

/// <summary>Flattened 8-bit alpha map (row-major, 1 byte per pixel).</summary>
public sealed record AlphaMap8
{
    public int W { get; }
    public int H { get; }
    public byte[] A { get; }

    public AlphaMap8(int w, int h, byte[] a)
    {
        W = w;
        H = h;
        A = a ?? throw new ArgumentNullException(nameof(a));
        if (A.Length != (long)W * H)
            throw new ArgumentException($"A length {A.Length} does not match W*H ({(long)W * H}).", nameof(a));
    }
}

/// <summary>Flattened per-vertex enum map (row-major, one element per pixel).</summary>
public sealed record FlagsMap<TEnum> where TEnum : unmanaged, Enum
{
    public int W { get; }
    public int H { get; }
    public TEnum[] Data { get; }

    public FlagsMap(int w, int h, TEnum[] data)
    {
        W = w;
        H = h;
        Data = data ?? throw new ArgumentNullException(nameof(data));
        if (Data.Length != (long)W * H)
            throw new ArgumentException($"Data length {Data.Length} does not match W*H ({(long)W * H}).", nameof(data));
    }
}

/// <summary>
/// A rendered 8-bit image (either "gray8" with W*H pixels, or "rgb24" with W*H*3 bytes).
/// UI-agnostic on purpose: WPF can wrap it in a BitmapSource, the CLI can write it as PBM.
/// </summary>
public sealed record ImageMap8
{
    public int W { get; }
    public int H { get; }
    public byte[] Pixels { get; }
    public string Format { get; }

    public ImageMap8(int w, int h, byte[] pixels, string format)
    {
        W = w;
        H = h;
        Pixels = pixels ?? throw new ArgumentNullException(nameof(pixels));
        Format = format ?? throw new ArgumentNullException(nameof(format));
        var expected = Format == "rgb24" ? (long)W * H * 3 : (long)W * H;
        if (Pixels.Length != expected)
            throw new ArgumentException($"Pixels length {Pixels.Length} does not match the '{Format}' layout ({expected}).", nameof(pixels));
    }
}

