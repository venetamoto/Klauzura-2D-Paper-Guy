using UnityEngine;
using UnityEngine.SocialPlatforms;
using System.Collections;
using UnityEditor.Build.Reporting;
using UnityEngine.InputSystem.LowLevel;

public class bombardace : MonoBehaviour
{
    bool probiha = false;
    public GameObject explozeAnimace;
    private GameObject SMAZTO;
    void Start()
    {
        probiha = false;
    }

    void Update()
    {
        if (probiha == false)
        {
            probiha = true;
            StartCoroutine(Odpočet());
        }
    }

    public IEnumerator Odpočet()
    {
        float random = Random.Range(5f, 50f);
        yield return new WaitForSeconds(random);
        SMAZTO = Instantiate(explozeAnimace, transform.position, transform.rotation);
        yield return new WaitForSeconds(1f);
        SMAZTO.transform.position = new Vector3(0, 0, transform.position.z);
        yield return new WaitForSeconds(1f);
        Destroy(SMAZTO);
        probiha = false;
    }
}
