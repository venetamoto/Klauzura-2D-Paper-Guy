using System.Linq;
using System;
using System.IO;

string outDir = args.Length > 0 ? args[0] : ".";
string what = args.Length > 1 ? args[1] : "all";
Directory.CreateDirectory(outDir);

if (what == "denik")
{
    Denik.Uloz(args[2]);
    return;
}

if (what == "obrys")
{
    ObrysHrany.Vypis(args[2], int.Parse(args[3]));
    return;
}

if (what == "karta")
{
    var ci = System.Globalization.CultureInfo.InvariantCulture;
    Dum.Karta(args[2], args[3], float.Parse(args[4], ci), float.Parse(args[5], ci), float.Parse(args[6], ci));
    return;
}

if (what == "dum")
{
    Dum.Kresli(outDir);
    return;
}

if (what == "scena")
{
    var ci = System.Globalization.CultureInfo.InvariantCulture;
    Scena.Vypis(args[2], float.Parse(args[3], ci), float.Parse(args[4], ci), float.Parse(args[5], ci), float.Parse(args[6], ci));
    return;
}

if (what == "srovnat")
{
    for (int i = 2; i < args.Length; i++) Srovnat.Udelej(args[i]);
    return;
}

if (what == "roztahnout")
{
    Roztahnout.Udelej(args[2], args[3], int.Parse(args[4]));
    return;
}

if (what == "barevne")
{
    RukopisBarevny.Udelej(args[2], args[3], int.Parse(args[4]));
    return;
}

if (what == "rukafoto")
{
    RukaFoto.Vyrez(args[2], args[3], args[4]);
    return;
}

if (what == "rukamapa")
{
    RukaFoto.Mapa(args[2], args[3]);
    return;
}

if (what == "ztmavit")
{
    // ztmavit <k> <png...>   (na miste, jednou)
    float k = float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
    for (int i = 3; i < args.Length; i++) Ztmavit.Udelej(args[i], k);
    return;
}

if (what == "inesplosina")
{
    // inesplosina <cil.png> <sirka px> <vyska px> [zelena] [oci]
    var zbytek = args.Skip(5).ToList();
    InesPlosina.Kresli(args[2], int.Parse(args[3]), int.Parse(args[4]), args[2].GetHashCode(), zbytek.Contains("zelena"), zbytek.Contains("oci"));
    return;
}

if (what == "inesdum")
{
    // inesdum <alfa cmaranice> <png...>
    for (int i = 3; i < args.Length; i++) InesStetec.Dum(args[i], float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture));
    return;
}

if (what == "inesstetec")
{
    // inesstetec <zdroj> <cil> [zelena]
    InesStetec.Prekresli(args[2], args[3], args.Length > 4 && args[4] == "zelena");
    return;
}

if (what == "inessrafy")
{
    for (int i = 2; i < args.Length; i++) InesSrafy.Srafuj(args[i]);
    return;
}

if (what == "ineskresba" || what == "modranacernou")
{
    for (int i = 2; i < args.Length; i++)
        if (what == "ineskresba") InesKresba.Kresba(args[i]); else InesKresba.ModraNaCernou(args[i]);
    return;
}

if (what == "inesseznam")
{
    // inesseznam <seznam.txt>  radky "cesta.png|text" - prepise obrazek stejneho rozmeru napisem ve stylu Ines
    foreach (string radek in File.ReadAllLines(args[2]))
    {
        if (radek.Trim().Length == 0 || radek.StartsWith("#")) continue;
        int k = radek.IndexOf('|');
        string cesta = radek.Substring(0, k), text = radek.Substring(k + 1);
        int w, h;
        using (var img = System.Drawing.Image.FromFile(cesta)) { w = img.Width; h = img.Height; }
        InesStyl.Napis(cesta, w, h, text, Path.GetFileName(cesta).GetHashCode());
    }
    return;
}

if (what == "fixseznam")
{
    // fixseznam <seznam.txt>  radky "cesta.png|text[|cerna]" - prepise obrazek stejneho rozmeru napisem zelenym fixem (vzor autorky)
    foreach (string radek in File.ReadAllLines(args[2]))
    {
        if (radek.Trim().Length == 0 || radek.StartsWith("#")) continue;
        string[] casti = radek.Split('|');
        string cesta = casti[0];
        bool cerna = casti[casti.Length - 1] == "cerna";
        string text = string.Join("|", casti, 1, casti.Length - (cerna ? 2 : 1));
        int w, h;
        using (var img = System.Drawing.Image.FromFile(cesta)) { w = img.Width; h = img.Height; }
        FixStyl.Napis(cesta, w, h, text, Path.GetFileName(cesta).GetHashCode(), cerna ? FixStyl.Cerna : FixStyl.Zelena);
    }
    return;
}

if (what == "fix")
{
    // fix <cil.png> <sirka> <vyska> "<text>" [cerna]
    FixStyl.Napis(args[2], int.Parse(args[3]), int.Parse(args[4]), args[5], args[2].GetHashCode(), args.Length > 6 && args[6] == "cerna" ? FixStyl.Cerna : FixStyl.Zelena);
    return;
}

if (what == "ines")
{
    // ines <cil.png> <sirka> <vyska> "<text>" [font]
    if (args.Length > 6 && args[6] == "zelena") InesStyl.Barva = System.Drawing.Color.FromArgb(255, 70, 112, 48);
    else if (args.Length > 6) InesStyl.Font = args[6];
    InesStyl.Napis(args[2], int.Parse(args[3]), int.Parse(args[4]), args[5], args[2].GetHashCode());
    return;
}

if (what == "mavani")
{
    // mavani <stoji.png> <cil1.png> <cil2.png> <pridat px>
    Mavani.Udelej(args[2], args[3], args[4], int.Parse(args[5]));
    return;
}

if (what == "skupina")
{
    // skupina <ppu> <zdroj> <cil> <cil_Bez> ...  (spolecny orez a meritko)
    float ppu = float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
    var z = new System.Collections.Generic.List<string>(); var c = new System.Collections.Generic.List<string>(); var cb = new System.Collections.Generic.List<string>();
    for (int i = 3; i + 2 < args.Length; i += 3) { z.Add(args[i]); c.Add(args[i + 1]); cb.Add(args[i + 2]); }
    Presne.Skupina(ppu, z.ToArray(), c.ToArray(), cb.ToArray());
    return;
}

if (what == "presnecele")
{
    // presnecele <f> <zdroj> <cil> ...
    float f = float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
    for (int i = 3; i + 1 < args.Length; i += 2) Presne.Cele(args[i], args[i + 1], f);
    return;
}

if (what == "presne")
{
    // presne <ppu> <zdroj> <cil.png> <cil_Bez.png> ...
    float ppu = float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
    for (int i = 3; i + 2 < args.Length; i += 3) Presne.Udelej(args[i], args[i + 1], args[i + 2], ppu);
    return;
}

if (what == "citat")
{
    // citat <slozka> Jmeno=text ...   (+ Tajny_Tuzka.png)
    for (int i = 3; i < args.Length; i++)
    {
        int k = args[i].IndexOf('=');
        Citat.Napis(Path.Combine(args[2], args[i].Substring(0, k) + ".png"), args[i].Substring(k + 1), i * 13);
    }
    Citat.Tuzka(Path.Combine(args[2], "Tajny_Tuzka.png"));
    return;
}

if (what == "zaostrit")
{
    // zaostrit <zdroj.jpg> <cil.jpg> <meritko> <sila>
    Zaostrit.Udelej(args[2], args[3], float.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture), float.Parse(args[5], System.Globalization.CultureInfo.InvariantCulture));
    return;
}

if (what == "ztlustit")
{
    Ztlustit.Udelej(args[2], int.Parse(args[3]));
    return;
}

if (what == "dvaradky")
{
    for (int i = 2; i + 1 < args.Length; i += 2) Rukopis2.Dva(args[i], args[i + 1]);
    return;
}

if (what == "vyriznout")
{
    for (int i = 2; i + 1 < args.Length; i += 2) Rukopis.Vyrizni(args[i], args[i + 1]);
    return;
}

if (what == "animace1")
{
    Animace.Zoom = 1;
    Animace.Render(outDir, args[2], args.Skip(3).ToArray());
    return;
}

if (what == "animace")
{
    Animace.Render(outDir, args[2], args.Skip(3).ToArray());
    return;
}

if (what == "tlacitko")
{
    Napoveda.Tlacitko(args[2], args[3]);
    return;
}

if (what == "radky")
{
    Napoveda.Radky(args[2], args[3]);
    return;
}

if (what == "tuzka")
{
    Napoveda.TuzkaKresba(args[2]);
    return;
}

if (what == "rukopishalo")
{
    Napoveda.RukopisHalo = true;
    Napoveda.Rukopis(args[2], args[3]);
    return;
}

if (what == "rukopis")
{
    Napoveda.Rukopis(args[2], args[3]);
    return;
}

if (what == "bezchocholu")
{
    BezChocholu.Render(outDir, args.Skip(2).ToArray());
    return;
}

if (what == "ocistit")
{
    Ocistit.Render(args.Skip(2).ToArray());
    return;
}

if (what == "napoveda")
{
    Napoveda.Render(outDir, 3);
    return;
}

if (what == "okraj")
{
    Okraj.Render(args[2], args[3], args[4], 53.333f, 30f);
    return;
}

