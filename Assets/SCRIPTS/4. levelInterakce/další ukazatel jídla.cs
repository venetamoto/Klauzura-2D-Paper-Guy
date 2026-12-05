using UnityEngine;
using TMPro;

public class dalšíukazateljídla : MonoBehaviour
{
    public TextMeshPro textik;

    void Update()
    {
        textik.text = květináč.prijateJidlo + "/25 jídla";
    }
}
