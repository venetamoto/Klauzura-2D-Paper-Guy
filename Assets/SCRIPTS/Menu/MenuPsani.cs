using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// na zacatku menu ruka s tuzkou napise nadpis a podnadpis, pak vyskoci tlacitka jedno po druhem
public class MenuPsani : MonoBehaviour
{
    public Image titul;
    public Image podtitul;
    public RectTransform tuzka;
    public RectTransform[] tlacitka;
    public float titulTime = 1.3f;
    public float podtitulTime = 0.9f;

    Vector2 mimo = new Vector2(1300f, 800f);
    Vector3[] velikost;

    void Start()
    {
        Pripravit(titul);
        Pripravit(podtitul);
        velikost = new Vector3[tlacitka.Length];
        for (int i = 0; i < tlacitka.Length; i++)
        {
            RectTransform t = tlacitka[i];
            TlacitkoKresba k = t.GetComponent<TlacitkoKresba>();
            if (k != null) k.enabled = false;
            velikost[i] = t.localScale;
            t.localScale = Vector3.zero;
        }
        tuzka.anchoredPosition = mimo;
        StartCoroutine(Psat());
    }

    void Pripravit(Image obr)
    {
        obr.type = Image.Type.Filled;
        obr.fillMethod = Image.FillMethod.Horizontal;
        obr.fillOrigin = 0;
        obr.fillAmount = 0f;
    }

    IEnumerator Psat()
    {
        yield return new WaitForSeconds(0.3f);
        yield return Napsat(titul, titulTime);
        yield return Napsat(podtitul, podtitulTime);
        StartCoroutine(Odletet());
        for (int i = 0; i < tlacitka.Length; i++)
        {
            StartCoroutine(Vyskocit(tlacitka[i], velikost[i]));
            yield return new WaitForSeconds(0.12f);
        }
    }

    IEnumerator Napsat(Image obr, float trvani)
    {
        RectTransform rt = obr.rectTransform;
        float levy = rt.anchoredPosition.x - rt.rect.width * 0.5f;
        float dole = rt.anchoredPosition.y - rt.rect.height * 0.25f;

        // ruka prileti k zacatku radku
        Vector2 odkud = tuzka.anchoredPosition;
        for (float t = 0f; t < 0.3f; t += Time.deltaTime)
        {
            tuzka.anchoredPosition = Vector2.Lerp(odkud, new Vector2(levy, dole), t / 0.3f);
            yield return null;
        }

        for (float t = 0f; t < trvani; t += Time.deltaTime)
        {
            float k = t / trvani;
            obr.fillAmount = k;
            // tuzka jezdi nahoru a dolu jako pri psani pismen
            float y = dole + Mathf.Abs(Mathf.Sin(t * 22f)) * rt.rect.height * 0.5f;
            tuzka.anchoredPosition = new Vector2(levy + rt.rect.width * k, y);
            yield return null;
        }
        obr.fillAmount = 1f;
    }

    IEnumerator Odletet()
    {
        Vector2 odkud = tuzka.anchoredPosition;
        for (float t = 0f; t < 0.5f; t += Time.deltaTime)
        {
            tuzka.anchoredPosition = Vector2.Lerp(odkud, mimo, t / 0.5f);
            yield return null;
        }
        tuzka.gameObject.SetActive(false);
    }

    IEnumerator Vyskocit(RectTransform t, Vector3 puvodni)
    {
        for (float c = 0f; c < 0.35f; c += Time.deltaTime)
        {
            float k = c / 0.35f;
            // preskoci trochu pres 1 a vrati se zpet
            float s = k < 0.7f ? Mathf.Lerp(0f, 1.2f, k / 0.7f) : Mathf.Lerp(1.2f, 1f, (k - 0.7f) / 0.3f);
            t.localScale = puvodni * s;
            yield return null;
        }
        t.localScale = puvodni;
        TlacitkoKresba k2 = t.GetComponent<TlacitkoKresba>();
        if (k2 != null) k2.enabled = true;
    }
}
