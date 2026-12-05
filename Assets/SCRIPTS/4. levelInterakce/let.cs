using Unity.VisualScripting;
using UnityEngine;

public class let : MonoBehaviour
{
    [SerializeField]float dolu = 0;
    [SerializeField]float doleva = 0;
    bool vzlet = false;
    public GameObject player;
    void Start()
    {
        vzlet = false;
    }

    void Update()
    {
        if (vzlet == true) transform.position = transform.position + new Vector3(doleva, dolu, 0);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player") vzlet = true;
    }
}
