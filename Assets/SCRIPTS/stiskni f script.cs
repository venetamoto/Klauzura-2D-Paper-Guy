using UnityEngine;

public class stisknifscript : MonoBehaviour
{
    float vzdalenost = 0f;
    float okruh = 4f;
    public Transform player;
    public SpriteRenderer spriteRenderer;
    public GameObject cílovýObjektNeexistuje;
    public GameObject cílovýObjektExistuje;
    void Start()
    {
        spriteRenderer.enabled = false;
    }

    void Update()
    {
        if(cílovýObjektNeexistuje != null)
        {
            if(cílovýObjektNeexistuje == null)
            {
                vzdalenost = Vector2.Distance(transform.position, player.position);
                if (vzdalenost <= okruh) spriteRenderer.enabled = true;
                else spriteRenderer.enabled = false;
            }
            else spriteRenderer.enabled = false;
        }
        if(cílovýObjektExistuje != null)
        {
            if(cílovýObjektExistuje != null)
            {
                vzdalenost = Vector2.Distance(transform.position, player.position);
                if (vzdalenost <= okruh) spriteRenderer.enabled = true;
                else spriteRenderer.enabled = false;
            }
            else spriteRenderer.enabled = false;
        }
    }
}
