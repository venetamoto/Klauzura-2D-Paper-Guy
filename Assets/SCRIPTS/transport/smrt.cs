using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Rendering;

public class Smrt : MonoBehaviour
{
    public GameObject mrtvaCmarkaPrefab;
    public GameObject mrak;
    public GameObject kameraman;
    bool cekani = false;
    public static bool padl = false;
    string scena;
    void Start()
    {
        cekani = false;
        padl = false;
    }
    void Update()
    {
        if (gameObject == kameraman)
        {
            kameraman.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(mrtvaCmarkaPrefab != null)
        {
            if (collision.gameObject.tag == "Player")
            {
                GameObject hráč = GameObject.FindWithTag("Player");
                Destroy(hráč);
                Instantiate(mrtvaCmarkaPrefab, hráč.transform.position, transform.rotation);
                StartCoroutine(Počkej());
            }
        }
    }
    public IEnumerator Počkej()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("vál");
        scena = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(scena);
        padl = true;
    }
}