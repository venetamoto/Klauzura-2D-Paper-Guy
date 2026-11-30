using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

// Kresbu ztmavi, aby mela stejny ton jako ostatni snimky: alfa a -> 1 - (1 - a)^k (svetle tahy ztmavnou vic).
static class Ztmavit
{
    public static void Udelej(string cesta, float k)
    {
        Bitmap src = new Bitmap(cesta);
        Bitmap dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
        for (int y = 0; y < src.Height; y++)
            for (int x = 0; x < src.Width; x++)
            {
                Color c = src.GetPixel(x, y);
                float a = c.A / 255f;
                a = 1f - MathF.Pow(1f - a, k);
                dst.SetPixel(x, y, Color.FromArgb((int)Math.Round(a * 255), c.R, c.G, c.B));
            }
        src.Dispose();
        dst.Save(cesta + ".tmp.png", ImageFormat.Png);
        dst.Dispose();
        File.Move(cesta + ".tmp.png", cesta, true);
        Console.WriteLine(Path.GetFileName(cesta) + ": ztmaveno " + k);
    }
}
