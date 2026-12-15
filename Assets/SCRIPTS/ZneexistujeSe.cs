using UnityEngine;

public class ZneexistujeSe : MonoBehaviour
{
    public EdgeCollider2D edgeCollider;
    void Update()
    {
        if(ovládáníMraku.muzeZkrz == true) edgeCollider.enabled = false;
        if(ovládáníMraku.muzeZkrz == false) edgeCollider.enabled = true;
    }
}
