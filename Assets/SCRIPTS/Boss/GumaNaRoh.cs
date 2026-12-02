using System.Collections;
using UnityEngine;

// Na konci stranky prijede guma a smaze rozek - stranka se uz neotoci. Kdo nestihl otocit na spravnou stranu, spadne.
[RequireComponent(typeof(Collider2D))]
public class GumaNaRoh : MonoBehaviour
{
    public OhybStranky ohyb;
    public Transform ruka;
    public SpriteRenderer roh;
    public CameraController2D kamera;
    [Tooltip("Za jak dlouho guma dojede k rozku.")]
    public float jizda = 12f;
    public float mazani = 1.2f;

    bool jede;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        ruka.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (jede || !ohyb.odemceno || other.GetComponentInParent<PlayerController2D>() == null) return;
        jede = true;
        StartCoroutine(Jed());
    }

    IEnumerator Jed()
    {
        Debug.Log("Guma jede k rozku stranky");
        ruka.gameObject.SetActive(true);
        Vector3 od = ruka.position;
        Vector3 cil = roh.transform.position;
        if (kamera != null) kamera.Show(cil, 2f);

        for (float t = 0f; t < jizda; t += Time.deltaTime)
        {
            float k = t / jizda;
            ruka.position = Vector3.Lerp(od, cil, k) + new Vector3(0f, Mathf.Sin(t * 3f) * 0.15f, 0f);
            yield return null;
        }

        // drhne rozek
        Color c = roh.color;
        for (float t = 0f; t < mazani; t += Time.deltaTime)
        {
            ruka.position = cil + new Vector3(Mathf.Sin(t * 25f) * 0.4f, Mathf.Abs(Mathf.Cos(t * 25f)) * 0.15f, 0f);
            roh.color = new Color(c.r, c.g, c.b, c.a * (1f - t / mazani));
            yield return null;
        }
        roh.enabled = false;
        ohyb.zamceno = true;
        Debug.Log("Rozek smazan - stranka zustava " + (ohyb.naRubu ? "na rubu" : "na lici"));

        // guma odjede pryc
        Vector3 pryc = cil + new Vector3(8f, 8f, 0f);
        for (float t = 0f; t < 1.5f; t += Time.deltaTime)
        {
            ruka.position = Vector3.Lerp(cil, pryc, t / 1.5f);
            yield return null;
        }
        ruka.gameObject.SetActive(false);
    }
}
