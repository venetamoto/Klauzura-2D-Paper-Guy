using UnityEngine;

public class stisknifscript : MonoBehaviour
{
    float vzdalenost = 0f;
    float okruh = 4f;
    public string Tag = "Player";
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
        if(cílovýObjektNeexistuje != null)
        {
            if(cílovýObjektNeexistuje != null)
            {
                vzdalenost = Vector2.Distance(transform.position, hrac.position);
                if (vzdalenost <= okruh) spriteRenderer.enabled = true;
            }
            if(cílovýObjektNeexistuje == null || vzdalenost >= okruh) spriteRenderer.enabled = false;
        }
        if(cílovýObjektNeexistuje == null)
        {
            Destroy(gameObject);
            return;
        }
        if(!string.IsNullOrEmpty(cílovýObjektExistuje))
        {
            if(!string.IsNullOrEmpty(cílovýObjektExistuje))
            {
                vzdalenost = Vector2.Distance(transform.position, hrac.position);
                if (vzdalenost <= okruh) spriteRenderer.enabled = true;
            }
            if(string.IsNullOrEmpty(cílovýObjektExistuje) || vzdalenost >= okruh) spriteRenderer.enabled = false;
        }
        if(cílovýObjektExistuje == null)
        {
            Destroy(gameObject);
            return;
        }

        if (hrac == null)
        {
            NajdiHracePodleTagu();
        }
        if (hrac != null)
        {
            Vector3 pozice = hrac.position;
        }
    }

    void NajdiHracePodleTagu()
    {
        if (string.IsNullOrEmpty(Tag)) return;

        GameObject objekt = GameObject.FindWithTag(Tag);
        hrac = objekt.transform;
    }
}
