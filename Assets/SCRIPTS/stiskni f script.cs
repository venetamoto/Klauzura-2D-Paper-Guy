using UnityEngine;

public class stisknifscript : MonoBehaviour
{
    float vzdalenost = 0f;
    float okruh = 4f;
    public Transform player;
    public SpriteRenderer spriteRenderer;
    public GameObject cílovýObjektNeexistuje;
    public string cílovýObjektExistuje;
    void Start()
    {
        spriteRenderer.enabled = false;
    }

    void Update()
    {
        if(cílovýObjektNeexistuje != null)
        {
            if(cílovýObjektNeexistuje != null)
            {
                vzdalenost = Vector2.Distance(transform.position, player.position);
                if (vzdalenost <= okruh) spriteRenderer.enabled = true;
            }
            if(cílovýObjektNeexistuje == null || vzdalenost >= okruh) spriteRenderer.enabled = false;
        }
        if(!string.IsNullOrEmpty(cílovýObjektExistuje))
        {
            if(!string.IsNullOrEmpty(cílovýObjektExistuje))
            {
                vzdalenost = Vector2.Distance(transform.position, player.position);
                if (vzdalenost <= okruh) spriteRenderer.enabled = true;
            }
            if(string.IsNullOrEmpty(cílovýObjektExistuje) || vzdalenost >= okruh) spriteRenderer.enabled = false;
        }
    }
}
