namespace BZTerrainEditor.Engine.Types;

/// <summary>
/// How a cluster applies a layer's texture (TER v6 LayerConfig bits 7–6, "MM").
/// </summary>
public enum UVMode : byte
{
    /// <summary>Straight planar tiling of the texture across the surface.</summary>
    Planar = 0,
    /// <summary>Breaks up the regular repeat so a tiled pattern is not obvious.</summary>
    AntiTiling = 1,
    /// <summary>Projects the texture along all three axes; best for hills and some cliffs.</summary>
    Triplanar = 2,
    /// <summary>Locks the mapping to the vertical axis; best for cliffs and walls.</summary>
    WallLock = 3,
}

/// <summary>
/// The orientation a cluster applies to a layer's texture (TER v6 LayerConfig bits 5–3, "RRR"):
/// the eight symmetries of a square — rotation in 90° steps, optionally mirrored. Treated as an
/// opaque state: the game's own flip/rotation decomposition is not reliable.
/// </summary>
public enum TileSymmetry : byte
{
    /// <summary>No transform.</summary>
    Identity = 0,
    /// <summary>Rotated 90°.</summary>
    Rotate90 = 1,
    /// <summary>Rotated 180°.</summary>
    Rotate180 = 2,
    /// <summary>Rotated 270°.</summary>
    Rotate270 = 3,
    /// <summary>Mirrored.</summary>
    Mirror = 4,
    /// <summary>Mirrored, then rotated 90° (a diagonal mirror).</summary>
    MirrorRotate90 = 5,
    /// <summary>Mirrored, then rotated 180°.</summary>
    MirrorRotate180 = 6,
    /// <summary>Mirrored, then rotated 270° (a diagonal mirror).</summary>
    MirrorRotate270 = 7,
}

/// <summary>
/// The texture tiling scale a cluster applies to a layer (TER v6 LayerConfig bits 2–0, "TTT").
/// The member name is the scale factor; the underlying value is the file's scale index.
/// </summary>
public enum TileScale : byte
{
    /// <summary>1.00× (default).</summary>
    One = 0,
    /// <summary>1.50×.</summary>
    OneAndHalf = 1,
    /// <summary>2.00×.</summary>
    Two = 2,
    /// <summary>4.00×.</summary>
    Four = 3,
    /// <summary>8.00×.</summary>
    Eight = 4,
    /// <summary>0.25×.</summary>
    Quarter = 5,
    /// <summary>0.50×.</summary>
    Half = 6,
    /// <summary>0.75×.</summary>
    ThreeQuarters = 7,
}