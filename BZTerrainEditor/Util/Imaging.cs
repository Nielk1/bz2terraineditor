using System.Windows.Media;
using System.Windows.Media.Imaging;
using BZTerrainEditor.Engine.Types;

namespace BZTerrainEditor.Util;

/// <summary>Converts engine image types into WPF bitmaps (the engine itself stays UI-free).</summary>
public static class Imaging
{
    /// <summary>A frozen WPF bitmap for an <see cref="ImageMap8"/> ("gray8" → Gray8, "rgb24" → Bgr24).</summary>
    public static BitmapSource ToBitmapSource(ImageMap8 map)
    {
        if (map is null) throw new ArgumentNullException(nameof(map));

        if (map.Format == "rgb24")
        {
            // WPF's Bgr24 packs bytes B,G,R; our pixels are R,G,B — swap the channels.
            int rowBytes = map.W * 3;
            var bgr = new byte[map.H * rowBytes];
            for (int i = 0; i < map.Pixels.Length; i += 3)
            {
                bgr[i] = map.Pixels[i + 2];
                bgr[i + 1] = map.Pixels[i + 1];
                bgr[i + 2] = map.Pixels[i];
            }
            var bmp = BitmapSource.Create(map.W, map.H, 96, 96, PixelFormats.Bgr24, null, bgr, rowBytes);
            bmp.Freeze();
            return bmp;
        }

        // "gray8" (or anything the engine treats as 1 byte/pixel)
        var gray = BitmapSource.Create(map.W, map.H, 96, 96, PixelFormats.Gray8, null, (byte[])map.Pixels.Clone(), map.W);
        gray.Freeze();
        return gray;
    }
}