using UnityEngine;
using System.Collections;

public class checkpoint : MonoBehaviour
{
    public Transform cmarka;
    public static Transform mrak;
    public static bool aktivniVsude = false;
    public static float hrobx;
    public static float hroby;
    [SerializeField]private bool aktivniTady = false;
    void Start()
    {
        aktivniTady = false;
        aktivniVsude = false;
    }

    private void Update()
    {
        VyresetovatCheckpointy();
        if(Smrt.padl == true && aktivniTady == true)
        {
            Debug.Log("stalo se");
            Smrt.padl = false;
        }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            Debug.Log("Checkpoint!");
            aktivniVsude = true;
            VyresetovatCheckpointy();
            StartCoroutine(Kratochvíle());
        }
        else
        {
            aktivniTady = false;
        }
    }
    private IEnumerator Kratochvíle()
    {
        yield return new WaitForSeconds(0.1f);
        aktivniTady = true;
        aktivniVsude = false;
        hrobx = transform.position.x;
        hroby = transform.position.y;
    }

    public void VyresetovatCheckpointy()
    {
        if(aktivniVsude == true)
        {
            aktivniTady = false;
            Debug.Log("smažse");
        } 
    }
}
