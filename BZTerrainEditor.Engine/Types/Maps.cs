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

/// <summary>Flattened 32-bit-float-per-channel RGB vertex map (row-major, 3 floats per pixel).</summary>
public sealed record ColorMapRgbF32
{
    public int W { get; }
    public int H { get; }
    public float[] Rgb { get; }

    public ColorMapRgbF32(int w, int h, float[] rgb)
    {
        W = w;
        H = h;
        Rgb = rgb ?? throw new ArgumentNullException(nameof(rgb));
        if (Rgb.Length != (long)W * H * 3)
            throw new ArgumentException($"Rgb length {Rgb.Length} does not match W*H*3 ({(long)W * H * 3}).", nameof(rgb));
    }
}

/// <summary>Flattened 32-bit RGBA vertex map (row-major, 4 bytes per pixel).</summary>
public sealed record ColorMapRgba32
{
    public int W { get; }
    public int H { get; }
    public byte[] Rgba { get; }

    public ColorMapRgba32(int w, int h, byte[] rgba)
    {
        W = w;
        H = h;
        Rgba = rgba ?? throw new ArgumentNullException(nameof(rgba));
        if (Rgba.Length != (long)W * H * 4)
            throw new ArgumentException($"Rgba length {Rgba.Length} does not match W*H*4 ({(long)W * H * 4}).", nameof(rgba));
    }
}

/// <summary>Flattened 32-bit-float-per-channel RGBA vertex map (row-major, 4 floats per pixel).</summary>
public sealed record ColorMapRgbaF32
{
    public int W { get; }
    public int H { get; }
    public float[] Rgba { get; }

    public ColorMapRgbaF32(int w, int h, float[] rgba)
    {
        W = w;
        H = h;
        Rgba = rgba ?? throw new ArgumentNullException(nameof(rgba));
        if (Rgba.Length != (long)W * H * 4)
            throw new ArgumentException($"Rgba length {Rgba.Length} does not match W*H*4 ({(long)W * H * 4}).", nameof(rgba));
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

/// <summary>Flattened per-element enum map (row-major, one element per pixel or cluster).</summary>
public sealed record EnumMap<TEnum> where TEnum : unmanaged, Enum
{
    public int W { get; }
    public int H { get; }
    public TEnum[] Data { get; }

    public EnumMap(int w, int h, TEnum[] data)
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

