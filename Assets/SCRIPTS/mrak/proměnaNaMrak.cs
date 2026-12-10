using UnityEngine;
using System.Collections;

public class proměnaNaMrak : MonoBehaviour
{
    public GameObject mrakTransformatorPrefab;
    public GameObject cmarkaTransformatorPrefab;
    public static bool mrakTransformace = false;
    bool cmarkaTransformace = false;
    public static bool znicCmarku = false;
    public static bool znicMrak = false;
    public static bool znicZed = false;
    public static bool znicZed2 = false;
    private bool neverMore = false;
    void Start()
    {
        znicCmarku = false;
        znicMrak = false;
        znicZed = false;
        znicZed2 = false;
        mrakTransformace = false;
        cmarkaTransformace = false;
        neverMore = false;
    }

    void Update()
    {
        if (mrakTransformace == true)
        {
            Instantiate(mrakTransformatorPrefab, transform.position, transform.rotation);
            Destroy(gameObject);
        }
        else if (cmarkaTransformace == true)
        {
            Instantiate(cmarkaTransformatorPrefab, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "zdivo")
        {
            if (destrukčníSkript.bombaSebrano == true)
            {
                znicZed = true;
                mrakTransformace = true;
                znicMrak = true;
                transform.position = new Vector3(4f, -10f, 0f);
                destrukčníSkript.bombaSebrano = false;
            }
        }
        if (collision.gameObject.tag == "čmárkaTransformator")
        {
            cmarkaTransformace = true;
            znicCmarku = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "vrtule" && neverMore == false)
        {
            Debug.Log("kolize");
            neverMore = true;
            cmarkaTransformace = true;
            mrakTransformace = false;
            other.enabled = false;
        }
    }
}
