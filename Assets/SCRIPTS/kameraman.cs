using UnityEngine;

public class kameraman : MonoBehaviour
{
    public Transform hráč;
    public Transform mrak;

    void Update()
    {
        if(hráč != null) transform.position = new Vector3(hráč.position.x, hráč.position.y, -7);
        if(mrak != null) transform.position = mrak.position;
    }
}
