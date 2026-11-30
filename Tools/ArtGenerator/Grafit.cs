using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

// Kresba vic "tuzkou": zrnko grafitu (sum + sikme tahy) v alfe, barva sedy grafit misto cerne.
// Na miste, jen jednou.
static class Grafit
{
    public static void Udelej(string cesta)
    {
        var rnd = new Random(Path.GetFileName(cesta).GetHashCode());
        Bitmap src = new Bitmap(cesta);
        int w = src.Width, h = src.Height;
        float[] sum = new float[w * h];
        for (int i = 0; i < sum.Length; i++) sum[i] = (float)rnd.NextDouble();
        // sikme tahy tuzky: sum rozmazany po diagonale
        float[] tah = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float s = 0; int n = 0;
                for (int k = -3; k <= 3; k++)
                {
                    int xx = x + k, yy = y - k;
                    if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                    s += sum[yy * w + xx]; n++;
                }
                tah[y * w + x] = s / n;
            }

        Bitmap dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = src.GetPixel(x, y);
                if (c.A == 0) { dst.SetPixel(x, y, Color.Transparent); continue; }
                float a = c.A / 255f;
                float zrno = 0.55f * sum[y * w + x] + 0.45f * (tah[y * w + x] - 0.5f) * 2.2f + 0.2f;
                // plne plochy (plast) dostanou zrno vic, tenke cary min
                float k = a > 0.8f ? 0.3f : 0.18f;
                a = Math.Clamp(a * (1f - k + k * Math.Clamp(zrno, 0f, 1.3f)), 0f, 1f);
                int g = (int)(48 - 16 * a);
                dst.SetPixel(x, y, Color.FromArgb((int)Math.Round(a * 255), g, g, g + 5));
            }
        src.Dispose();
        dst.Save(cesta + ".tmp.png", ImageFormat.Png);
        dst.Dispose();
        File.Move(cesta + ".tmp.png", cesta, true);
        Console.WriteLine(Path.GetFileName(cesta) + ": grafit");
    }
}
