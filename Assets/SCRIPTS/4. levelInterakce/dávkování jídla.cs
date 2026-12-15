using UnityEngine;

public class dávkováníjídla : MonoBehaviour
{
    [SerializeField]float vzdalenost = 0f;
    float okruh = 4f;
    public static int prijateJidlo = 0;
    public Transform player;
    void Start()
    {
        prijateJidlo = 0;
    }

    void Update()
    {
        if (player != null)
        {
            GameObject SMAZTO = GameObject.FindWithTag("dveře");
            vzdalenost = Vector2.Distance(transform.position, player.position);
            if (vzdalenost <= okruh && Input.GetKeyDown(KeyCode.F) && EdibleCollectible.zkonzumovano >= 1)
            {
                Debug.Log("vál se stal");
                EdibleCollectible.zkonzumovano -= 1;
                prijateJidlo += 1;
                Debug.Log("přijato jídla: " + prijateJidlo);
                Debug.Log("jídlo: " + EdibleCollectible.zkonzumovano);
            }

            if(prijateJidlo == 25) Destroy(SMAZTO);
        }
    }
}
