using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Smrt : MonoBehaviour
{
    public GameObject mrtvaCmarkaPrefab;
    public GameObject kameraman;
    GameObject hráč;
    bool nesmrtelnost = false;
    public static bool padl = false;
    void Start()
    {
        padl = false;
        nesmrtelnost = false;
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
            if (collision.gameObject.tag == "Player" && nesmrtelnost == false)
            {
                hráč = GameObject.FindWithTag("Player");
                // animace smrti tam, kde hrac umrel (ne uprostred smrtici zony)
                Vector3 kdeUmrel = collision.transform.position;
                hráč.transform.position = new Vector3(checkpoint.hrobx, checkpoint.hroby, 0);
                hráč.SetActive(false);
                Instantiate(mrtvaCmarkaPrefab, kdeUmrel, Quaternion.identity);
                StartCoroutine(Počkej());
            }
        }
    }
    public IEnumerator Počkej()
    {
        nesmrtelnost = true;
        yield return new WaitForSeconds(1f);
        Debug.Log("vál");
        padl = true;
        GameObject mrtvola = GameObject.Find("mrtváČmárka(Clone)");
        Destroy(mrtvola);
        nesmrtelnost = false;
        hráč.SetActive(true);
        dashUI.spustSlider = false;
        ovládáníMraku.POCKEJ = false;
        ovládáníMraku.muzes = false;
        ovládáníMraku.muzeZkrz = false;
        ovládáníMraku.Uh = true;
    }
}