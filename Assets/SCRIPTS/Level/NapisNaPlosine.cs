using UnityEngine;

// Napis propiskou na plosine. Plosina je natazeny ctverec a guma ji zkracuje -
// napis si drzi svoji velikost a misto a bledne, jak guma plosinu maze.
public class NapisNaPlosine : MonoBehaviour
{
    Vector3 velikost;
    Vector3 posun;
    float sirka0;
    float x0;
    SpriteRenderer sr;
    Color barva;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        barva = sr.color;
        velikost = transform.lossyScale;
        posun = transform.position - transform.parent.position;
        sirka0 = transform.parent.lossyScale.x;
        x0 = transform.position.x;
    }

    void LateUpdate()
    {
        Transform p = transform.parent;
        Vector3 ps = p.lossyScale;
        transform.localScale = new Vector3(velikost.x / ps.x, velikost.y / ps.y, 1f);

        float k = ps.x / sirka0;
        Vector3 pos = p.position + posun;
        if (k < 0.999f) pos.x = x0;
        transform.position = pos;
        sr.color = new Color(barva.r, barva.g, barva.b, barva.a * Mathf.Clamp01(k * 1.3f - 0.3f));
    }
}
