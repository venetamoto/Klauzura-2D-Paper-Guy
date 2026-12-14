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
    float hopX;
    float hopY;
    float hoplyHopX;
    float hoplyHopY;

    [SerializeField] float speedDrop;

    bool dash = false;
    bool muzes = false;
    public static bool POCKEJ = false;
    public bool canDash = true;
    public SpriteRenderer spriteRenderer;
    public proměnaNaMrak promena;

    void Start()
    {
        POCKEJ = false;
        muzes = false;
        canDash = true;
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
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false && canDash == true)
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
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false && canDash == true)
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
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false && canDash == true)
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
                if(Input.GetKeyDown(KeyCode.LeftShift) && POCKEJ == false && canDash == true)
                {
                    StartCoroutine(Dash());
                    StartCoroutine(NeDash());
                    speedX = speedX * nasobitel;
                    speedY = speedY * nasobitel;
                }
            }
        }
    }

    public IEnumerator ČEKEJ()
    {
        yield return new WaitForSeconds(0.05f);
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
        yield return new WaitForSeconds(0.05f);
        speedX = speedX / nasobitel;
        speedY = speedY / nasobitel;
    }

    public IEnumerator Zranění()
    {
        yield return new WaitForSeconds(2f);
        speedX = 20f;
        speedY = 20f;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Respawn")
        {
            speedX = 1f;
            speedY = 1f;
            StartCoroutine(Zranění());
        }

        if(other.gameObject.tag == "proskok" && other.gameObject.tag == "omítka")
        {
            canDash = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "proskok" && other.gameObject.tag == "omítka")
        {
            canDash = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "omítka" && collision.gameObject.tag != "proskok")
        {
            canDash = false;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "omítka" && collision.gameObject.tag != "proskok")
        {
            canDash = true;
        }
    }
}