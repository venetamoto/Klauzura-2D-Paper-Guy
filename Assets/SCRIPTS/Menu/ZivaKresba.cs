using UnityEngine;

// kresba v menu se jemne "trese" jako rucne kreslena animace
public class ZivaKresba : MonoBehaviour
{
    public float uhel = 0.7f;
    public float posun = 2f;
    public float kazdych = 0.12f;

    Vector3 zaklad;
    float cas;
    float otoceni;

    void Awake()
    {
        zaklad = transform.localPosition;
        otoceni = transform.localEulerAngles.z;
    }

    void Update()
    {
        cas += Time.unscaledDeltaTime;
        if (cas < kazdych) return;
        cas = 0f;
        transform.localPosition = zaklad + new Vector3(Random.Range(-posun, posun), Random.Range(-posun, posun), 0f);
        transform.localRotation = Quaternion.Euler(0f, 0f, otoceni + Random.Range(-uhel, uhel));
    }
}
