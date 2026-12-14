using UnityEngine;
using System.Collections;

public class checkpoint : MonoBehaviour
{
    public Transform cmarka;
    public Transform mrak;
    public Transform TenhleCheckpoint;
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
        hrobx = TenhleCheckpoint.transform.position.x;
        hroby = TenhleCheckpoint.transform.position.y;
        VyresetovatCheckpointy();
        if(Smrt.padl == true && aktivniTady == true)
        {
            Debug.Log("stalo se");
            Smrt.padl = false;
            mrak.position = transform.position;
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
        yield return new WaitForSeconds(1f);
        aktivniTady = true;
        aktivniVsude = false;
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
