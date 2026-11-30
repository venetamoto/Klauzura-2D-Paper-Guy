using System.Collections;
using UnityEngine;

public class FadingPlatform : MonoBehaviour
{
    [Tooltip("Za jak dlouho se papir pod nohama rozdrobi.")]
    public float destroyDelay = 0.4f;

    bool started;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (started || collision.collider.GetComponentInParent<PlayerController2D>() == null) return;
        started = true;
        StartCoroutine(Drolit());
    }

    // papir se trese a bledne, pak zmizi
    IEnumerator Drolit()
    {
        SpriteRenderer[] srs = GetComponentsInChildren<SpriteRenderer>();
        Color[] c = new Color[srs.Length];
        for (int i = 0; i < srs.Length; i++) c[i] = srs[i].color;
        NapisNaPlosine[] napisy = GetComponentsInChildren<NapisNaPlosine>();
        foreach (NapisNaPlosine n in napisy) n.enabled = false;
        Vector3 pos = transform.position;
        for (float t = 0f; t < destroyDelay; t += Time.deltaTime)
        {
            float k = t / destroyDelay;
            transform.position = pos + new Vector3(Random.Range(-0.04f, 0.04f), Random.Range(-0.04f, 0.04f), 0f);
            for (int i = 0; i < srs.Length; i++)
                if (srs[i] != null) srs[i].color = new Color(c[i].r, c[i].g, c[i].b, c[i].a * (1f - k * 0.7f));
            yield return null;
        }
        Destroy(gameObject);
    }
}
