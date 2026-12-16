using System.Collections;
using UnityEngine;

// v menu obcas prijede ruka s gumou, vygumuje jeden obrazek a ruka s tuzkou ho zase nakresli
public class MenuRuce : MonoBehaviour
{
    public Transform guma;
    public Transform tuzka;
    public SpriteRenderer[] kresby;
    public float kazdych = 9f;

    void Start()
    {
        guma.gameObject.SetActive(false);
        tuzka.gameObject.SetActive(false);
        StartCoroutine(Smycka());
    }

    IEnumerator Smycka()
    {
        while (true)
        {
            yield return new WaitForSeconds(kazdych);
            SpriteRenderer k = kresby[Random.Range(0, kresby.Length)];
            Vector3 cil = k.bounds.center;
            Vector3 mimo = new Vector3(cil.x < 0f ? -18f : 18f, cil.y + 6f, 0f);

            yield return Prijet(guma, mimo, cil, 0.8f);
            for (float t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                guma.position = cil + new Vector3(Mathf.Sin(t * 25f) * 0.6f, Mathf.Sin(t * 13f) * 0.25f, 0f);
                Barva(k, 1f - t / 1.2f);
                yield return null;
            }
            Barva(k, 0f);
            yield return Prijet(guma, guma.position, mimo, 0.6f);
            guma.gameObject.SetActive(false);

            yield return new WaitForSeconds(0.6f);

            yield return Prijet(tuzka, mimo, cil, 0.8f);
            for (float t = 0f; t < 1.4f; t += Time.deltaTime)
            {
                tuzka.position = cil + new Vector3(Mathf.Sin(t * 17f) * 0.8f, Mathf.Cos(t * 11f) * 0.6f, 0f);
                Barva(k, t / 1.4f);
                yield return null;
            }
            Barva(k, 1f);
            yield return Prijet(tuzka, tuzka.position, mimo, 0.6f);
            tuzka.gameObject.SetActive(false);
        }
    }

    IEnumerator Prijet(Transform ruka, Vector3 odkud, Vector3 kam, float trvani)
    {
        ruka.gameObject.SetActive(true);
        for (float t = 0f; t < trvani; t += Time.deltaTime)
        {
            ruka.position = Vector3.Lerp(odkud, kam, Mathf.SmoothStep(0f, 1f, t / trvani));
            yield return null;
        }
        ruka.position = kam;
    }

    void Barva(SpriteRenderer k, float a)
    {
        Color c = k.color;
        c.a = a;
        k.color = c;
    }
}
