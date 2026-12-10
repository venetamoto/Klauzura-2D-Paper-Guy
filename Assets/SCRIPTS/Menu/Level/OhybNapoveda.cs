using UnityEngine;

// Navod k otaceni stranky: kresleny napis se ukaze, kdyz je hrdina v useku od-do,
// a zmizi navzdy, kdyz uz hrac krok udelal (otocil dost krat / prosel dal / rozek je smazany).
public class OhybNapoveda : MonoBehaviour
{
    public OhybStranky ohyb;
    public Transform player;
    public float od;
    public float @do;
    [Tooltip("Ukazat az po tolika otocenich.")]
    public int odOtoceni;
    [Tooltip("Po tolika otocenich zmizet (0 = nikdy).")]
    public int doOtoceni;
    [Tooltip("Az hrdina dojde za toto x, napoveda zmizi (0 = nikdy).")]
    public float skrytZa;
    public bool jenOdemceno = true;
    public float rychlost = 3f;

    SpriteRenderer sr;
    bool hotovo;
    float a;
    Vector3 start;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        start = transform.position;
        a = 0f;
        Barva();
    }

    void Update()
    {
        if (player == null || ohyb == null) return;
        float x = player.position.x;
        if (doOtoceni > 0 && ohyb.otoceni >= doOtoceni) hotovo = true;
        if (skrytZa != 0f && x > skrytZa) hotovo = true;
        if (ohyb.zamceno) hotovo = true;

        bool ukaz = !hotovo && x > od && x < @do && ohyb.otoceni >= odOtoceni && (!jenOdemceno || ohyb.odemceno);
        a = Mathf.MoveTowards(a, ukaz ? 1f : 0f, Time.deltaTime * rychlost);
        Barva();

        // lehce se houpe, jako by byl napis ziva kresba
        transform.position = start + Vector3.up * Mathf.Sin(Time.time * 2f) * 0.06f;
    }

    void Barva()
    {
        Color c = sr.color;
        c.a = a;
        sr.color = c;
    }
}
