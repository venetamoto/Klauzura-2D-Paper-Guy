using System.Collections;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class ovládáníMraku : MonoBehaviour
{
    [SerializeField]float speedX = 1f;
    [SerializeField]float speedY = 1f;
    [SerializeField]float zakladniSpeedX;
    [SerializeField]float zakladniSpeedY;
    [SerializeField]float nasobitel = 0f;
    [SerializeField]float speedDrop;
    public static bool Uh = false;

    public static bool muzes = false;
    public static bool POCKEJ = false;
    public static bool muzeZkrz = false;
    public SpriteRenderer spriteRenderer;
    public proměnaNaMrak promena;

    void Start()
    {
        POCKEJ = false;
        muzes = false;
        muzeZkrz = true;
        Uh = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    void Update()
    {
        transform.position = transform.position + new Vector3(Input.GetAxis("Horizontal")*speedX*Time.deltaTime, Input.GetAxis("Vertical")*speedY*Time.deltaTime, 0);

        if (Input.GetKeyDown(KeyCode.D)) spriteRenderer.flipX = false;
        if (Input.GetKeyDown(KeyCode.A)) spriteRenderer.flipX = true;

    if (let.vzlet == true) transform.position = transform.position + new Vector3(let.doleva, let.dolu, 0);

    //dash
        if(Input.GetKey(KeyCode.W))
        {
            StartCoroutine(ČEKEJ());
            if(muzes == true)
            {
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false)
                {
                    StartCoroutine(Dash());
                    StartCoroutine(NeDash());
                    speedX = speedX * nasobitel;
                    speedY = speedY * nasobitel;
                }
            }
        }
        if(Input.GetKey(KeyCode.A))
        {
            StartCoroutine(ČEKEJ());
            if(muzes == true)
            {
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false)
                {
                    StartCoroutine(Dash());
                    StartCoroutine(NeDash());
                    speedX = speedX * nasobitel;
                    speedY = speedY * nasobitel;
                }
            }
        }
        if(Input.GetKey(KeyCode.S))
        {
            StartCoroutine(ČEKEJ());
            if(muzes == true)
            {
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false)
                {
                    StartCoroutine(Dash());
                    StartCoroutine(NeDash());
                    speedX = speedX * nasobitel;
                    speedY = speedY * nasobitel;
                }
            }
        }
        if(Input.GetKey(KeyCode.D))
        {
            StartCoroutine(ČEKEJ());
            if(muzes == true)
            {
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false)
                {
                    StartCoroutine(Dash());
                    StartCoroutine(NeDash());
                    speedX = speedX * nasobitel;
                    speedY = speedY * nasobitel;
                }
            }
        }
        if(Uh == true)
        {
            speedX = zakladniSpeedX;
            speedY = zakladniSpeedY;
            Uh = false;
        }
    }

    public IEnumerator ČEKEJ()
    {
        yield return new WaitForSeconds(0.1f);
        muzes = true;
    }

    public IEnumerator NeDash()
    {
        dashUI.spustSlider = true;
        POCKEJ = true;
        yield return new WaitForSeconds(0.5f);
        POCKEJ = false;
        dashUI.zmensise = true;
        dashUI.spustSlider = false;
    }

    public IEnumerator Dash()
    {
        muzeZkrz = true;
        yield return new WaitForSeconds(0.1f);
        muzeZkrz = false;
        speedX = speedX / nasobitel;
        speedY = speedY / nasobitel;
    }
}