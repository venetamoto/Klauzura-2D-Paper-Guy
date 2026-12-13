using UnityEngine;

public class stisknifscript : MonoBehaviour
{
    float vzdalenost = 0f;
    float okruh = 5f;
    public SpriteRenderer spriteRenderer;
    public GameObject cílovýObjektNeexistuje;
    public string cílovýObjektExistuje;
    private Transform hrac;
    void Start()
    {
        spriteRenderer.enabled = false;
        NajdiHracePodleTagu();
    }

    void Update()
    {
        if(hrac == null) NajdiHracePodleTaguZASE();
        if(string.IsNullOrEmpty(cílovýObjektExistuje))
        {
            if(cílovýObjektNeexistuje != null)
            {
                vzdalenost = Vector2.Distance(transform.position, hrac.position);
                if(vzdalenost <= okruh) spriteRenderer.enabled = true;
                if(cílovýObjektNeexistuje == null || vzdalenost >= okruh) spriteRenderer.enabled = false;
            }
            if(cílovýObjektNeexistuje == null)
            {
                Destroy(gameObject);
            }
        }

        if(cílovýObjektNeexistuje == null)
        {
            if(!string.IsNullOrEmpty(cílovýObjektExistuje))
            {
                vzdalenost = Vector2.Distance(transform.position, hrac.position);
                if(vzdalenost <= okruh) spriteRenderer.enabled = true;
                if(string.IsNullOrEmpty(cílovýObjektExistuje) || vzdalenost >= okruh) spriteRenderer.enabled = false;
            }
            if(cílovýObjektExistuje == null)
            {
                Destroy(gameObject);
            }
        }

        if (hrac == null)
        {
            NajdiHracePodleTagu();
        }
    }

    void NajdiHracePodleTagu()
    {
        if (string.IsNullOrEmpty("Player")) return;

        GameObject objekt = GameObject.FindWithTag("Player");
        hrac = objekt.transform;
    }

    void NajdiHracePodleTaguZASE()
    {
        if (hrac == null)
        {
            GameObject objekt = GameObject.FindWithTag("Player");
            if (objekt != null)
            {
                hrac = objekt.transform;
            }
        }
    }
}
