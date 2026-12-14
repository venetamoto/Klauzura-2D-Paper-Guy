using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Napis podle vzoru autorky "POMOZ MI NAJIT CIL": zeleny fix, velka rovna pismena (ne uzka),
// kazde pismeno trochu jinak velke, natocene a poskakuje, siroke mezery, fix je trochu nerovnomerny.
// Vysledek ma presne zadany rozmer (stejny jako puvodni obrazek) - ve scene se nic neposune.
// Znacky v textu: ^2 = horni index, ~6~ = preskrtnute cervene, | = novy radek, _ na konci = dvakrat podtrzeno.
static class FixStyl
{
    public static Color Zelena = Color.FromArgb(255, 36, 84, 22);
    public static Color Cerna = Color.FromArgb(255, 28, 30, 28);

    public static void Napis(string cil, int sirka, int vyska, string text, int seed, Color barva)
    {
        var rnd = new Random(seed);
        bool podtrzeni = text.EndsWith("_");
        if (podtrzeni) text = text.Substring(0, text.Length - 1);
        string[] radky = text.Split('|');

        var all = new GraphicsPath { FillMode = FillMode.Winding };
        var preskrt = new List<RectangleF>();
        using var font = new FontFamily("Ink Free");
        using var mf = new Font(font, 100, FontStyle.Regular, GraphicsUnit.Pixel);
        float y = 0f;
        using (var tmp = new Bitmap(10, 10))
        using (var mg = Graphics.FromImage(tmp))
        {
            foreach (string r0 in radky)
            {
                string r = Velka(r0);
                float x = 0f;
                for (int i = 0; i < r.Length; i++)
                {
                    char c = r[i];
                    bool horni = false;
                    if (c == '^' && i + 1 < r.Length) { horni = true; c = r[++i]; }
                    if (c == '~')
                    {
                        int k = r.IndexOf('~', i + 1);
                        string s = r.Substring(i + 1, k - i - 1);
                        float x0 = x;
                        foreach (char cc in s) x = Pismeno(all, font, mg, mf, cc, x, y, false, rnd);
                        preskrt.Add(new RectangleF(x0, y, x - x0, 100));
                        i = k;
                        continue;
                    }
                    x = Pismeno(all, font, mg, mf, c, x, y, horni, rnd);
                }
                y += 150f;
            }
        }

        // jen malinko doprava naklonene, skoro rovne jako ve vzoru
        using (var m = new Matrix(1f, 0f, -0.07f, 1f, 0f, 0f)) all.Transform(m);
        var bounds = all.GetBounds();

        using var bmp = new Bitmap(sirka, vyska, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            float okraj = 0.06f;
            float extra = podtrzeni ? 0.25f : 0f;
            float s = Math.Min(sirka * (1 - 2 * okraj) / bounds.Width, vyska * (1 - 2 * okraj) / (bounds.Height * (1 + extra)));
            float ox = (sirka - bounds.Width * s) / 2f - bounds.X * s;
            float oy = (vyska - bounds.Height * (1 + extra) * s) / 2f - bounds.Y * s;
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(s, s);
            // tenke tahy Ink Free zesilit na tloustku fixu
            using (var b = new SolidBrush(barva)) g.FillPath(b, all);
            using (var p = new Pen(barva, 8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawPath(p, all);

            using (var pen = new Pen(Color.FromArgb(255, 205, 40, 45), 9f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                foreach (var r in preskrt)
                {
                    float x0 = r.X - 0.07f * (r.Y + 80), x1 = (r.X + r.Width) - 0.07f * (r.Y + 20);
                    g.DrawLine(pen, x0 - 4, r.Y + 80, x1 + 4, r.Y + 20);
                }
            if (podtrzeni)
                using (var pen = new Pen(barva, 8f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    float yb = bounds.Bottom + bounds.Height * 0.08f;
                    g.DrawLine(pen, bounds.X, yb, bounds.Right, yb + 3);
                    g.DrawLine(pen, bounds.X + 4, yb + bounds.Height * 0.1f, bounds.Right - 4, yb + bounds.Height * 0.1f + 2);
                }
        }

        // fix neni rovnomerny: misty svetlejsi, jemne pruhy ve smeru tahu
        var data = bmp.LockBits(new Rectangle(0, 0, sirka, vyska), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        byte[] px = new byte[data.Stride * vyska];
        System.Runtime.InteropServices.Marshal.Copy(data.Scan0, px, 0, px.Length);
        for (int yy = 0; yy < vyska; yy++)
            for (int xx = 0; xx < sirka; xx++)
            {
                int i = yy * data.Stride + xx * 4;
                if (px[i + 3] == 0) continue;
                double pruh = 0.95 + 0.05 * Math.Sin((xx * 0.7 + yy * 1.3) * 0.35);
                double sum = 0.88 + rnd.NextDouble() * 0.12;
                px[i + 3] = (byte)Math.Min(255, px[i + 3] * pruh * sum);
            }
        System.Runtime.InteropServices.Marshal.Copy(px, 0, data.Scan0, px.Length);
        bmp.UnlockBits(data);

        bmp.Save(cil + ".tmp.png", ImageFormat.Png);
        File.Move(cil + ".tmp.png", cil, true);
        Console.WriteLine(Path.GetFileName(cil) + " " + sirka + "x" + vyska + "  \"" + text + "\"");
    }

    static float Pismeno(GraphicsPath all, FontFamily font, Graphics mg, Font mf, char c, float x, float y, bool horni, Random rnd)
    {
        string ch = c.ToString();
        if (ch == " ") return x + 60f;
        float vel = horni ? 55f : 100f * (0.88f + (float)rnd.NextDouble() * 0.24f);
        float adv = mg.MeasureString(ch, mf, PointF.Empty, StringFormat.GenericTypographic).Width * vel / 100f;
        var p = new GraphicsPath();
        if (ch == "I")
        {
            // ve vzoru je I jen jedna cara bez paticek
            var l = new GraphicsPath();
            l.AddString("L", font, (int)FontStyle.Regular, vel, new PointF(0, 0), StringFormat.GenericTypographic);
            var lb = l.GetBounds();
            p.AddRectangle(new RectangleF(lb.X + 2f, lb.Y, vel * 0.07f, lb.Height));
            adv = lb.X + vel * 0.07f + vel * 0.16f;
        }
        else p.AddString(ch, font, (int)FontStyle.Regular, vel, new PointF(0, 0), StringFormat.GenericTypographic);
        using var m = new Matrix();
        if (horni) x += 12f;
        m.Translate(x, y + (100f - vel) * 0.8f + (horni ? -62f : (float)(rnd.NextDouble() * 2 - 1) * 8f));
        m.Rotate((float)(rnd.NextDouble() * 2 - 1) * 6f);
        p.Transform(m);
        all.AddPath(p, false);
        return x + Math.Max(adv, 22f) * 1.08f + 3f;
    }

    // jako ve vzoru vsechno velkymi, matematika (x, f, a, m) zustane mala
    static string Velka(string s)
    {
        bool matika = false;
        foreach (char c in s) if (char.IsDigit(c) || c == '=') matika = true;
        if (!matika) return s.ToUpperInvariant();
        var sb = new System.Text.StringBuilder();
        int i = 0;
        while (i < s.Length)
        {
            if (char.IsLetter(s[i]))
            {
                int j = i;
                while (j < s.Length && char.IsLetter(s[j])) j++;
                string w = s.Substring(i, j - i);
                sb.Append(w.Length >= 2 && w != "m" ? w.ToUpperInvariant() : w);
                i = j;
            }
            else sb.Append(s[i++]);
        }
        return sb.ToString();
    }
}
