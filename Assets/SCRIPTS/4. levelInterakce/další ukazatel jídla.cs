using UnityEngine;
using TMPro;

public class dalšíukazateljídla : MonoBehaviour
{
    public TextMeshPro textik;

    void Update()
    {
        textik.text = dávkováníjídla.prijateJidlo + "/25 jídla";
    }
}
