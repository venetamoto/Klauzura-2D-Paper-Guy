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
    static bool odchod;

    void Start()
    {
        odchod = false;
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
        if(player == null || cloud == null)
        {
            Destroy(gameObject);
        }

        if (player != null || cloud != null)
        {
            zkonzumovano += 1;
            Debug.Log("jídlo: " + zkonzumovano);
            eaten = true;
            player.Eat();
            Debug.Log("Snedeno: " + name);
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

        // poradi levelu: ines 2 -> Ines -> levely Filipa -> Varvara; kdyz je snedeno vsechno, jde se na dalsi scenu v buildu
        Scene scena = SceneManager.GetActiveScene();
        bool nasLevel = scena.name.ToLower().StartsWith("ines") || scena.name.Contains("Filip");
        gameObject.SetActive(false);

        // dal se jde, jen kdyz v levelu nezbylo zadne nesnedene jidlo (na obou strankach)
        int zbyva = 0;
        foreach (EdibleCollectible e in FindObjectsByType<EdibleCollectible>())
            if (!e.eaten) zbyva++;
        if (nasLevel) Debug.Log("Snedeno " + bod + " z " + celkem + ", zbyva " + zbyva);
        if (nasLevel && zbyva == 0 && !odchod && scena.buildIndex >= 0 && scena.buildIndex + 1 < SceneManager.sceneCountInBuildSettings)
        {
            odchod = true;
            Debug.Log("Snedeno vsechno, jde se na dalsi level (build " + (scena.buildIndex + 1) + ")");
            player.StartCoroutine(Dalsi(scena.buildIndex + 1));
        }
    }

    static IEnumerator Dalsi(int index)
    {
        yield return new WaitForSeconds(0.6f);
        SceneManager.LoadScene(index);
    }
}
