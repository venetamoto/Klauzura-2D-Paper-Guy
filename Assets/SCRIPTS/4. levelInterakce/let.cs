using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class let : MonoBehaviour
{
    public static float dolu = -0.4f;
    public static float doleva = -0.14f;
    public static bool vzlet = false;
    bool neverMore = false;
    public GameObject player;
    public GameObject sesit3;
    void Start()
    {
        vzlet = false;
    }

    void Update()
    {
        if (vzlet == true)
        {
            StartCoroutine(Přistání());
            transform.position = transform.position + new Vector3(doleva, dolu, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == player && neverMore == false) vzlet = true;
        if (other.gameObject == sesit3) vzlet = false;
    }

    public IEnumerator Přistání()
    {
        yield return new WaitForSeconds(5.5f);
        vzlet = false;
        neverMore = true;
    }
}