using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class ovládáníMraku : MonoBehaviour
{
    [SerializeField]float speedX = 1f;
    [SerializeField]float speedX2 = 1.2f;
    [SerializeField]float speedX3 = -1.2f;
    [SerializeField]float speedX4 = 0f;
    [SerializeField]float speedX5 = 0f;
    [SerializeField]float speedY = 1f;
    [SerializeField]float speedY2 = 0f;
    [SerializeField]float speedY3 = 0f;
    [SerializeField]float speedY4 = 1.2f;
    [SerializeField]float speedY5 = -1.2f;

    [SerializeField] float speedDrop;

    
    bool dash = false;
    bool cas = false;
    bool coolDown = false;
    bool dash2 = false;
    bool cas2 = false;
    bool coolDown2 = false;
    bool dash3 = false;
    bool cas3 = false;
    bool coolDown3 = false;
    bool dash4 = false;
    bool cas4 = false;
    bool coolDown4 = false;
    public static bool POCKEJ = false;
    public bool canDash = true;
    public SpriteRenderer spriteRenderer;
    public proměnaNaMrak promena;

    void Start()
    {
        coolDown = false;
        cas = false;
        dash = false;
        coolDown2 = false;
        cas2 = false;
        dash2 = false;
        coolDown3 = false;
        cas3 = false;
        dash3 = false;
        coolDown4 = false;
        cas4 = false;
        dash4 = false;
        POCKEJ = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    void Update()
    {
        transform.position = transform.position + new Vector3(Input.GetAxis("Horizontal")*speedX*Time.deltaTime, Input.GetAxis("Vertical")*speedY*Time.deltaTime, 0);

        if (Input.GetKeyDown(KeyCode.D)) spriteRenderer.flipX = false;
        if (Input.GetKeyDown(KeyCode.A)) spriteRenderer.flipX = true;

    if (let.vzlet == true) transform.position = transform.position + new Vector3(let.doleva, let.dolu, 0);

    //dash pro pravou stranu
        if (canDash == false) return;
            
            if (POCKEJ == false)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    cas = true;
                    coolDown = true;
                }
                if (coolDown == true)
                {
                    if (cas == true)
                    {
                        if (Input.GetKeyDown(KeyCode.W))
                        {
                            StartCoroutine(Počkej());
                            dash = true;
                        }
                    }
                }
                if (dash == true)
                {
                    transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX2, transform.position.y+Time.deltaTime*speedY2, 0);
                    StartCoroutine(CoolDown());
                }
            }

    //dash pro levou stranu
        if (canDash == false) return;
            
            if (POCKEJ == false)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    cas = true;
                    coolDown = true;
                }
                if (coolDown == true)
                {
                    if (cas == true)
                    {
                        if (Input.GetKeyDown(KeyCode.A))
                        {
                            StartCoroutine(Počkej2());
                            dash = true;
                        }
                    }
                }
                if (dash == true)
                {
                    transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX2, transform.position.y+Time.deltaTime*speedY2, 0);
                    StartCoroutine(CoolDown());
                }
            }

    //dash nahoru
        if (canDash == false) return;
            
            if (POCKEJ == false)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    cas = true;
                    coolDown = true;
                }
                if (coolDown == true)
                {
                    if (cas == true)
                    {
                        if (Input.GetKeyDown(KeyCode.S))
                        {
                            StartCoroutine(Počkej3());
                            dash = true;
                        }
                    }
                }
                if (dash == true)
                {
                    transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX2, transform.position.y+Time.deltaTime*speedY2, 0);
                    StartCoroutine(CoolDown());
                }
            }

    //dash dolů
        if (canDash == false) return;
            
            if (POCKEJ == false)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    cas = true;
                    coolDown = true;
                }
                if (coolDown == true)
                {
                    if (cas == true)
                    {
                        if (Input.GetKeyDown(KeyCode.D))
                        {
                            StartCoroutine(Počkej4());
                            dash = true;
                        }
                    }
                }
                if (dash == true)
                {
                    transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX2, transform.position.y+Time.deltaTime*speedY2, 0);
                    StartCoroutine(CoolDown());
                }
            }
    }
    public IEnumerator Počkej()
    {
        yield return new WaitForSeconds(0.2f);
        coolDown = false;
        cas = false;
        dash = false;
    }
    public IEnumerator Počkej2()
    {
        yield return new WaitForSeconds(0.2f);
        coolDown2 = false;
        cas2 = false;
        dash2 = false;
    }
    public IEnumerator Počkej3()
    {
        yield return new WaitForSeconds(0.2f);
        coolDown3 = false;
        cas3 = false;
        dash3 = false;
    }
    public IEnumerator Počkej4()
    {
        yield return new WaitForSeconds(0.2f);
        coolDown4 = false;
        cas4 = false;
        dash4 = false;
    }
    public IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(0.3f);
        POCKEJ = true;
        dashUI.spustSlider = true;
        yield return new WaitForSeconds(0.5f);
        dashUI.zmensise = true;
        dashUI.spustSlider = false;
        POCKEJ = false;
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
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "omítka") canDash = false;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "omítka") canDash = true;
    }
}