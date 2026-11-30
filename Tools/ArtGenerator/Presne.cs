using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;

// Kresba autorky presne jak je: jen bila (papir i uvnitr hlavy) pruhledna - na bilem vypada stejne.
// Zmensi se tak, aby hlava mela 0.82 jednotky pri cilovem PPU. Udela i verzi bez chocholky (_Bez).
static class Presne
{
    public static void Udelej(string zdroj, string cil, string cilBez, float ppu)
    {
        Bitmap src = new Bitmap(zdroj);
        int w = src.Width, h = src.Height;
        float[] a = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = src.GetPixel(x, y);
                float l = (c.R * 30 + c.G * 59 + c.B * 11) / 100f;
                a[y * w + x] = Math.Clamp((246f - l) / 226f, 0f, 1f);
            }
        src.Dispose();

        // obrys kresby
        int x0 = w, x1 = 0, y0 = h, y1 = 0;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                if (a[y * w + x] > 0.15f) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }

        // hlava: radek s nejsirsim obrysem v pasu 20-45 % vysky (prostredek hlavy, ne chocholka ani plast)
        int hlavaY = y0, lo = x0, hi = x0;
        for (int y = y0 + (int)((y1 - y0) * 0.2f); y < y0 + (y1 - y0) * 0.45f; y++)
        {
            int l = -1, r = -1;
            for (int x = x0; x <= x1; x++) if (a[y * w + x] > 0.3f) { if (l < 0) l = x; r = x; }
            if (l >= 0 && r - l > hi - lo) { hi = r; lo = l; hlavaY = y; }
        }
        float hcx = (lo + hi) / 2f, polomer = (hi - lo) / 2f;

        float f = 0.82f * ppu / (hi - lo);
        int pad = 4;
        int cw = x1 - x0 + 1 + pad * 2, ch = y1 - y0 + 1 + pad * 2;
        Uloz(a, w, h, x0 - pad, y0 - pad, cw, ch, f, cil, null);

        // bez chocholky: nad stredem hlavy zmizi vse mimo kruh hlavy
        float[] b = (float[])a.Clone();
        float t = Math.Max(6f, (hi - lo) * 0.08f);
        for (int y = 0; y < hlavaY; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = x - hcx, dy = y - hlavaY;
                if (dx * dx + dy * dy > (polomer + t) * (polomer + t)) b[y * w + x] = 0f;
            }
        Uloz(b, w, h, x0 - pad, y0 - pad, cw, ch, f, cilBez, null);

        float px = (hcx - (x0 - pad)) / cw, py = (float)pad / ch;
        Console.WriteLine(Path.GetFileName(cil) + ": hlava " + (hi - lo) + " px, " + cw + "x" + ch + " -> x" + f.ToString("0.###", CultureInfo.InvariantCulture)
            + "  pivot " + px.ToString("0.####", CultureInfo.InvariantCulture) + " " + py.ToString("0.####", CultureInfo.InvariantCulture));
    }

    // skupina snimku z jednoho videa: spolecny orez a jedno meritko (postava se v ramu hybe jako ve videu),
    // hlava = median hlav vsech snimku, pivot = median stredu hlav, nohy dole
    public static void Skupina(float ppu, string[] zdroje, string[] cile, string[] cileBez)
    {
        int n = zdroje.Length, w = 0, h = 0;
        var alfy = new float[n][];
        int x0 = int.MaxValue, x1 = 0, y0 = int.MaxValue, y1 = 0;
        var hlavy = new System.Collections.Generic.List<int>();
        var stredy = new System.Collections.Generic.List<float>();
        var hlavaY = new int[n]; var hcx = new float[n]; var pol = new float[n];
        for (int k = 0; k < n; k++)
        {
            Bitmap src = new Bitmap(zdroje[k]);
            w = src.Width; h = src.Height;
            float[] a = new float[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = src.GetPixel(x, y);
                    float l = (c.R * 30 + c.G * 59 + c.B * 11) / 100f;
                    a[y * w + x] = Math.Clamp((246f - l) / 226f, 0f, 1f);
                }
            src.Dispose();
            alfy[k] = a;
            int bx0 = w, bx1 = 0, by0 = h, by1 = 0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (a[y * w + x] > 0.15f) { bx0 = Math.Min(bx0, x); bx1 = Math.Max(bx1, x); by0 = Math.Min(by0, y); by1 = Math.Max(by1, y); }
            x0 = Math.Min(x0, bx0); x1 = Math.Max(x1, bx1); y0 = Math.Min(y0, by0); y1 = Math.Max(y1, by1);
            int hy = by0, lo = bx0, hi = bx0;
            for (int y = by0 + (int)((by1 - by0) * 0.2f); y < by0 + (by1 - by0) * 0.45f; y++)
            {
                int l = -1, r = -1;
                for (int x = bx0; x <= bx1; x++) if (a[y * w + x] > 0.3f) { if (l < 0) l = x; r = x; }
                if (l >= 0 && r - l > hi - lo) { hi = r; lo = l; hy = y; }
            }
            hlavy.Add(hi - lo); stredy.Add((lo + hi) / 2f);
            hlavaY[k] = hy; hcx[k] = (lo + hi) / 2f; pol[k] = (hi - lo) / 2f;
        }
        hlavy.Sort(); stredy.Sort();
        int hlava = hlavy[n / 2];
        float f = 0.82f * ppu / hlava;
        int pad = 4;
        int ox = x0 - pad, oy = y0 - pad, cw = x1 - x0 + 1 + pad * 2, ch = y1 - y0 + 1 + pad * 2;
        for (int k = 0; k < n; k++)
        {
            Uloz(alfy[k], w, h, ox, oy, cw, ch, f, cile[k], null);
            float[] b = (float[])alfy[k].Clone();
            float r = Math.Max(pol[k], hlava / 2f), t = Math.Max(6f, hlava * 0.08f);
            for (int y = 0; y < hlavaY[k]; y++)
                for (int x = 0; x < w; x++)
                {
                    float dx = x - hcx[k], dy = y - hlavaY[k];
                    if (dx * dx + dy * dy > (r + t) * (r + t)) b[y * w + x] = 0f;
                }
            Uloz(b, w, h, ox, oy, cw, ch, f, cileBez[k], null);
        }
        float px = (stredy[n / 2] - ox) / cw, py = (float)pad / ch;
        Console.WriteLine("skupina: hlava " + hlava + " px, x" + f.ToString("0.###", CultureInfo.InvariantCulture) + ", " + Math.Round(cw * f) + "x" + Math.Round(ch * f)
            + "  pivot " + px.ToString("0.####", CultureInfo.InvariantCulture) + " " + py.ToString("0.####", CultureInfo.InvariantCulture));
    }

    // cely snimek (bez orezu, vsechny snimky stejne velke a se stejnym pivotem) - jen bila pryc a zmenseni f
    public static void Cele(string zdroj, string cil, float f)
    {
        Bitmap src = new Bitmap(zdroj);
        int w = src.Width, h = src.Height;
        float[] a = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = src.GetPixel(x, y);
                float l = (c.R * 30 + c.G * 59 + c.B * 11) / 100f;
                a[y * w + x] = Math.Clamp((246f - l) / 226f, 0f, 1f) * c.A / 255f;
            }
        src.Dispose();
        Uloz(a, w, h, 0, 0, w, h, f, cil, null);
        Console.WriteLine(Path.GetFileName(cil) + ": " + w + "x" + h + " x" + f.ToString("0.####", CultureInfo.InvariantCulture));
    }

    static void Uloz(float[] a, int w, int h, int ox, int oy, int cw, int ch, float f, string cil, object _)
    {
        int nw = Math.Max(1, (int)Math.Round(cw * f)), nh = Math.Max(1, (int)Math.Round(ch * f));
        Bitmap dst = new Bitmap(nw, nh, PixelFormat.Format32bppArgb);
        for (int y = 0; y < nh; y++)
            for (int x = 0; x < nw; x++)
            {
                int sx0 = ox + (int)(x * (float)cw / nw), sx1 = ox + Math.Max((int)(x * (float)cw / nw) + 1, (int)((x + 1) * (float)cw / nw));
                int sy0 = oy + (int)(y * (float)ch / nh), sy1 = oy + Math.Max((int)(y * (float)ch / nh) + 1, (int)((y + 1) * (float)ch / nh));
                float s = 0; int n = 0;
                for (int yy = sy0; yy < sy1; yy++)
                    for (int xx = sx0; xx < sx1; xx++)
                    {
                        n++;
                        if (xx >= 0 && yy >= 0 && xx < w && yy < h) s += a[yy * w + xx];
                    }
                float v = n > 0 ? s / n : 0f;
                dst.SetPixel(x, y, Color.FromArgb((int)Math.Round(v * 255), 20, 20, 22));
            }
        dst.Save(cil, ImageFormat.Png);
        dst.Dispose();
    }
}
