using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class EdibleCollectible : MonoBehaviour
{
    public float waitForTongue = 0.35f;
    public float flyTime = 0.3f;
    bool eaten;
    public static int bod = 0;
    public int bod2 = 0; // kopie bod pro inspektor
    public static int zkonzumovano = 0;

    public bool IsEaten => eaten;

    // kolik jidla je v levelu celkem
    static int celkem;

    void Start()
    {
        // kazdy level pocita snedene jidlo od nuly (jinak se bod pricita z minuleho levelu i z minuleho Play)
        bod = 0;
        bod2 = 0;
        celkem = FindObjectsByType<EdibleCollectible>().Length;
        zkonzumovano = 0;
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (eaten || !enabled) return;

        PlayerController2D player = other.GetComponentInParent<PlayerController2D>();
        ovládáníMraku cloud = other.GetComponentInParent<ovládáníMraku>();
        // na urovnich Varvary jidlo zaleti do pusy jako driv (nezmizi hned)
        bool varvara = SceneManager.GetActiveScene().name.StartsWith("Varvara");
        if(!varvara && (player == null || cloud == null))
        {
            Destroy(gameObject);
        }

        if (player != null || cloud != null)
        {
            zkonzumovano += 1;
            Debug.Log("jídlo: " + zkonzumovano);
            eaten = true;
            if (player != null)
                player.Eat();
            Debug.Log("Snedeno: " + name + " v poctu: " + zkonzumovano + "z celkem: " + celkem);
            StartCoroutine(FlyIntoMouth(player));
        }
    }

    // jazyk vec chnapne a ona zaleti do tlamy na brisku
    IEnumerator FlyIntoMouth(PlayerController2D player)
    {
        yield return new WaitForSeconds(waitForTongue);

        Vector3 start = transform.position;
        Vector3 startScale = transform.localScale;
        for (float t = 0f; t < flyTime; t += Time.deltaTime)
        {
            Vector3 mouth = player.transform.position + new Vector3(0.3f * player.Facing, 0.33f, 0f);
            float k = t / flyTime;
            transform.position = Vector3.Lerp(start, mouth, k);
            transform.localScale = startScale * (1f - k);
            yield return null;
        }
        bod += 1;
        bod2 = bod;

        Debug.Log("CHECK: bod = " + bod + ", celkem = " + celkem);

        // na urovnich Varvary jidlo jen zmizi, dal se jde vlastnimi vychody (LevelExit, konce)
        if (SceneManager.GetActiveScene().name.StartsWith("Varvara"))
        {
            gameObject.SetActive(false);
        }
        else if (zkonzumovano >= celkem)
        {
            Debug.Log("Snedeno vsechny");

            string dalsi = player.nextSceneName;
            if (dalsi != null && bod >= celkem && dalsi != "")
            {
                Debug.Log("Snedeno vsech " + celkem + ", jde se na " + dalsi);
                player.StartCoroutine(Dalsi(dalsi));
            }

        } else
        {
            gameObject.SetActive(false);
        }
        
    }

    static IEnumerator Dalsi(string scena)
    {
        Debug.Log("funguje dalsi!");

        yield return new WaitForSeconds(0.6f);
        SceneManager.LoadScene(scena);
    }
}
