using UnityEngine;

public class klouzání : MonoBehaviour
{
    public Transform mrak;
    [SerializeField]float vzdalenost = 0f;
    void Start()
    {
    
    }

    void Update()
    {
        vzdalenost = Vector2.Distance(transform.position, mrak.position);
        if (Input.GetKey(KeyCode.W))
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - 6 / 1.001f * Time.deltaTime, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.localPosition = new Vector3(transform.localPosition.x + 6 * 1.001f * Time.deltaTime, transform.localPosition.y, 0);
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.localPosition = new Vector3(transform.localPosition.x - 6 / 1.001f * Time.deltaTime, transform.localPosition.y, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + 6 * 1.001f * Time.deltaTime, 0);
        }
    }
}
