using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Plosina ve stylu Ines: tuzkou vyšrafovana skvrna s mekkym okrajem, obrys nekolikrat obtazeny,
// volitelne dve ocicka (jako jeji kresby). Cerna nebo zelena (stetec).
static class InesPlosina
{
    public static void Kresli(string cil, int w, int h, int seed, bool zelena, bool oci)
    {
        var rnd = new Random(seed);
        Color barva = zelena ? Color.FromArgb(86, 128, 62) : Color.FromArgb(28, 28, 32);
        int okraj = Math.Max(6, Math.Min(w, h) / 6);
        using var bmp = new Bitmap(w + okraj * 2, h + okraj * 2, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            g.TranslateTransform(okraj, okraj);

            // tvar: kriva oble obdelnikova skvrna
            var tvar = new GraphicsPath();
            int n = 26;
            var pts = new PointF[n * 4];
            float r = Math.Min(w, h) * 0.45f;
            for (int i = 0; i < pts.Length; i++)
            {
                float t = i / (float)pts.Length * 4f;
                int strana = (int)t; float u = t - strana;
                float x = 0, y = 0;
                if (strana == 0) { x = r + (w - 2 * r) * u; y = 0; }
                else if (strana == 1) { x = w; y = r + (h - 2 * r) * u; }
                else if (strana == 2) { x = w - r - (w - 2 * r) * u; y = h; }
                else { x = 0; y = h - r - (h - 2 * r) * u; }
                x += J(rnd, h * 0.06f); y += J(rnd, h * 0.08f);
                pts[i] = new PointF(x, y);
            }
            tvar.AddClosedCurve(pts, 0.5f);

            // srafovani uvnitr: husté sikme tahy tuzkou
            g.SetClip(tvar);
            int tahu = (w + h) / 3;
            for (int i = 0; i < tahu; i++)
            {
                float x0 = (float)rnd.NextDouble() * (w + h) - h;
                using var p = new Pen(Color.FromArgb(70 + rnd.Next(110), barva), 1.5f + (float)rnd.NextDouble() * 2.5f);
                g.DrawLine(p, x0, h + 4, x0 + h * (0.7f + (float)rnd.NextDouble() * 0.6f), -4);
            }
            using (var b = new SolidBrush(Color.FromArgb(zelena ? 110 : 150, barva))) g.FillPath(b, tvar);
            g.ResetClip();

            // obrys 2-3x
            for (int k = 0; k < 3; k++)
            {
                var c = (GraphicsPath)tvar.Clone();
                using var m = new Matrix();
                m.Translate(J(rnd, 2f), J(rnd, 2f));
                c.Transform(m);
                using var p = new Pen(Color.FromArgb(k == 0 ? 230 : 120, barva), k == 0 ? 3.5f : 2f) { LineJoin = LineJoin.Round };
                g.DrawPath(p, c);
            }

            if (oci)
            {
                float oy = h * 0.42f, ox = w * 0.15f, d = h * 0.32f;
                foreach (float xx in new[] { ox, ox + d * 1.7f })
                {
                    using (var b = new SolidBrush(Color.FromArgb(245, 240, 238, 230))) g.FillEllipse(b, xx, oy - d / 2, d, d);
                    using (var p = new Pen(Color.FromArgb(230, 20, 20, 24), 2.5f)) g.DrawEllipse(p, xx, oy - d / 2, d, d);
                    using (var b = new SolidBrush(Color.FromArgb(255, 20, 20, 24))) g.FillEllipse(b, xx + d * 0.35f, oy - d * 0.15f, d * 0.35f, d * 0.35f);
                }
            }
        }
        bmp.Save(cil, ImageFormat.Png);
        Console.WriteLine(Path.GetFileName(cil) + " " + bmp.Width + "x" + bmp.Height + (zelena ? " zelena" : " cerna") + (oci ? " oci" : ""));
    }

    static float J(Random rnd, float a) => (float)(rnd.NextDouble() * 2 - 1) * a;
}
