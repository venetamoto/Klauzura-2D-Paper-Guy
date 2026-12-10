using UnityEngine;

// Velikonocni vajicko: kdyz hrdina stoji v okne domku dele nez 10 s, 2 s mava ruckou.
public class MavaniVOkne : MonoBehaviour
{
    public PlayerController2D player;
    public PlayerKresba kresba;
    [Tooltip("Dolni okna domku: x od, x do.")]
    public Vector2[] okna = { new Vector2(26.3f, 29.4f), new Vector2(32.6f, 35.7f) };
    [Tooltip("Hrdina musi byt dole na podlaze (pod touto vyskou).")]
    public float yMax = -1.9f;
    public float cekat = 10f;
    public float mavatDlouho = 2f;

    float stoji;
    float mava;

    void Update()
    {
        if (player == null || kresba == null) return;

        if (mava > 0f)
        {
            mava -= Time.deltaTime;
            if (mava <= 0f) kresba.mava = false;
            return;
        }

        Vector3 p = player.transform.position;
        bool vOkne = false;
        foreach (Vector2 o in okna)
            if (p.x > o.x && p.x < o.y) vOkne = true;

        if (vOkne && p.y < yMax && player.IsGrounded && Mathf.Abs(player.Velocity.x) < 0.1f) stoji += Time.deltaTime;
        else stoji = 0f;

        if (stoji > cekat)
        {
            stoji = 0f;
            mava = mavatDlouho;
            kresba.mava = true;
            Debug.Log("Hrdina mava z okna");
        }
    }
}
