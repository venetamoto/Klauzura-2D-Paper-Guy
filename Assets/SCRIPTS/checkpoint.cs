using UnityEngine;
using System.Collections;

public class checkpoint : MonoBehaviour
{
    public Transform cmarka;
    public Transform mrak;
    public bool aktivniVsude = false;
    [SerializeField]private bool aktivniTady = false;
    void Start()
    {
        aktivniTady = false;
        aktivniVsude = false;
    }

    void Update()
    {
        if(Smrt.padl == true && aktivniTady == true)
        {
            Debug.Log("stalo se");
            Smrt.padl = false;
            mrak.position = transform.position;
        }
        if(aktivniVsude == false)
        {
            aktivniTady = false;
            aktivniVsude = true;
        } 
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            Debug.Log("Checkpoint!");
            aktivniVsude = false;
            StartCoroutine(Milisekunda());
        }
    }
    public IEnumerator Milisekunda()
    {
        yield return new WaitForSeconds(0.1f);
        aktivniTady = true;
    }
}
