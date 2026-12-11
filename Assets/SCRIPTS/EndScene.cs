using UnityEngine;
using UnityEngine.SceneManagement;


public class EndScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int celkem;
    public int aktualne;

    public float endTimer = 0.3f;
    public string scena;


    public bool ending;



    void Start()
    {
        celkem = FindObjectsByType<EdibleCollectible>().Length;
        Debug.Log("celkem: " + celkem );

    }

    // Update is called once per frame
    void Update()
    {

        aktualne = FindObjectsByType<EdibleCollectible>().Length;
        Debug.Log("aktualne: " + aktualne );

    // v1: kdyz mame nula kresbicek, tak skonci level
    // v2: kdyz mame nula kresbicek, tak pustime animaci a pockame nejaky cas (endTimer), a az pak skonci level
     if (aktualne==0 && ending == false)
        {
            ending = true;
            Invoke("End",endTimer); // casovac, co pusti funkci az po nejakem case
        }

        
    }


    public void End()
    {
         SceneManager.LoadScene(scena);
    }
}
