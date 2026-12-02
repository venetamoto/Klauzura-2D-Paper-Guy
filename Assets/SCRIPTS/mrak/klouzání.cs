using Unity.Collections;
using UnityEngine;

public class klouzání : MonoBehaviour
{
    public Transform mrak;
    [SerializeField]float vzdalenost = 0f;
    [SerializeField]float rychlost = 0f;
    float rychlostNavyseni = 1f;
    void Start()
    {
    
    }

    void Update()
    {
        vzdalenost = Vector2.Distance(transform.position, mrak.position);
        if (Input.GetKey(KeyCode.W))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + 2 / rychlost / 1.01f * Time.deltaTime, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position = new Vector3(transform.position.x + 2 * rychlost * 1.01f * Time.deltaTime, transform.position.y, 0);
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.position = new Vector3(transform.position.x - 2 / rychlost / 1.01f * Time.deltaTime, transform.position.y, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - 2 * rychlost * 1.01f * Time.deltaTime, 0);
        }

        if (transform.position.x >= 0.0001f || transform.position.x >= -0.0001f || transform.position.y >= 0.0001f || transform.position.y >= -0.0001f)
        {
            if (Input.GetKey(KeyCode.W)) rychlost = vzdalenost * rychlostNavyseni;
            if (Input.GetKey(KeyCode.A)) rychlost = vzdalenost * rychlostNavyseni;
            if (Input.GetKey(KeyCode.S)) rychlost = vzdalenost * rychlostNavyseni;
            if (Input.GetKey(KeyCode.D)) rychlost = vzdalenost * rychlostNavyseni;

            if (!Input.GetKey(KeyCode.W)) rychlost = vzdalenost / rychlostNavyseni;
            if (!Input.GetKey(KeyCode.A)) rychlost = vzdalenost / rychlostNavyseni;
            if (!Input.GetKey(KeyCode.S)) rychlost = vzdalenost / rychlostNavyseni;
            if (!Input.GetKey(KeyCode.D)) rychlost = vzdalenost / rychlostNavyseni;

            if (transform.position.x >= 0.0001f || transform.position.x >= -0.0001f || transform.position.y >= 0.0001f || transform.position.y >= -0.0001f)
            {
                mrak.position = Vector2.Lerp(mrak.position, transform.position, rychlost);
            }  
        }
    }
}
