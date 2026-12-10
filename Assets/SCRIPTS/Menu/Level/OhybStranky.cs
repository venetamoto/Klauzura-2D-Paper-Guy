using UnityEngine;

// Ohnuta stranka: plosiny jsou na licni strane (A) nebo na rubu (B).
// Klavesou F se stranka otoci - aktivni strana je pevna, druha jen prosvita a da se jit skrz.
public class OhybStranky : MonoBehaviour
{
    public Transform stranaA;
    public Transform stranaB;
    [Tooltip("Otaceni jde az kdyz hrdina najde rozek stranky.")]
    public bool odemceno;
    [Tooltip("Guma smazala rozek - stranka uz se neotoci.")]
    public bool zamceno;
    public bool naRubu;
    [Tooltip("Kolikrat uz hrac stranku otocil (cte to navod).")]
    public int otoceni;
    public float casOtoceni = 0.3f;
    [Tooltip("Jak moc prosvita druha strana.")]
    public float prosvita = 0.22f;

    float t = 1f;

    void Start()
    {
        Nastav(1f);
    }

    void Update()
    {
        if (!Pauza.pauznuto && odemceno && !zamceno && t >= 1f && Klic.StisklF())
        {
            naRubu = !naRubu;
            otoceni++;
            t = 0f;
            Debug.Log(naRubu ? "Stranka otocena na rub" : "Stranka otocena na lic");
        }
        if (t < 1f)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / casOtoceni);
            Nastav(t);
        }
    }

    void Nastav(float k)
    {
        Strana(stranaA, !naRubu, k);
        Strana(stranaB, naRubu, k);
    }

    void Strana(Transform s, bool aktivni, float k)
    {
        if (s == null) return;
        float a = aktivni ? Mathf.Lerp(prosvita, 1f, k) : Mathf.Lerp(1f, prosvita, k);
        foreach (SpriteRenderer sr in s.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.a = a;
            sr.color = c;
        }
        foreach (Collider2D c in s.GetComponentsInChildren<Collider2D>()) c.enabled = aktivni;
    }
}
