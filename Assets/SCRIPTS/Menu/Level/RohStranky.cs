using System.Collections;
using UnityEngine;

// Ohnuty rozek stranky: hrdina ho najde (F), rozek odleti do rohu listu a od te doby jde stranka otacet.
public class RohStranky : MonoBehaviour
{
    public OhybStranky ohyb;
    public PlayerController2D player;
    [Tooltip("Kam rozek odleti - pravy horni roh listu.")]
    public Transform cil;
    public float dosah = 1.2f;
    public float letTime = 1.2f;

    bool vzat;
    NapovedaF napoveda;

    void Start()
    {
        napoveda = NapovedaF.Vytvor(transform.position + Vector3.up * 1.3f);
    }

    void Update()
    {
        if (vzat || Pauza.pauznuto || player == null) return;
        float d = Vector2.Distance(player.transform.position, transform.position);
        napoveda.gameObject.SetActive(d < 3f);
        if (d > dosah || !Klic.StisklF()) return;

        vzat = true;
        napoveda.gameObject.SetActive(false);
        Debug.Log("Rozek stranky nalezen - F otaci stranku");
        StartCoroutine(Let());
    }

    IEnumerator Let()
    {
        // az dalsi snimek, aby stejne zmacknuti F hned neotocilo stranku
        yield return null;
        ohyb.odemceno = true;
        Vector3 od = transform.position;
        for (float t = 0f; t < letTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / letTime);
            transform.position = Vector3.Lerp(od, cil.position, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 2f;
            transform.rotation = Quaternion.Euler(0f, 0f, k * 360f);
            yield return null;
        }
        transform.position = cil.position;
        transform.rotation = cil.rotation;
    }
}
