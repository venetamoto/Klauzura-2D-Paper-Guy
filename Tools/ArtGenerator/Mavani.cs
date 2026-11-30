using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Docasne kresby mavani (dokud autorka neposle svoje): kresba stani + rucicka tuzkou ve dvou polohach.
// Platno se rozsiri doprava o "pridat" px, kresba zustane na svem miste (pivot x se prepocita).
static class Mavani
{
    public static void Udelej(string zdroj, string cil1, string cil2, int pridat)
    {
        Bitmap src = new Bitmap(zdroj);
        PointF ramen = new PointF(src.Width * 0.775f, src.Height * 0.594f);
        Ruka(src, cil1, pridat, ramen, new PointF(ramen.X + 14, ramen.Y - 16), new PointF(ramen.X + 20, ramen.Y - 38), 11);
        Ruka(src, cil2, pridat, ramen, new PointF(ramen.X + 17, ramen.Y - 10), new PointF(ramen.X + 32, ramen.Y - 28), 23);
        Console.WriteLine("mavani: " + src.Width + " -> " + (src.Width + pridat) + " px sirky, pivot x * " + ((float)src.Width / (src.Width + pridat)).ToString("0.####"));
        src.Dispose();
    }

    static void Ruka(Bitmap src, string cil, int pridat, PointF a, PointF b, PointF c, int seed)
    {
        var rnd = new Random(seed);
        using var bmp = new Bitmap(src.Width + pridat, src.Height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            g.DrawImage(src, 0, 0, src.Width, src.Height);
            for (int pass = 0; pass < 2; pass++)
            {
                using var pen = new Pen(Color.FromArgb(pass == 0 ? 235 : 140, 20, 20, 22), pass == 0 ? 3.2f : 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                PointF j(PointF p) => new PointF(p.X + (float)(rnd.NextDouble() - 0.5) * 1.6f, p.Y + (float)(rnd.NextDouble() - 0.5) * 1.6f);
                g.DrawCurve(pen, new[] { j(a), j(b), j(c) });
                // dlan: kolecko a tri prsticky
                g.DrawEllipse(pen, c.X - 4, c.Y - 5, 8, 8);
                g.DrawLine(pen, j(new PointF(c.X - 3, c.Y - 4)), j(new PointF(c.X - 5, c.Y - 10)));
                g.DrawLine(pen, j(new PointF(c.X, c.Y - 5)), j(new PointF(c.X + 1, c.Y - 11)));
                g.DrawLine(pen, j(new PointF(c.X + 3, c.Y - 3)), j(new PointF(c.X + 7, c.Y - 8)));
            }
        }
        bmp.Save(cil, ImageFormat.Png);
    }
}
