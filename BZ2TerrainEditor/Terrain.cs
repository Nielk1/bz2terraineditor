using System;
using System.IO;
using System.Threading.Tasks;
using Bz2TerFile;

namespace BZ2TerrainEditor
{
    /// <summary>
    /// Represents a BattleZone II terrain. Delegates file I/O to BZMapTools (TerFileBase)
    /// while maintaining the [x, y] indexing convention expected by the Editor UI.
    /// Thread-safe: use <see cref="LockObject"/> for external synchronization.
    /// </summary>
    public class Terrain
    {
        public readonly int CLUSTER_SIZE;

        #region Fields

        public Int16 GridMinX;
        public Int16 GridMinZ;
        public Int16 GridMaxX;
        public Int16 GridMaxZ;

        public int Width => GridMaxX - GridMinX;
        public int Height => GridMaxZ - GridMinZ;

        public readonly UInt32 Version;

        public readonly short[,] HeightMap;
        public readonly float[,] HeightMapFloat;
        public readonly RGB[,] ColorMap;
        public readonly byte[,] NormalMap;
        public readonly byte[,] AlphaMap1;
        public readonly byte[,] AlphaMap2;
        public readonly byte[,] AlphaMap3;
        public readonly CellType[,] CellMap;
        public readonly uint[,] InfoMap;
        public const int TILE_LAYERS = 4;
        public readonly byte[,,] LayerConfig;

        private short heightMapMin;
        private short heightMapMax;
        private float heightMapFloatMin;
        private float heightMapFloatMax;
        public readonly float[,] TileAverageHeight;
        public readonly float[,] TileFlatness;
        private float tileFlatnessMapMax;

        /// <summary>Thread safety lock for terrain data access.</summary>
        public readonly object LockObject = new object();

        #endregion

        #region Properties

        public short HeightMapMin => heightMapMin;
        public short HeightMapMax => heightMapMax;
        public float HeightMapFloatMin => heightMapFloatMin;
        public float HeightMapFloatMax => heightMapFloatMax;
        public float TileFlatnessMapMax => tileFlatnessMapMax;

        #endregion

        #region Constructors

        public Terrain(UInt32 version, Int16 gridMinX, Int16 gridMinZ, Int16 gridMaxX, Int16 gridMaxZ)
        {
            this.Version = version;
            this.GridMinX = gridMinX;
            this.GridMinZ = gridMinZ;
            this.GridMaxX = gridMaxX;
            this.GridMaxZ = gridMaxZ;
            this.CLUSTER_SIZE = version < 4 ? 4 : 16;

            int width = this.Width;
            int height = this.Height;
            int tileW = width / CLUSTER_SIZE;
            int tileH = height / CLUSTER_SIZE;

            this.HeightMap = new short[width, height];
            this.HeightMapFloat = new float[width, height];
            this.ColorMap = new RGB[width, height];
            this.NormalMap = new byte[width, height];
            this.AlphaMap1 = new byte[width, height];
            this.AlphaMap2 = new byte[width, height];
            this.AlphaMap3 = new byte[width, height];
            this.CellMap = new CellType[width, height];
            this.InfoMap = new uint[tileW, tileH];
            this.LayerConfig = new byte[TILE_LAYERS, tileW, tileH];
            this.TileAverageHeight = new float[tileW, tileH];
            this.TileFlatness = new float[tileW, tileH];

            this.heightMapMin = short.MaxValue;
            this.heightMapMax = short.MinValue;
            this.heightMapFloatMin = float.MaxValue;
            this.heightMapFloatMax = float.MinValue;
            this.tileFlatnessMapMax = 0;
        }

        #endregion

        #region Static Read (delegates to BZMapTools)

        /// <summary>
        /// Reads a TER file from disk synchronously.
        /// Delegates to BZMapTools' TerFileBase for the actual file parsing,
        /// then transposes data into the [x, y] convention used by the Editor.
        /// </summary>
        public static Terrain Read(string filePath)
        {
            TerFileBase ter = TerFileBase.Read(filePath);
            return FromTerFile(ter);
        }

        /// <summary>
        /// Reads a TER file asynchronously (off the UI thread).
        /// </summary>
        public static Task<Terrain> ReadAsync(string filePath)
        {
            return Task.Run(() => Read(filePath));
        }

        /// <summary>
        /// Creates a Terrain from a BZMapTools TerFileBase instance, transposing
        /// from [y, x] (TerFile) to [x, y] (Editor) convention.
        /// </summary>
        private static Terrain FromTerFile(TerFileBase ter)
        {
            int width = ter.Width;
            int height = ter.Height;
            int clusterSize = ter.CLUSTER_SIZE;
            int tileW = width / clusterSize;
            int tileH = height / clusterSize;

            var t = new Terrain(ter.Version, ter.GridMinX, ter.GridMinZ, ter.GridMaxX, ter.GridMaxZ);

            short heightMin = short.MaxValue, heightMax = short.MinValue;
            float floatMin = float.MaxValue, floatMax = float.MinValue;

            if (ter is BZ2TerFile bz2)
            {
                var src = bz2.HeightMap; // [y, x]
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        short v = src[y, x];
                        t.HeightMap[x, y] = v;
                        if (v < heightMin) heightMin = v;
                        if (v > heightMax) heightMax = v;
                    }
                var srcN = bz2.NormalMap; // [y, x]
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        t.NormalMap[x, y] = srcN[y, x];
            }
            else if (ter is BZCCTerFile bzcc)
            {
                var src = bzcc.HeightMap; // [y, x]
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        float v = src[y, x];
                        t.HeightMapFloat[x, y] = v;
                        if (v < floatMin) floatMin = v;
                        if (v > floatMax) floatMax = v;
                    }
            }

            t.heightMapMin = heightMin;
            t.heightMapMax = heightMax;
            t.heightMapFloatMin = floatMin;
            t.heightMapFloatMax = floatMax;

            // Transpose ColorMap
            var colorSrc = ter.ColorMap; // [y, x]
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var c = colorSrc[y, x];
                    t.ColorMap[x, y] = new RGB(c.R, c.G, c.B);
                }

            // Transpose Alpha maps
            for (int layer = 0; layer < 3; layer++)
            {
                var alphaSrc = ter.Alpha[layer]; // [y, x]
                byte[,] target = layer == 0 ? t.AlphaMap1 : (layer == 1 ? t.AlphaMap2 : t.AlphaMap3);
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        target[x, y] = alphaSrc[y, x];
            }

            // Transpose CellMap
            var cellSrc = ter.Cell; // [y, x]
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    t.CellMap[x, y] = (CellType)cellSrc[y, x];

            // Transpose InfoMap (cluster-level)
            var infoSrc = ter.Info; // [ty, tx]
            for (int ty = 0; ty < tileH; ty++)
                for (int tx = 0; tx < tileW; tx++)
                    t.InfoMap[tx, ty] = infoSrc[ty, tx];

            // Transpose LayerConfig
            for (int l = 0; l < TILE_LAYERS; l++)
            {
                var lcSrc = ter.LayerConfig[l]; // [ty, tx]
                for (int ty = 0; ty < tileH; ty++)
                    for (int tx = 0; tx < tileW; tx++)
                        t.LayerConfig[l, tx, ty] = lcSrc[ty, tx];
            }

            t.RegenerateDerivativeData();
            return t;
        }

        #endregion

        #region Write (save to file)

        /// <summary>Saves the terrain to a TER file synchronously.</summary>
        public void Write(string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8))
            {
                // Version 0 TER files have no header (no magic, version, or grid bounds)
                if (this.Version > 0)
                {
                    writer.Write((UInt32)0x52524554u); // 'TERR'
                    writer.Write(this.Version);
                    writer.Write(this.GridMinX);
                    writer.Write(this.GridMinZ);
                    writer.Write(this.GridMaxX);
                    writer.Write(this.GridMaxZ);
                }

                for (int y = 0; y < this.Height; y += CLUSTER_SIZE)
                    for (int x = 0; x < this.Width; x += CLUSTER_SIZE)
                        WriteCluster(writer, x, y);
            }
        }

        private void WriteCluster(BinaryWriter writer, int x, int y)
        {
            bool haveHeight = true, haveColor = true, haveAlpha1 = true, haveAlpha2 = true, haveAlpha3 = true, haveCell = true;

            if (Version >= 5)
            {
                if (Version < 4)
                {
                    short h = this.HeightMap[x, y];
                    for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                        for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                            if (this.HeightMap[x + cx, y + cy] != h) { haveHeight = false; break; }
                }
                else
                {
                    float h = this.HeightMapFloat[x, y];
                    for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                        for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                            if (this.HeightMapFloat[x + cx, y + cy] != h) { haveHeight = false; break; }
                }
                RGB c = this.ColorMap[x, y];
                for (int cy = 0; cy < CLUSTER_SIZE && haveColor; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                        if (this.ColorMap[x + cx, y + cy] != c) { haveColor = false; break; }
                for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                    {
                        if (this.AlphaMap1[x + cx, y + cy] != this.AlphaMap1[x, y]) haveAlpha1 = false;
                        if (this.AlphaMap2[x + cx, y + cy] != this.AlphaMap2[x, y]) haveAlpha2 = false;
                        if (this.AlphaMap3[x + cx, y + cy] != this.AlphaMap3[x, y]) haveAlpha3 = false;
                        if (this.CellMap[x + cx, y + cy] != this.CellMap[x, y]) haveCell = false;
                    }

                byte flags = 0;
                if (!haveHeight) flags |= 0x01;
                if (!haveColor) flags |= 0x02;
                if (!haveAlpha1) flags |= 0x04;
                if (!haveAlpha2) flags |= 0x08;
                if (!haveAlpha3) flags |= 0x10;
                if (!haveCell) flags |= 0x20;
                writer.Write(flags);
            }

            WriteClusterData(writer, x, y, haveHeight, haveColor, haveAlpha1, haveAlpha2, haveAlpha3, haveCell);
        }

        private void WriteClusterData(BinaryWriter writer, int x, int y,
            bool haveHeight, bool haveColor, bool haveAlpha1, bool haveAlpha2, bool haveAlpha3, bool haveCell)
        {
            if (Version < 3)
            {
                // BZ2 v0-v2 (see the BZ2 engine's MapCluster::LoadOld): expanded 5x5
                // blocks, the tile index is stored before the cell data, and v0 has
                // no cell data at all (each v0 cluster is 254 bytes).
                WriteExpanded(writer, (int cx, int cy) => this.HeightMap[x + Math.Min(cx, CLUSTER_SIZE - 1), y + Math.Min(cy, CLUSTER_SIZE - 1)]);
                WriteExpandedB(writer, (int cx, int cy) => this.NormalMap[x + Math.Min(cx, CLUSTER_SIZE - 1), y + Math.Min(cy, CLUSTER_SIZE - 1)]);
                WriteExpandedRGB(writer, (int cx, int cy) => this.ColorMap[x + Math.Min(cx, CLUSTER_SIZE - 1), y + Math.Min(cy, CLUSTER_SIZE - 1)]);

                // Alpha layer 0 slot (5x5): present in the file but unused by the engine
                for (int i = 0; i < 25; i++) writer.Write((byte)0);
                WriteAlpha(writer, this.AlphaMap1, x, y, false);
                WriteAlpha(writer, this.AlphaMap2, x, y, false);
                WriteAlpha(writer, this.AlphaMap3, x, y, false);

                // Tile indices (4 bytes, one nibble per layer) -- stored before the cell data
                // in v0-v2 (see the BZ2 engine's MapCluster::LoadOld and BZMapTools' ReadClusterTile)
                uint v0info = this.InfoMap[x / CLUSTER_SIZE, y / CLUSTER_SIZE];
                writer.Write((byte)(v0info & 0xF));
                writer.Write((byte)((v0info >> 4) & 0xF));
                writer.Write((byte)((v0info >> 8) & 0xF));
                writer.Write((byte)((v0info >> 12) & 0xF));

                // Cell map (5x5) -- v1 and v2 only; v0 has no cell data
                if (Version > 0)
                {
                    for (int cy = 0; cy < CLUSTER_SIZE + 1; cy++)
                        for (int cx = 0; cx < CLUSTER_SIZE + 1; cx++)
                            writer.Write((byte)this.CellMap[x + Math.Min(cx, CLUSTER_SIZE - 1), y + Math.Min(cy, CLUSTER_SIZE - 1)]);
                }

                // Build value -- v2 only
                if (Version > 1) writer.Write((byte)0);
                return;
            }

            if (Version < 4)
            {
                // BZ2 v3 (see the BZ2 engine's MapCluster::LoadOld): fixed-size 4x4
                // blocks, no compression flags (each v3 cluster is 164 bytes)
                WriteRaw(writer, (int cx, int cy) => this.HeightMap[x + cx, y + cy]);
                WriteRawB(writer, (int cx, int cy) => this.NormalMap[x + cx, y + cy]);
                WriteRawRGB(writer, (int cx, int cy) => this.ColorMap[x + cx, y + cy]);
                WriteRawB(writer, (int cx, int cy) => this.AlphaMap1[x + cx, y + cy]);
                WriteRawB(writer, (int cx, int cy) => this.AlphaMap2[x + cx, y + cy]);
                WriteRawB(writer, (int cx, int cy) => this.AlphaMap3[x + cx, y + cy]);
                for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                        writer.Write((byte)this.CellMap[x + cx, y + cy]);
                writer.Write(this.InfoMap[x / CLUSTER_SIZE, y / CLUSTER_SIZE]);
                return;
            }

            // BZCC v4: fixed-size 16x16 blocks, no compression flags (see MapCluster::LoadV4)
            // BZCC v5+: compression flags; each block is a full 16x16 or a single value
            bool single = Version >= 5; // per-value compression is only valid for v5+

            // Height map (float)
            if (single && haveHeight) writer.Write(this.HeightMapFloat[x, y]);
            else WriteRawF(writer, (int cx, int cy) => this.HeightMapFloat[x + cx, y + cy]);

            // Color map
            if (single && haveColor)
            {
                RGB c = this.ColorMap[x, y];
                writer.Write(c.R); writer.Write(c.G); writer.Write(c.B);
            }
            else
            {
                for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                    {
                        RGB cc = this.ColorMap[x + cx, y + cy];
                        writer.Write(cc.R); writer.Write(cc.G); writer.Write(cc.B);
                    }
            }

            // Alpha maps
            WriteAlpha(writer, this.AlphaMap1, x, y, single && haveAlpha1);
            WriteAlpha(writer, this.AlphaMap2, x, y, single && haveAlpha2);
            WriteAlpha(writer, this.AlphaMap3, x, y, single && haveAlpha3);

            // Cell map
            if (single && haveCell) writer.Write((byte)this.CellMap[x, y]);
            else
            {
                for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                        writer.Write((byte)this.CellMap[x + cx, y + cy]);
            }

            // Info map
            writer.Write(this.InfoMap[x / CLUSTER_SIZE, y / CLUSTER_SIZE]);

            // Layer config (v6+)
            if (Version >= 6)
                for (int l = 0; l < TILE_LAYERS; l++)
                    writer.Write(this.LayerConfig[l, x / CLUSTER_SIZE, y / CLUSTER_SIZE]);
        }

        private void WriteAlpha(BinaryWriter writer, byte[,] map, int x, int y, bool compressed)
        {
            if (Version < 3)
            {
                for (int cy = 0; cy < CLUSTER_SIZE + 1; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE + 1; cx++)
                        writer.Write(map[x + Math.Min(cx, CLUSTER_SIZE - 1), y + Math.Min(cy, CLUSTER_SIZE - 1)]);
            }
            else if (compressed) writer.Write(map[x, y]);
            else
            {
                for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                    for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                        writer.Write(map[x + cx, y + cy]);
            }
        }

        private static void WriteExpanded(BinaryWriter w, Func<int, int, short> getter)
        { for (int cy = 0; cy < 5; cy++) for (int cx = 0; cx < 5; cx++) w.Write(getter(Math.Min(cx,3), Math.Min(cy,3))); }
        private static void WriteExpandedB(BinaryWriter w, Func<int, int, byte> getter)
        { for (int cy = 0; cy < 5; cy++) for (int cx = 0; cx < 5; cx++) w.Write(getter(Math.Min(cx,3), Math.Min(cy,3))); }
        private static void WriteExpandedRGB(BinaryWriter w, Func<int, int, RGB> getter)
        { for (int cy = 0; cy < 5; cy++) for (int cx = 0; cx < 5; cx++) { RGB c = getter(Math.Min(cx,3), Math.Min(cy,3)); w.Write(c.R); w.Write(c.G); w.Write(c.B); } }
        private static void WriteRaw(BinaryWriter w, Func<int, int, short> getter)
        { for (int cy = 0; cy < 4; cy++) for (int cx = 0; cx < 4; cx++) w.Write(getter(cx, cy)); }
        // BZCC (v4+) clusters are 16x16 vertices; the float height block must be 16x16
        // to match BZCCTerFile.ReadClusterHeights (which reads CLUSTER_SIZE^2 floats).
        private static void WriteRawF(BinaryWriter w, Func<int, int, float> getter)
        { for (int cy = 0; cy < 16; cy++) for (int cx = 0; cx < 16; cx++) w.Write(getter(cx, cy)); }
        private static void WriteRawB(BinaryWriter w, Func<int, int, byte> getter)
        { for (int cy = 0; cy < 4; cy++) for (int cx = 0; cx < 4; cx++) w.Write(getter(cx, cy)); }
        private static void WriteRawRGB(BinaryWriter w, Func<int, int, RGB> getter)
        { for (int cy = 0; cy < 4; cy++) for (int cx = 0; cx < 4; cx++) { RGB c = getter(cx, cy); w.Write(c.R); w.Write(c.G); w.Write(c.B); } }

        /// <summary>Saves the terrain to a TER file asynchronously.</summary>
        public Task WriteAsync(string filePath)
        {
            return Task.Run(() => Write(filePath));
        }

        #endregion

        #region Data Manipulation

        /// <summary>Translates all height values by the given amount.</summary>
        public void Translate(int translation)
        {
            if (Version < 4)
                for (int y = 0; y < this.Height; y++)
                    for (int x = 0; x < this.Width; x++)
                        this.HeightMap[x, y] = (short)(this.HeightMap[x, y] + translation);
            else
                for (int y = 0; y < this.Height; y++)
                    for (int x = 0; x < this.Width; x++)
                        this.HeightMapFloat[x, y] += translation;
            RegenerateDerivativeData();
        }

        /// <summary>Recalculates tile-level derivative data (average height, flatness).</summary>
        public void RegenerateDerivativeData()
        {
            int tileW = this.Width / CLUSTER_SIZE;
            int tileH = this.Height / CLUSTER_SIZE;
            tileFlatnessMapMax = 0;

            for (int ty = 0; ty < tileH; ty++)
                for (int tx = 0; tx < tileW; tx++)
                {
                    float sum = 0, min = float.MaxValue, max = float.MinValue;
                    for (int cy = 0; cy < CLUSTER_SIZE; cy++)
                        for (int cx = 0; cx < CLUSTER_SIZE; cx++)
                        {
                            float h = (Version < 4)
                                ? this.HeightMap[tx * CLUSTER_SIZE + cx, ty * CLUSTER_SIZE + cy]
                                : this.HeightMapFloat[tx * CLUSTER_SIZE + cx, ty * CLUSTER_SIZE + cy];
                            sum += h;
                            if (h < min) min = h;
                            if (h > max) max = h;
                        }
                    this.TileAverageHeight[tx, ty] = sum / (CLUSTER_SIZE * CLUSTER_SIZE);
                    float flatness = max - min;
                    this.TileFlatness[tx, ty] = flatness;
                    if (flatness > tileFlatnessMapMax) tileFlatnessMapMax = flatness;
                }
        }

        #endregion

        #region Tile Accessors (V6+)

        /// <summary>Gets the UV mode for the given layer at the specified tile position.</summary>
        public int GetTileUVMode(int layer, int x, int y) => (LayerConfig[layer, x, y] >> 6) & 0x3;
        /// <summary>Gets the flip flag for the given layer at the specified tile position.</summary>
        public int GetTileFlip(int layer, int x, int y) => (LayerConfig[layer, x, y] >> 5) & 0x1;
        /// <summary>Gets the rotation for the given layer at the specified tile position.</summary>
        public int GetTileRotation(int layer, int x, int y) => (LayerConfig[layer, x, y] >> 3) & 0x3;
        /// <summary>Gets the scale/feature for the given layer at the specified tile position.</summary>
        public int GetTileScale(int layer, int x, int y) => LayerConfig[layer, x, y] & 0x7;

        /// <summary>Sets the UV mode for the given layer at the specified tile position.</summary>
        public void SetTileUVMode(int layer, int x, int y, int value)
        {
            byte config = LayerConfig[layer, x, y];
            config = (byte)((config & ~(0x3 << 6)) | ((value & 0x3) << 6));
            LayerConfig[layer, x, y] = config;
        }
        /// <summary>Sets the flip flag for the given layer at the specified tile position.</summary>
        public void SetTileFlip(int layer, int x, int y, int value)
        {
            byte config = LayerConfig[layer, x, y];
            config = (byte)((config & ~(0x1 << 5)) | ((value & 0x1) << 5));
            LayerConfig[layer, x, y] = config;
        }
        /// <summary>Sets the rotation for the given layer at the specified tile position.</summary>
        public void SetTileRotation(int layer, int x, int y, int value)
        {
            byte config = LayerConfig[layer, x, y];
            config = (byte)((config & ~(0x3 << 3)) | ((value & 0x3) << 3));
            LayerConfig[layer, x, y] = config;
        }
        /// <summary>Sets the scale/feature for the given layer at the specified tile position.</summary>
        public void SetTileScale(int layer, int x, int y, int value)
        {
            byte config = LayerConfig[layer, x, y];
            config = (byte)((config & ~0x7) | (value & 0x7));
            LayerConfig[layer, x, y] = config;
        }

        #endregion

        #region Height Manipulation

        /// <summary>Updates the min/max tracking values after height changes.</summary>
        public void UpdateMinMax()
        {
            if (Version < 4)
            {
                heightMapMin = short.MaxValue;
                heightMapMax = short.MinValue;
                for (int y = 0; y < this.Height; y++)
                    for (int x = 0; x < this.Width; x++)
                    {
                        short v = this.HeightMap[x, y];
                        if (v < heightMapMin) heightMapMin = v;
                        if (v > heightMapMax) heightMapMax = v;
                    }
            }
            else
            {
                heightMapFloatMin = float.MaxValue;
                heightMapFloatMax = float.MinValue;
                for (int y = 0; y < this.Height; y++)
                    for (int x = 0; x < this.Width; x++)
                    {
                        float v = this.HeightMapFloat[x, y];
                        if (v < heightMapFloatMin) heightMapFloatMin = v;
                        if (v > heightMapFloatMax) heightMapFloatMax = v;
                    }
            }
            RegenerateDerivativeData();
        }

        /// <summary>Rescales all height values from [origMin, origMax] to [newMin, newMax].</summary>
        public void RescaleHeight(float origMin, float origMax, float newMin, float newMax)
        {
            float origRange = origMax - origMin;
            float newRange = newMax - newMin;
            if (origRange == 0) origRange = 1;
            if (Version < 4)
            {
                for (int y = 0; y < this.Height; y++)
                    for (int x = 0; x < this.Width; x++)
                    {
                        float norm = (this.HeightMap[x, y] - origMin) / origRange;
                        this.HeightMap[x, y] = (short)(newMin + norm * newRange);
                    }
            }
            else
            {
                for (int y = 0; y < this.Height; y++)
                    for (int x = 0; x < this.Width; x++)
                    {
                        float norm = (this.HeightMapFloat[x, y] - origMin) / origRange;
                        this.HeightMapFloat[x, y] = newMin + norm * newRange;
                    }
            }
            UpdateMinMax();
        }

        /// <summary>Sets the pan/offset values (stored in header bounds).</summary>
        public void SetPan(int offsetX, int offsetZ)
        {
            this.GridMinX = (short)(this.GridMinX + offsetX);
            this.GridMinZ = (short)(this.GridMinZ + offsetZ);
            this.GridMaxX = (short)(this.GridMaxX + offsetX);
            this.GridMaxZ = (short)(this.GridMaxZ + offsetZ);
        }

        #endregion
    }
}
