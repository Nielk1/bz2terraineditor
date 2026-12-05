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

        /// <summary>
        /// Creates a BZMapTools TerFileBase instance from this terrain, transposing from
        /// the Editor's [x, y] convention to the library's [y, x] convention (the inverse
        /// of <see cref="FromTerFile"/>).
        /// </summary>
        private TerFileBase ToTerFile()
        {
            return ToTerFile(this.Version);
        }

        /// <summary>
        /// Creates a BZMapTools TerFileBase instance for the given target <paramref name="version"/>,
        /// transposing from the Editor's [x, y] convention to the library's [y, x] convention
        /// (the inverse of <see cref="FromTerFile"/>). Use this only when the target version is in
        /// the same family as this terrain; cross-family saves go through <see cref="Write(string, uint)"/>.
        /// </summary>
        private TerFileBase ToTerFile(uint version)
        {
            int width = this.Width;
            int height = this.Height;
            int clusterSize = this.CLUSTER_SIZE;
            int tileW = width / clusterSize;
            int tileH = height / clusterSize;

            TerFileBase ter = version < 4
                ? (TerFileBase)new BZ2TerFile(version, GridMinX, GridMinZ, GridMaxX, GridMaxZ)
                : new BZCCTerFile(version, GridMinX, GridMinZ, GridMaxX, GridMaxZ);

            if (ter is BZ2TerFile bz2)
            {
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        bz2.HeightMap[y, x] = this.HeightMap[x, y];
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        bz2.NormalMap[y, x] = this.NormalMap[x, y];
            }
            else if (ter is BZCCTerFile bzcc)
            {
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        bzcc.HeightMap[y, x] = this.HeightMapFloat[x, y];
            }

            // Transpose ColorMap
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    RGB c = this.ColorMap[x, y];
                    ter.ColorMap[y, x] = new Color24(c.R, c.G, c.B);
                }

            // Transpose Alpha maps
            for (int layer = 0; layer < 3; layer++)
            {
                byte[,] src = layer == 0 ? this.AlphaMap1 : (layer == 1 ? this.AlphaMap2 : this.AlphaMap3);
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        ter.Alpha[layer][y, x] = src[x, y];
            }

            // Transpose CellMap
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    ter.Cell[y, x] = (Bz2TerFile.CellType)this.CellMap[x, y];

            // Transpose InfoMap (cluster-level)
            for (int ty = 0; ty < tileH; ty++)
                for (int tx = 0; tx < tileW; tx++)
                    ter.Info[ty, tx] = this.InfoMap[tx, ty];

            // Transpose LayerConfig
            for (int l = 0; l < TILE_LAYERS; l++)
                for (int ty = 0; ty < tileH; ty++)
                    for (int tx = 0; tx < tileW; tx++)
                        ter.LayerConfig[l][ty, tx] = this.LayerConfig[l, tx, ty];

            return ter;
        }

        /// <summary>Saves the terrain to a TER file synchronously, using the terrain's own version.</summary>
        public void Write(string filePath)
        {
            Write(filePath, this.Version);
        }

        /// <summary>
        /// Saves the terrain to a TER file synchronously as the given target <paramref name="targetVersion"/>
        /// (0-6). When the target is in the same family as this terrain the data is written verbatim;
        /// when crossing families the terrain is resampled first (BZ2→BZCC upsamples, BZCC→BZ2 downsamples).
        /// The in-memory terrain is left unchanged.
        /// </summary>
        public void Write(string filePath, uint targetVersion)
        {
            if (targetVersion > 6)
                throw new ArgumentOutOfRangeException(nameof(targetVersion), targetVersion, "Unsupported TER version (expected 0-6).");

            bool srcBz2 = this.Version < 4;
            bool dstBz2 = targetVersion < 4;

            if (srcBz2 == dstBz2)
            {
                // Same family (both BZ2 or both BZCC): write the data verbatim at the target version.
                ToTerFile(targetVersion).Write(filePath);
            }
            else if (srcBz2)
            {
                // BZ2 -> BZCC: upsample.
                UpsampleToBZCC(this, targetVersion).Write(filePath);
            }
            else
            {
                // BZCC -> BZ2: downsample.
                DownsampleToBZ2(this, targetVersion).Write(filePath);
            }
        }

        /// <summary>Saves the terrain to a TER file asynchronously, using the terrain's own version.</summary>
        public Task WriteAsync(string filePath)
        {
            return Task.Run(() => Write(filePath));
        }

        /// <summary>Saves the terrain to a TER file (as the given target version) asynchronously.</summary>
        public Task WriteAsync(string filePath, uint targetVersion)
        {
            return Task.Run(() => Write(filePath, targetVersion));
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

        #region Conversion (ported from BZCC's BZ2->BZCC load path)

        /// <summary>
        /// Converts this BZ2 (version &lt; 4) terrain to a BZCC (version 4) terrain using the
        /// same upscaling the game performs on load: each source cluster (4x4) is resampled
        /// to a 16x16 cluster with the selected kernel, and the grid bounds/dimensions are
        /// scaled by 4x (the cluster count is unchanged).
        ///
        /// Height, color, and the three alpha layers are upsampled. Cell types and normals
        /// are left to be regenerated from the upsampled heights (BZCC recomputes them on
        /// load; BZ2 is suspected to use the stored values - the Editor regenerates
        /// normals itself either way).
        /// </summary>
        public static Terrain UpsampleToBZCC(Terrain src, uint targetVersion = 6, Bz2TerFile.TerrainMath.UpsampleMode mode = Bz2TerFile.TerrainMath.UpsampleMode.Smooth)
        {
            if (src.Version >= 4)
                throw new ArgumentException("Source terrain must be BZ2 (version < 4).", nameof(src));
            if (targetVersion < 4 || targetVersion > 6)
                throw new ArgumentOutOfRangeException(nameof(targetVersion), targetVersion, "Target must be a BZCC version (4-6).");

            int srcCluster = src.CLUSTER_SIZE;          // 4
            int dstCluster = 16;
            int upscale = dstCluster / srcCluster;      // 4
            int srcW = src.Width, srcH = src.Height;
            int srcTileW = srcW / srcCluster;           // cluster count (unchanged)
            int srcTileH = srcH / srcCluster;

            // Grid bounds scale by `upscale` (e.g. +/-256 -> +/-1024). Guard Int16 overflow.
            short dstMinX = CheckedScale((int)src.GridMinX, upscale);
            short dstMinZ = CheckedScale((int)src.GridMinZ, upscale);
            short dstMaxX = CheckedScale((int)src.GridMaxX, upscale);
            short dstMaxZ = CheckedScale((int)src.GridMaxZ, upscale);

            var dst = new Terrain(targetVersion, dstMinX, dstMinZ, dstMaxX, dstMaxZ);
            int numCols = 3 * srcCluster;

            for (int ty = 0; ty < srcTileH; ty++)
            {
                for (int tx = 0; tx < srcTileW; tx++)
                {
                    float[] sH = new float[numCols * numCols];
                    float[] sR = new float[numCols * numCols];
                    float[] sG = new float[numCols * numCols];
                    float[] sB = new float[numCols * numCols];
                    float[] sA1 = new float[numCols * numCols];
                    float[] sA2 = new float[numCols * numCols];
                    float[] sA3 = new float[numCols * numCols];

                    // Collect the 3x3 neighborhood of source clusters (clamped at the edge).
                    for (int cz = 0; cz < 3; cz++)
                    {
                        for (int cx = 0; cx < 3; cx++)
                        {
                            int sy = (ty + cz - 1) * srcCluster;
                            int sx = (tx + cx - 1) * srcCluster;
                            for (int gy = 0; gy < srcCluster; gy++)
                            {
                                for (int gx = 0; gx < srcCluster; gx++)
                                {
                                    int iy = Math.Clamp(sy + gy, 0, srcH - 1);
                                    int ix = Math.Clamp(sx + gx, 0, srcW - 1);
                                    int idx = (cz * srcCluster + gy) * numCols + (cx * srcCluster + gx);
                                    sH[idx] = src.HeightMap[ix, iy];
                                    sR[idx] = src.ColorMap[ix, iy].R;
                                    sG[idx] = src.ColorMap[ix, iy].G;
                                    sB[idx] = src.ColorMap[ix, iy].B;
                                    sA1[idx] = src.AlphaMap1[ix, iy];
                                    sA2[idx] = src.AlphaMap2[ix, iy];
                                    sA3[idx] = src.AlphaMap3[ix, iy];
                                }
                            }
                        }
                    }

                    float[] dH = new float[dstCluster * dstCluster];
                    float[] dR = new float[dstCluster * dstCluster];
                    float[] dG = new float[dstCluster * dstCluster];
                    float[] dB = new float[dstCluster * dstCluster];
                    float[] dA1 = new float[dstCluster * dstCluster];
                    float[] dA2 = new float[dstCluster * dstCluster];
                    float[] dA3 = new float[dstCluster * dstCluster];

                    Bz2TerFile.TerrainMath.UpsampleCluster(sH, srcCluster, dstCluster, mode, dH);
                    Bz2TerFile.TerrainMath.UpsampleCluster(sR, srcCluster, dstCluster, mode, dR);
                    Bz2TerFile.TerrainMath.UpsampleCluster(sG, srcCluster, dstCluster, mode, dG);
                    Bz2TerFile.TerrainMath.UpsampleCluster(sB, srcCluster, dstCluster, mode, dB);
                    Bz2TerFile.TerrainMath.UpsampleCluster(sA1, srcCluster, dstCluster, mode, dA1);
                    Bz2TerFile.TerrainMath.UpsampleCluster(sA2, srcCluster, dstCluster, mode, dA2);
                    Bz2TerFile.TerrainMath.UpsampleCluster(sA3, srcCluster, dstCluster, mode, dA3);

                    int dy0 = ty * dstCluster, dx0 = tx * dstCluster;
                    for (int gy = 0; gy < dstCluster; gy++)
                    {
                        for (int gx = 0; gx < dstCluster; gx++)
                        {
                            int idx = gy * dstCluster + gx;
                            int x = dx0 + gx, y = dy0 + gy;
                            dst.HeightMap[x, y] = (short)dH[idx];
                            dst.HeightMapFloat[x, y] = dH[idx];
                            dst.ColorMap[x, y] = new RGB(
                                (byte)RoundClamp(dR[idx]), (byte)RoundClamp(dG[idx]), (byte)RoundClamp(dB[idx]));
                            dst.AlphaMap1[x, y] = (byte)RoundClamp(dA1[idx]);
                            dst.AlphaMap2[x, y] = (byte)RoundClamp(dA2[idx]);
                            dst.AlphaMap3[x, y] = (byte)RoundClamp(dA3[idx]);
                        }
                    }

                    // Cluster-level tile/layer settings map 1:1 between BZ2 and BZCC (same cluster grid).
                    dst.InfoMap[tx, ty] = src.InfoMap[tx, ty];
                    for (int l = 0; l < TILE_LAYERS; l++)
                        dst.LayerConfig[l, tx, ty] = src.LayerConfig[l, tx, ty];
                }
            }

            dst.UpdateMinMax();
            return dst;
        }

        /// <summary>
        /// Converts this BZCC (version &gt;= 4) terrain to a BZ2 (version 0-3) terrain by decimating
        /// each 16x16 cluster down to a 4x4 cluster (the cluster count is unchanged): every 4x4 block
        /// of source vertices is averaged into one destination vertex. This is the resolution-inverse
        /// of <see cref="UpsampleToBZCC"/> and is lossy (detail within each 4x4 block is discarded).
        /// Height, color, and the three alpha layers are averaged; cell types take the block's
        /// top-left value; per-cluster tile/layer settings map 1:1.
        /// </summary>
        public static Terrain DownsampleToBZ2(Terrain src, uint targetVersion = 0)
        {
            if (src.Version < 4)
                throw new ArgumentException("Source terrain must be BZCC (version >= 4).", nameof(src));
            if (targetVersion > 3)
                throw new ArgumentOutOfRangeException(nameof(targetVersion), targetVersion, "Target must be a BZ2 version (0-3).");

            int srcCluster = 16;                       // BZCC
            int dstCluster = 4;                        // BZ2
            int factor = srcCluster / dstCluster;      // 4

            int srcW = src.Width, srcH = src.Height;
            int dstW = srcW / factor, dstH = srcH / factor;
            int tileW = dstW / dstCluster;             // == srcW / 16
            int tileH = dstH / dstCluster;             // == srcH / 16

            // Grid bounds scale down by `factor` (e.g. +/-1024 -> +/-256); stays within Int16 range.
            short dstMinX = (short)((int)src.GridMinX / factor);
            short dstMinZ = (short)((int)src.GridMinZ / factor);
            short dstMaxX = (short)((int)src.GridMaxX / factor);
            short dstMaxZ = (short)((int)src.GridMaxZ / factor);

            var dst = new Terrain(targetVersion, dstMinX, dstMinZ, dstMaxX, dstMaxZ);
            float n = factor * factor;

            for (int ty = 0; ty < tileH; ty++)
            {
                for (int tx = 0; tx < tileW; tx++)
                {
                    for (int gy = 0; gy < dstCluster; gy++)
                    {
                        for (int gx = 0; gx < dstCluster; gx++)
                        {
                            int sx0 = tx * srcCluster + gx * factor;
                            int sy0 = ty * srcCluster + gy * factor;
                            float h = 0, r = 0, g = 0, b = 0, a1 = 0, a2 = 0, a3 = 0;
                            for (int dy = 0; dy < factor; dy++)
                                for (int dx = 0; dx < factor; dx++)
                                {
                                    int sx = sx0 + dx, sy = sy0 + dy;
                                    h += src.HeightMapFloat[sx, sy];
                                    r += src.ColorMap[sx, sy].R;
                                    g += src.ColorMap[sx, sy].G;
                                    b += src.ColorMap[sx, sy].B;
                                    a1 += src.AlphaMap1[sx, sy];
                                    a2 += src.AlphaMap2[sx, sy];
                                    a3 += src.AlphaMap3[sx, sy];
                                }

                            int x = tx * dstCluster + gx, y = ty * dstCluster + gy;
                            dst.HeightMap[x, y] = (short)(h / n);
                            dst.HeightMapFloat[x, y] = h / n;
                            dst.ColorMap[x, y] = new RGB((byte)(r / n), (byte)(g / n), (byte)(b / n));
                            dst.AlphaMap1[x, y] = (byte)(a1 / n);
                            dst.AlphaMap2[x, y] = (byte)(a2 / n);
                            dst.AlphaMap3[x, y] = (byte)(a3 / n);
                            dst.CellMap[x, y] = src.CellMap[sx0, sy0];
                        }
                    }

                    // Cluster-level data maps 1:1 between BZ2 and BZCC (same tile grid).
                    dst.InfoMap[tx, ty] = src.InfoMap[tx, ty];
                    for (int l = 0; l < TILE_LAYERS; l++)
                        dst.LayerConfig[l, tx, ty] = src.LayerConfig[l, tx, ty];
                }
            }

            dst.UpdateMinMax();
            return dst;
        }

        private static short CheckedScale(int value, int factor)
        {
            int scaled = value * factor;
            if (scaled < short.MinValue || scaled > short.MaxValue)
                throw new OverflowException($"Scaled grid bound {scaled} does not fit in Int16.");
            return (short)scaled;
        }

        private static float RoundClamp(float v)
        {
            int r = (int)System.MathF.Round(v);
            return r < 0 ? 0f : (r > 255 ? 255f : r);
        }

        #endregion
    }
}
