using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Build.Reporting;
using System.Net;

public class destrukčníSkript : MonoBehaviour
{
    public GameObject bomba;
    public Transform BOMBA;
    public GameObject bombaAnimace;
    public GameObject zed1;
    public Transform ZED1;
    public GameObject zed12;
    public GameObject stul;
    public GameObject nuzky;
    public Transform NUZKY;
    public GameObject snura;
    public Transform SNURA;
    public GameObject zed2;
    public GameObject mrakTransformatorPrefab;
    public GameObject cmarkaTransformatorPrefab;
    public Transform player;
    public static bool bombaSebrano = false;
    bool nuzkySebrano = false;
    public static bool ustrihnuto = false;
    bool POCKEJ = false;
    bool bum = false;
    float okruh = 5f;
    float vzdalenost1 = 0f;
    float vzdalenost2 = 0f;
    float vzdalenost3 = 0f;
    float vzdalenost4 = 0f;

    Transform GRÁČ;


    void Start()
    {
        bombaSebrano = false;
        nuzkySebrano = false;
        ustrihnuto = false;
        POCKEJ = false;
        bum = false;
    }

    void Update()
    {
        GRÁČjeMrakAMrakJePlayer();
        if (ustrihnuto == true)
        {
            GameObject SMAZTO3 = GameObject.Find("zeď 2");
            StartCoroutine(ČAS());
            if (POCKEJ == true) Destroy(SMAZTO3);
        }
        if (bum == true)
        {
            Destroy(zed1);
            Destroy(zed12);
            Destroy(stul);
            Instantiate(mrakTransformatorPrefab, transform.position, transform.rotation);
            Destroy(cmarkaTransformatorPrefab);
            GameObject SMAZTO4 = GameObject.Find("exploze(Clone)");
            Destroy(SMAZTO4);
        }

        if(bomba != null)
        {
            vzdalenost1 = Vector2.Distance(GRÁČ.position, BOMBA.position);
            if(Input.GetKeyDown(KeyCode.F) && vzdalenost1 <= okruh && bomba.name.StartsWith("bomba"))
            {
                bombaSebrano = true;
                Destroy(bomba);
            }
        }
        if(zed1 != null)
        {
            vzdalenost2 = Vector2.Distance(GRÁČ.position, ZED1.position);
            if(Input.GetKeyDown(KeyCode.F) && vzdalenost2 <= okruh && zed1.name.StartsWith("zeď") && bombaSebrano == true)
            {
                Instantiate(bombaAnimace, transform.position, transform.rotation);
                StartCoroutine(Výbuch());
            }
        }
        if(GRÁČ != null)
        {
            if(nuzky != null)
            {
                GRÁČjePořádMrakAMrakJePlayer();
                vzdalenost3 = Vector2.Distance(GRÁČ.position, NUZKY.position);
                if(Input.GetKeyDown(KeyCode.F) && vzdalenost3 <= okruh && nuzky.name.StartsWith("nůžky"))
                {
                    GameObject SMAZTO = GameObject.Find("nůžky");
                    Destroy(SMAZTO);
                    nuzkySebrano = true;
                }
            }
            if(snura != null)
            {
                vzdalenost4 = Vector2.Distance(GRÁČ.position, SNURA.position);
                if(Input.GetKeyDown(KeyCode.F) && vzdalenost4 <= okruh && snura.name.StartsWith("šňůra") && nuzkySebrano == true)
                {
                    GameObject SMAZTO2 = GameObject.Find("šňůra");
                    Destroy(SMAZTO2);
                    ustrihnuto = true;
                }
            }
        }
    }

    void GRÁČjeMrakAMrakJePlayer()
    {
        GameObject mrak = GameObject.FindWithTag("Player");
        GRÁČ = mrak.transform;
    }
    void GRÁČjePořádMrakAMrakJePlayer()
    {
        if (GRÁČ == null)
        {
            GameObject mrak = GameObject.FindWithTag("Player");
            if (mrak != null)
            {
                GRÁČ = mrak.transform;
            }
        }
    }

    public IEnumerator ČAS()
    {
        yield return new WaitForSeconds(1f);
        POCKEJ = true;
    }
    public IEnumerator Výbuch()
    {
        yield return new WaitForSeconds(2f);
        bum = true;
    }
}