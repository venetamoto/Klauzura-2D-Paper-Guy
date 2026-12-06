using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

// Kresby autorky do stylu Ines: tmave cary -> cerna tuzka (s druhym tenkym tahem vedle, jako ma Ines),
// barevne plochy -> zelena stetec Ines. Rozmer obrazku zustane (ve scene se nic nehne). Na miste, jednou.
static class InesKresba
{
    static readonly Color Cerna = Color.FromArgb(22, 22, 26);
    static readonly Color Zelena = Color.FromArgb(86, 128, 62);

    public static void Kresba(string cesta)
    {
        var rnd = new Random(Path.GetFileName(cesta).GetHashCode());
        Bitmap src = new Bitmap(cesta);
        int w = src.Width, h = src.Height;
        float[] ca = new float[w * h], za = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = src.GetPixel(x, y);
                if (c.A == 0) continue;
                float a = c.A / 255f;
                float mx = Math.Max(c.R, Math.Max(c.G, c.B)) / 255f, mn = Math.Min(c.R, Math.Min(c.G, c.B)) / 255f;
                float sat = mx > 0 ? (mx - mn) / mx : 0f;
                // modra propiska = cary (cerne), teple barvy (ohen, cervena, zluta) = zeleny stetec
                bool modra = c.B > c.R + 15 && c.B >= c.G;
                if (!modra && sat > 0.35f && mx > 0.3f)
                    za[y * w + x] = a * (0.55f + 0.45f * sat) * (0.8f + 0.2f * (float)rnd.NextDouble());
                else
                {
                    float l = (c.R * 0.3f + c.G * 0.59f + c.B * 0.11f) / 255f;
                    ca[y * w + x] = a * Math.Clamp(1.15f - l * 0.85f, 0f, 1f);
                }
            }
        src.Dispose();

        // druhy tenky tah tuzky posunuty o kousek (Ines kresli cary nekolikrat)
        int dx = Math.Max(1, w / 260), dy = Math.Max(1, h / 300);
        float[] c2 = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int sx = x - dx, sy = y + dy;
                float v = ca[y * w + x];
                if (sx >= 0 && sy < h) v = Math.Max(v, ca[sy * w + sx] * 0.35f);
                c2[y * w + x] = v;
            }

        Bitmap dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float c = c2[y * w + x], z = za[y * w + x];
                float a = Math.Min(1f, c + z * (1f - c));
                if (a < 0.02f) { dst.SetPixel(x, y, Color.Transparent); continue; }
                float t = c / Math.Max(0.001f, c + z);
                dst.SetPixel(x, y, Color.FromArgb((int)(a * 255),
                    (int)(Cerna.R * t + Zelena.R * (1 - t)), (int)(Cerna.G * t + Zelena.G * (1 - t)), (int)(Cerna.B * t + Zelena.B * (1 - t))));
            }
        Uloz(dst, cesta);
        Console.WriteLine(Path.GetFileName(cesta) + ": Ines (cerna + zelena)");
    }

    // modra propiska -> cerna tuzka, ostatni (papir uvnitr domku) zustane
    public static void ModraNaCernou(string cesta)
    {
        Bitmap src = new Bitmap(cesta);
        int w = src.Width, h = src.Height;
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = src.GetPixel(x, y);
                int modra = c.B - (c.R + c.G) / 2;
                if (c.A > 0 && modra > 8)
                {
                    float k = Math.Clamp((modra - 8) / 40f, 0f, 1f);
                    dst.SetPixel(x, y, Color.FromArgb(c.A, (int)(c.R + (Cerna.R - c.R) * k), (int)(c.G + (Cerna.G - c.G) * k), (int)(c.B + (Cerna.B - c.B) * k)));
                }
                else dst.SetPixel(x, y, c);
            }
        src.Dispose();
        Uloz(dst, cesta);
        Console.WriteLine(Path.GetFileName(cesta) + ": modra -> cerna");
    }

    static void Uloz(Bitmap dst, string cesta)
    {
        dst.Save(cesta + ".tmp.png", ImageFormat.Png);
        dst.Dispose();
        File.Move(cesta + ".tmp.png", cesta, true);
    }
}

// Uzavrene plochy kresby vysrafovat tuzkou jako plosiny Ines (sikme tahy + lehky podklad). Na miste, jednou.
static class InesSrafy
{
    public static void Srafuj(string cesta)
    {
        var rnd = new System.Random(Path.GetFileName(cesta).GetHashCode());
        Bitmap src = new Bitmap(cesta);
        int w = src.Width, h = src.Height;
        byte[] al = new byte[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) al[y * w + x] = src.GetPixel(x, y).A;

        // zed = cary rozsirene, aby se zavrely male mezery
        int r = Math.Max(2, Math.Max(w, h) / 160);
        bool[] zed = new bool[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (al[y * w + x] < 90) continue;
            for (int dy = -r; dy <= r; dy++) for (int dx = -r; dx <= r; dx++)
            {
                int xx = x + dx, yy = y + dy;
                if (xx >= 0 && yy >= 0 && xx < w && yy < h && dx * dx + dy * dy <= r * r) zed[yy * w + xx] = true;
            }
        }
        // venek = zalit od kraje
        bool[] venek = new bool[w * h];
        var q = new System.Collections.Generic.Queue<int>();
        for (int x = 0; x < w; x++) { Pridej(q, venek, zed, x); Pridej(q, venek, zed, (h - 1) * w + x); }
        for (int y = 0; y < h; y++) { Pridej(q, venek, zed, y * w); Pridej(q, venek, zed, y * w + w - 1); }
        while (q.Count > 0)
        {
            int i = q.Dequeue(); int x = i % w, y = i / w;
            if (x > 0) Pridej(q, venek, zed, i - 1);
            if (x < w - 1) Pridej(q, venek, zed, i + 1);
            if (y > 0) Pridej(q, venek, zed, i - w);
            if (y < h - 1) Pridej(q, venek, zed, i + w);
        }

        // srafy
        using var sraf = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(sraf))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(38, 22, 22, 26));
            float k = Math.Max(w, h) / 400f;
            float krok = Math.Max(4f, 7f * k);
            for (float x0 = -h; x0 < w + h; x0 += krok * (0.6f + (float)rnd.NextDouble() * 0.8f))
            {
                float dl = h * (0.75f + (float)rnd.NextDouble() * 0.5f);
                using var p = new Pen(Color.FromArgb(55 + rnd.Next(95), 22, 22, 26), (1.2f + (float)rnd.NextDouble() * 1.8f) * k);
                g.DrawLine(p, x0, h + 4, x0 + dl, -4);
            }
        }

        Bitmap dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        int vnitr = 0;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            Color c = src.GetPixel(x, y);
            if (venek[y * w + x]) { dst.SetPixel(x, y, c); continue; }
            vnitr++;
            Color s = sraf.GetPixel(x, y);
            float ac = c.A / 255f, asf = s.A / 255f;
            float a = ac + asf * (1 - ac);
            if (a < 0.01f) { dst.SetPixel(x, y, Color.Transparent); continue; }
            int R = (int)((c.R * ac + s.R * asf * (1 - ac)) / a), G = (int)((c.G * ac + s.G * asf * (1 - ac)) / a), B = (int)((c.B * ac + s.B * asf * (1 - ac)) / a);
            dst.SetPixel(x, y, Color.FromArgb((int)(a * 255), R, G, B));
        }
        src.Dispose();
        dst.Save(cesta + ".tmp.png", ImageFormat.Png);
        dst.Dispose();
        File.Move(cesta + ".tmp.png", cesta, true);
        Console.WriteLine(Path.GetFileName(cesta) + ": srafy, uvnitr " + (100 * vnitr / (w * h)) + " %");
    }

    static void Pridej(System.Collections.Generic.Queue<int> q, bool[] venek, bool[] zed, int i)
    {
        if (venek[i] || zed[i]) return;
        venek[i] = true; q.Enqueue(i);
    }
}

// Prekresleni ve stylu Ines a Filipa: cela kresba jednou barvou (zelena nebo cerna), malo tlustych mekkych tahu stetcem,
// uvnitr jen volne cikcak cmaranice (jako jejich krabice / obdelnik). Rozmer stejny jako cil.
static class InesStetec
{
    public static void Prekresli(string zdroj, string cil, bool zelena)
    {
        var rnd = new System.Random(Path.GetFileName(cil).GetHashCode());
        Color barva = zelena ? Color.FromArgb(70, 118, 50) : Color.FromArgb(22, 22, 26);
        Bitmap src0 = new Bitmap(zdroj);
        int w, h;
        using (var c0 = new Bitmap(cil)) { w = c0.Width; h = c0.Height; }
        Bitmap src = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(src)) { g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; g.DrawImage(src0, 0, 0, w, h); }
        src0.Dispose();

        int n = w * h, vel = Math.Max(w, h);
        float[] ink = new float[n];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            Color c = src.GetPixel(x, y);
            float l = (c.R * 0.3f + c.G * 0.59f + c.B * 0.11f) / 255f;
            ink[y * w + x] = c.A / 255f * Math.Clamp(1.1f - l, 0f, 1f);
        }
        src.Dispose();

        // jen hlavni cary: rozmazat, prahovat, huste stinovani ven (z nej bude cmaranice)
        float[] bl = Rozmaz(ink, w, h, Math.Max(1, vel / 170));
        float[] hust = Rozmaz(ink, w, h, Math.Max(3, vel / 40));
        bool[] m = new bool[n];
        for (int i = 0; i < n; i++) m[i] = bl[i] > 0.2f && hust[i] < 0.45f;
        Odstran(m, w, h, (vel / 45) * (vel / 45));

        // tlusty mekky stetec
        int r2 = Math.Max(2, vel / 120);
        float[] st = new float[n];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!m[y * w + x]) continue;
            for (int dy = -r2; dy <= r2; dy++) for (int dx = -r2; dx <= r2; dx++)
            {
                int xx = x + dx, yy = y + dy;
                if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / r2;
                if (d > 1f) continue;
                float v = Math.Clamp((1f - d) * 1.6f, 0f, 1f);
                if (v > st[yy * w + xx]) st[yy * w + xx] = v;
            }
        }

        // vnitrek: zalit od kraje, zed = cary + huste stinovani, rozsirene (zavre mezery); pak venek zase rozsirit
        int rz = Math.Max(2, vel / 80);
        bool[] z0 = new bool[n];
        for (int i = 0; i < n; i++) z0[i] = st[i] > 0.3f || hust[i] >= 0.45f;
        bool[] zed = Rozsir(z0, w, h, rz);
        bool[] venek = new bool[n];
        var q = new System.Collections.Generic.Queue<int>();
        void Pridej(int i) { if (!venek[i] && !zed[i]) { venek[i] = true; q.Enqueue(i); } }
        for (int x = 0; x < w; x++) { Pridej(x); Pridej((h - 1) * w + x); }
        for (int y = 0; y < h; y++) { Pridej(y * w); Pridej(y * w + w - 1); }
        while (q.Count > 0)
        {
            int i = q.Dequeue(); int x = i % w, y = i / w;
            if (x > 0) Pridej(i - 1); if (x < w - 1) Pridej(i + 1);
            if (y > 0) Pridej(i - w); if (y < h - 1) Pridej(i + w);
        }
        bool[] venek2 = Rozsir(venek, w, h, rz);

        // cikcak cmaranice pres celou kresbu, pouzije se jen uvnitr
        using var cm = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(cm))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            float pas = Math.Max(10f, vel / 7f);
            g.TranslateTransform(w / 2f, h / 2f); g.RotateTransform(-35f); g.TranslateTransform(-vel, -vel);
            for (float y0 = -pas; y0 < vel * 2 + pas; y0 += pas * (0.9f + (float)rnd.NextDouble() * 0.5f))
            {
                var body = new System.Collections.Generic.List<PointF>();
                float x = -pas;
                bool nahoru = true;
                while (x < vel * 2 + pas)
                {
                    body.Add(new PointF(x + (float)(rnd.NextDouble() - 0.5) * pas * 0.3f, y0 + (nahoru ? 0 : pas * (0.6f + (float)rnd.NextDouble() * 0.6f)) + (float)(rnd.NextDouble() - 0.5) * pas * 0.4f));
                    x += pas * (0.25f + (float)rnd.NextDouble() * 0.35f);
                    nahoru = !nahoru;
                }
                for (int b = 1; b < body.Count; b++)
                {
                    using var p = new Pen(Color.FromArgb(70 + rnd.Next(110), barva), r2 * (2.2f + (float)rnd.NextDouble() * 1.8f))
                    { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
                    g.DrawLine(p, body[b - 1], body[b]);
                }
            }
        }

        // zrno stetce
        float[] zrno = new float[n];
        for (int i = 0; i < n; i++) zrno[i] = (float)rnd.NextDouble();
        zrno = Rozmaz(zrno, w, h, 2);

        Bitmap dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            float ac = st[i] * 0.92f;
            float acm = venek2[i] ? 0f : cm.GetPixel(x, y).A / 255f * 0.75f;
            float a = ac + acm * (1 - ac);
            a *= 0.92f + (zrno[i] - 0.5f) * 0.8f;
            a = Math.Clamp(a, 0f, 1f);
            if (a < 0.03f) { dst.SetPixel(x, y, Color.Transparent); continue; }
            dst.SetPixel(x, y, Color.FromArgb((int)(a * 255), barva));
        }
        dst.Save(cil + ".tmp.png", ImageFormat.Png);
        dst.Dispose();
        File.Move(cil + ".tmp.png", cil, true);
        Console.WriteLine(Path.GetFileName(cil) + ": prekresleno" + (zelena ? " (zelena)" : " (cerna)"));
    }

    // Domek a dvere: papirova vypln zustane nepruhledna (domek schovava hrdinu), cary -> tlusty mekky cerny stetec,
    // drobne detaily pryc, pres vsechno volna cerna cikcak cmaranice. Na miste, jednou.
    public static void Dum(string cesta, float cmaraniceAlfa)
    {
        var rnd = new System.Random(Path.GetFileName(cesta).GetHashCode());
        Color barva = Color.FromArgb(22, 22, 26);
        Bitmap src = new Bitmap(cesta);
        int w = src.Width, h = src.Height, n = w * h, vel = Math.Max(w, h);
        float[] ink = new float[n], al = new float[n], cr = new float[n], cg = new float[n], cb = new float[n];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            Color c = src.GetPixel(x, y); int i = y * w + x;
            al[i] = c.A / 255f; cr[i] = c.R; cg[i] = c.G; cb[i] = c.B;
            float l = (c.R * 0.3f + c.G * 0.59f + c.B * 0.11f) / 255f;
            ink[i] = al[i] * Math.Clamp((0.45f - l) * 4f, 0f, 1f);
        }
        src.Dispose();

        // papir pod carami: normalizovane rozmazani svetlych pixelu
        int rp = Math.Max(3, vel / 120);
        float[] wv = new float[n], wr = new float[n], wg = new float[n], wb = new float[n];
        for (int i = 0; i < n; i++) { float v = al[i] * (1 - ink[i]); wv[i] = v; wr[i] = cr[i] * v; wg[i] = cg[i] * v; wb[i] = cb[i] * v; }
        wv = Rozmaz(wv, w, h, rp); wr = Rozmaz(wr, w, h, rp); wg = Rozmaz(wg, w, h, rp); wb = Rozmaz(wb, w, h, rp);

        // hlavni cary
        float[] bl = Rozmaz(ink, w, h, Math.Max(1, vel / 500));
        bool[] m = new bool[n];
        for (int i = 0; i < n; i++) m[i] = bl[i] > 0.42f;
        Odstran(m, w, h, (vel / 60) * (vel / 60));
        int r2 = Math.Max(2, vel / 420);
        float[] st = new float[n];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!m[y * w + x]) continue;
            for (int dy = -r2; dy <= r2; dy++) for (int dx = -r2; dx <= r2; dx++)
            {
                int xx = x + dx, yy = y + dy;
                if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / r2;
                if (d > 1f) continue;
                float v = Math.Clamp((1f - d) * 1.6f, 0f, 1f);
                if (v > st[yy * w + xx]) st[yy * w + xx] = v;
            }
        }

        using var cm = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(cm))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            float pas = Math.Max(10f, vel / 14f);
            g.TranslateTransform(w / 2f, h / 2f); g.RotateTransform(-35f); g.TranslateTransform(-vel, -vel);
            for (float y0 = -pas; y0 < vel * 2 + pas; y0 += pas * (0.9f + (float)rnd.NextDouble() * 0.5f))
            {
                var body = new System.Collections.Generic.List<PointF>();
                float x = -pas; bool nahoru = true;
                while (x < vel * 2 + pas)
                {
                    body.Add(new PointF(x + (float)(rnd.NextDouble() - 0.5) * pas * 0.3f, y0 + (nahoru ? 0 : pas * (0.6f + (float)rnd.NextDouble() * 0.6f)) + (float)(rnd.NextDouble() - 0.5) * pas * 0.4f));
                    x += pas * (0.25f + (float)rnd.NextDouble() * 0.35f); nahoru = !nahoru;
                }
                for (int b = 1; b < body.Count; b++)
                {
                    using var p = new Pen(Color.FromArgb(70 + rnd.Next(110), barva), r2 * (2.2f + (float)rnd.NextDouble() * 1.8f)) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
                    g.DrawLine(p, body[b - 1], body[b]);
                }
            }
        }

        float[] zrno = new float[n];
        for (int i = 0; i < n; i++) zrno[i] = (float)rnd.NextDouble();
        zrno = Rozmaz(zrno, w, h, 2);
        Bitmap dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            float pv = Math.Max(0.001f, wv[i]);
            float R = wr[i] / pv, G = wg[i] / pv, B = wb[i] / pv;
            if (wv[i] < 0.01f) { R = 230; G = 226; B = 216; }
            float a0 = al[i];
            float acm = a0 > 0.5f ? cm.GetPixel(x, y).A / 255f * cmaraniceAlfa : 0f;
            R += (barva.R - R) * acm; G += (barva.G - G) * acm; B += (barva.B - B) * acm;
            float ac = Math.Clamp(st[i] * 0.92f * (0.92f + (zrno[i] - 0.5f) * 0.8f), 0f, 1f);
            float a = ac + a0 * (1 - ac);
            if (a < 0.02f) { dst.SetPixel(x, y, Color.Transparent); continue; }
            float t = ac / a;
            dst.SetPixel(x, y, Color.FromArgb((int)(Math.Min(1f, a) * 255), (int)(barva.R * t + R * (1 - t)), (int)(barva.G * t + G * (1 - t)), (int)(barva.B * t + B * (1 - t))));
        }
        dst.Save(cesta + ".tmp.png", ImageFormat.Png);
        dst.Dispose();
        File.Move(cesta + ".tmp.png", cesta, true);
        Console.WriteLine(Path.GetFileName(cesta) + ": domek ve stylu Ines");
    }

    // male tecky pryc
    static void Odstran(bool[] m, int w, int h, int minPlocha)
    {
        bool[] videl = new bool[m.Length];
        var q = new System.Collections.Generic.List<int>();
        for (int s = 0; s < m.Length; s++)
        {
            if (!m[s] || videl[s]) continue;
            q.Clear(); q.Add(s); videl[s] = true;
            for (int k = 0; k < q.Count; k++)
            {
                int i = q[k], x = i % w, y = i / w;
                int[] sous = { x > 0 ? i - 1 : -1, x < w - 1 ? i + 1 : -1, y > 0 ? i - w : -1, y < h - 1 ? i + w : -1 };
                foreach (int j in sous) if (j >= 0 && m[j] && !videl[j]) { videl[j] = true; q.Add(j); }
            }
            if (q.Count < minPlocha) foreach (int i in q) m[i] = false;
        }
    }

    static bool[] Rozsir(bool[] a, int w, int h, int r)
    {
        bool[] o = new bool[a.Length];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (!a[y * w + x]) continue;
            for (int dy = -r; dy <= r; dy += 2) for (int dx = -r; dx <= r; dx += 2)
            {
                int xx = x + dx, yy = y + dy;
                if (xx >= 0 && yy >= 0 && xx < w && yy < h && dx * dx + dy * dy <= r * r) o[yy * w + xx] = true;
            }
        }
        return o;
    }

    static float[] Rozmaz(float[] a, int w, int h, int r)
    {
        float[] t = new float[a.Length], o = new float[a.Length];
        for (int y = 0; y < h; y++)
        {
            float s = 0; int cnt = 0;
            for (int x = -r; x < w + r; x++)
            {
                if (x + r < w && x + r >= 0) { s += a[y * w + x + r]; cnt++; }
                if (x - r - 1 >= 0 && x - r - 1 < w) { s -= a[y * w + x - r - 1]; cnt--; }
                if (x >= 0 && x < w) t[y * w + x] = s / Math.Max(1, cnt);
            }
        }
        for (int x = 0; x < w; x++)
        {
            float s = 0; int cnt = 0;
            for (int y = -r; y < h + r; y++)
            {
                if (y + r < h && y + r >= 0) { s += t[(y + r) * w + x]; cnt++; }
                if (y - r - 1 >= 0 && y - r - 1 < h) { s -= t[(y - r - 1) * w + x]; cnt--; }
                if (y >= 0 && y < h) o[y * w + x] = s / Math.Max(1, cnt);
            }
        }
        return o;
    }
}
