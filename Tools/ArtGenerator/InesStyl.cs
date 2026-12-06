using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Napis ve stylu Ines: cerny fix, uzka vysoka sikma velka pismena, radek trochu poskakuje.
// Vysledek ma presne zadany rozmer (stejny jako puvodni obrazek) - ve scene se nic neposune.
// Znacky v textu: ^2 = horni index, ~6~ = preskrtnute cervene, | = novy radek, _ na konci = dvakrat podtrzeno.
static class InesStyl
{
    public static string Font = "Ink Free";
    public static Color Barva = Color.FromArgb(255, 22, 22, 26);

    public static void Napis(string cil, int sirka, int vyska, string text, int seed)
    {
        var rnd = new Random(seed);
        bool podtrzeni = text.EndsWith("_");
        if (podtrzeni) text = text.Substring(0, text.Length - 1);
        string[] radky = text.Split('|');

        var all = new GraphicsPath { FillMode = FillMode.Winding };
        var preskrt = new List<RectangleF>();
        using var font = new FontFamily(Font);
        using var mf = new Font(font, 100, FontStyle.Bold, GraphicsUnit.Pixel);
        float y = 0f, maxX = 0f;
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
                    bool horni = false, cervene = false;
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
                maxX = Math.Max(maxX, x);
                y += 135f;
            }
        }

        // uzke a sikme jako u Ines
        using (var m = new Matrix(0.62f, 0f, -0.2f, 1f, 0f, 0f)) all.Transform(m);
        var bounds = all.GetBounds();

        // sirka 0 = podle textu (vyska dana)
        if (sirka <= 0) sirka = (int)Math.Ceiling(bounds.Width * (vyska * 0.88f / bounds.Height) / 0.88f) + 2;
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
            using (var b = new SolidBrush(Barva)) g.FillPath(b, all);
            using (var p = new Pen(Color.FromArgb(160, Barva.R, Barva.G, Barva.B), 2.5f) { LineJoin = LineJoin.Round }) g.DrawPath(p, all);

            using (var pen = new Pen(Barva.G > Barva.R + 20 ? Barva : Color.FromArgb(255, 205, 40, 45), 9f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                foreach (var r in preskrt)
                {
                    // preskrtnuti jde pres uz zuzene pismeno
                    float x0 = r.X * 0.62f - 0.2f * (r.Y + 80) , x1 = (r.X + r.Width) * 0.62f - 0.2f * (r.Y + 20);
                    g.DrawLine(pen, x0 - 4, r.Y + 85, x1 + 4, r.Y + 15);
                }
            if (podtrzeni)
                using (var pen = new Pen(Color.FromArgb(255, 22, 22, 26), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    float yb = bounds.Bottom + bounds.Height * 0.08f;
                    g.DrawLine(pen, bounds.X, yb, bounds.Right, yb + 3);
                    g.DrawLine(pen, bounds.X + 4, yb + bounds.Height * 0.1f, bounds.Right - 4, yb + bounds.Height * 0.1f + 2);
                }
        }
        bmp.Save(cil + ".tmp.png", ImageFormat.Png);
        File.Move(cil + ".tmp.png", cil, true);
        Console.WriteLine(Path.GetFileName(cil) + " " + sirka + "x" + vyska + "  \"" + text + "\"");
    }

    static float Pismeno(GraphicsPath all, FontFamily font, Graphics mg, Font mf, char c, float x, float y, bool horni, Random rnd)
    {
        string ch = c.ToString();
        if (ch == " ") return x + 45f;
        float vel = horni ? 55f : 100f * (0.95f + (float)rnd.NextDouble() * 0.1f);
        float adv = mg.MeasureString(ch, mf, PointF.Empty, StringFormat.GenericTypographic).Width * vel / 100f;
        var p = new GraphicsPath();
        p.AddString(ch, font, (int)FontStyle.Bold, vel, new PointF(0, 0), StringFormat.GenericTypographic);
        using var m = new Matrix();
        m.Translate(x, y + (horni ? -18f : (float)(rnd.NextDouble() * 2 - 1) * 5f));
        m.Rotate((float)(rnd.NextDouble() * 2 - 1) * 3f);
        p.Transform(m);
        all.AddPath(p, false);
        return x + Math.Max(adv, 20f) * 1.08f;
    }

    // slova (3+ pismena) velkymi pismeny jako u Ines, matematika (x, f, a, m) zustane
    static string Velka(string s)
    {
        // bez cisel a rovnitek = obycejna veta -> cela velkymi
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
