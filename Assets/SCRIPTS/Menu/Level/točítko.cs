using UnityEngine;

public class točítko : MonoBehaviour
{
    public static float rychlost;
    void Awake()
    {
        rychlost = 0.40f;
    }
    void Update()
    {
        transform.Rotate(0f, 0f, rychlost);
    }
}
