using UnityEngine;
using UnityEngine.SceneManagement;

public class čtvrtýLevelTransport : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == ("Player"))
        {
            SceneManager.LoadScene("Varvara");
        }
    }
}
