using UnityEngine;

public class dávkováníjídla : MonoBehaviour
{
    float vzdalenost = 0f;
    float okruh = 1.2f;
    int prijateJidlo = 0;
    public Transform player;
    void Start()
    {
        prijateJidlo = 0;
    }

    void Update()
    {
        if (player != null)
        {
            GameObject SMAZTO = GameObject.Find("dveře");
            vzdalenost = Vector2.Distance(transform.position, player.position);
            if (vzdalenost <= okruh && Input.GetKeyDown(KeyCode.F) && EdibleCollectible.zkonzumovano >= 1)
            {
                EdibleCollectible.zkonzumovano -= 1;
                prijateJidlo += 1;
                Debug.Log("přijato jídla: " + prijateJidlo);
                Debug.Log("jídlo: " + EdibleCollectible.zkonzumovano);
            }
        }
    }
}
