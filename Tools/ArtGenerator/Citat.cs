using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Kousky citatu na plosiny posledniho levelu: modra propiska jako texty autorky (12, 36, 120),
// pismeno po pismenu trochu natocene a poskakuje. A kresba propiskou na tajny ctverecek (tuzka).
static class Citat
{
    static readonly Color Propiska = Color.FromArgb(255, 12, 36, 120);

    public static void Napis(string path, string text, int seed)
    {
        var rnd = new Random(seed);
        using var font = new FontFamily("Ink Free");
        using var mf = new Font(font, 100, FontStyle.Bold, GraphicsUnit.Pixel);
        var all = new GraphicsPath { FillMode = FillMode.Winding };
        float x = 0f;
        using (var tmp = new Bitmap(10, 10))
        using (var mg = Graphics.FromImage(tmp))
        {
            foreach (char c in text)
            {
                string ch = c.ToString();
                float adv = ch == " " ? 40f : mg.MeasureString(ch, mf, PointF.Empty, StringFormat.GenericTypographic).Width;
                if (ch != " ")
                {
                    var p = new GraphicsPath();
                    p.AddString(ch, font, (int)FontStyle.Bold, 100f * (0.93f + (float)rnd.NextDouble() * 0.14f), new PointF(0, 0), StringFormat.GenericTypographic);
                    using var m = new Matrix();
                    m.Translate(x, J(rnd, 5f));
                    m.Rotate(J(rnd, 6f));
                    p.Transform(m);
                    all.AddPath(p, false);
                }
                x += Math.Max(adv, 26f) * (0.95f + (float)rnd.NextDouble() * 0.08f);
            }
        }
        RectangleF r = all.GetBounds();
        using var bmp = new Bitmap((int)r.Width + 24, (int)r.Height + 24, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            g.TranslateTransform(12 - r.X, 12 - r.Y);
            using (var b = new SolidBrush(Propiska)) g.FillPath(b, all);
            using var pen = new Pen(Color.FromArgb(200, 12, 36, 120), 2.5f) { LineJoin = LineJoin.Round };
            g.DrawPath(pen, all);
        }
        bmp.Save(path, ImageFormat.Png);
        Console.WriteLine(Path.GetFileName(path) + " " + bmp.Width + "x" + bmp.Height + "  \"" + text + "\"");
    }

    // tuzka nakreslena propiskou (napoveda: kdo ji sni, najde na konci tuzku)
    public static void Tuzka(string path)
    {
        var rnd = new Random(11);
        int w = 300, h = 300;
        using var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            g.TranslateTransform(150, 150);
            g.RotateTransform(-40);
            // telo tuzky
            PointF[] telo = { new(-110, -26), new(60, -26), new(60, 26), new(-110, 26) };
            Cara(g, rnd, telo, true, 7f);
            Cara(g, rnd, new PointF[] { new(-110, -9), new(60, -9) }, false, 3f);
            Cara(g, rnd, new PointF[] { new(-110, 9), new(60, 9) }, false, 3f);
            // gumicka
            Cara(g, rnd, new PointF[] { new(-110, -26), new(-138, -24), new(-140, 24), new(-110, 26) }, false, 6f);
            for (int i = 0; i < 4; i++) Cara(g, rnd, new PointF[] { new(-134 + i * 6, -22), new(-134 + i * 6, 22) }, false, 2.5f);
            Cara(g, rnd, new PointF[] { new(-104, -26), new(-104, 26) }, false, 4f);
            Cara(g, rnd, new PointF[] { new(-96, -26), new(-96, 26) }, false, 4f);
            // spicka
            Cara(g, rnd, new PointF[] { new(60, -26), new(118, 0), new(60, 26) }, false, 7f);
            using (var b = new SolidBrush(Propiska)) g.FillPolygon(b, new PointF[] { new(102, -8), new(122, 0), new(102, 8) });
            // srafovani na dreve spicky
            for (int i = 0; i < 6; i++)
            {
                float t = 64 + i * 7;
                float hh = 26 * (1 - (t - 60) / 58f);
                Cara(g, rnd, new PointF[] { new(t, -hh + 2), new(t + 6, hh - 2) }, false, 2f);
            }
            g.ResetTransform();
            // jiskricky
            Hvezdicka(g, rnd, 52, 66, 16);
            Hvezdicka(g, rnd, 236, 210, 12);
            Hvezdicka(g, rnd, 240, 70, 10);
        }
        bmp.Save(path, ImageFormat.Png);
        Console.WriteLine(Path.GetFileName(path) + " " + w + "x" + h);
    }

    static void Hvezdicka(Graphics g, Random rnd, float x, float y, float r)
    {
        Cara(g, rnd, new PointF[] { new(x - r, y), new(x + r, y) }, false, 3.5f);
        Cara(g, rnd, new PointF[] { new(x, y - r), new(x, y + r) }, false, 3.5f);
        Cara(g, rnd, new PointF[] { new(x - r * 0.6f, y - r * 0.6f), new(x + r * 0.6f, y + r * 0.6f) }, false, 2f);
    }

    // cara propiskou: dva tahy s malym chvenim
    static void Cara(Graphics g, Random rnd, PointF[] body, bool zavrit, float sila)
    {
        for (int pass = 0; pass < 2; pass++)
        {
            var pts = new System.Collections.Generic.List<PointF>();
            int n = body.Length + (zavrit ? 1 : 0);
            for (int i = 0; i < n - 1; i++)
            {
                PointF a = body[i % body.Length], b = body[(i + 1) % body.Length];
                for (int s = 0; s < 8; s++)
                {
                    float t = s / 8f;
                    pts.Add(new PointF(a.X + (b.X - a.X) * t + J(rnd, 1.2f), a.Y + (b.Y - a.Y) * t + J(rnd, 1.2f)));
                }
            }
            PointF last = body[(n - 1) % body.Length];
            pts.Add(new PointF(last.X + J(rnd, 2f), last.Y + J(rnd, 2f)));
            using var pen = new Pen(Color.FromArgb(pass == 0 ? 255 : 150, 12, 36, 120), pass == 0 ? sila : sila * 0.5f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLines(pen, pts.ToArray());
        }
    }

    static float J(Random rnd, float a) => (float)(rnd.NextDouble() * 2 - 1) * a;
}
