using UnityEngine;

public class sebratSemínko : MonoBehaviour
{
    float okruh = 4f;
    float vzdalenost = 0f;
    public Transform player;

    void Update()
    {
        vzdalenost = Vector2.Distance(transform.position, player.position);
        if(Input.GetKeyDown(KeyCode.F) && vzdalenost <= okruh)
        {
            květináč.seminko = true;
            Destroy(gameObject);
        }
    }
}
