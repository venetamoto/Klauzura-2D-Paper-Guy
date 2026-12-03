using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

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
    private Rigidbody2D gravitace;

    [SerializeField] Vector3 delta;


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
        gravitace = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (Mathf.Approximately(h, 0f) && Mathf.Approximately(v, 0f))
        {
            float step = speedDrop * Time.deltaTime;
            float x = Mathf.MoveTowards(delta.x, 0f, step);
            float y = Mathf.MoveTowards(delta.y, 0f, step);
            delta = new Vector3(x, y, 0f);
        }
        else
        {
            delta = new Vector3(h * speedX * Time.deltaTime, v * speedY * Time.deltaTime, 0f);
        }

        transform.position += delta;

        if (Input.GetKeyDown(KeyCode.D))
        {
            spriteRenderer.flipX = false;
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            spriteRenderer.flipX = true;
        }

    //dash pro pravou stranu
    if (canDash == false) return;
        

        if (POCKEJ == false)
        {
            if (coolDown == true)
            {
                if (Input.GetKeyUp(KeyCode.D) || cas == true)
                {
                    if (Input.GetKeyDown(KeyCode.D))
                    {
                        dash = true;
                    }
                }
            }
            if (Input.GetKeyUp(KeyCode.D))
            {
                StartCoroutine(Počkej());
            }
            if (dash == true)
            {
                transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX2, transform.position.y+Time.deltaTime*speedY2, 0);
                StartCoroutine(CoolDown());
            }
        }

    //dash pro levou stranu
        if (POCKEJ == false)
        {
            if (coolDown2 == true)
            {
                if (Input.GetKeyUp(KeyCode.A) || cas2 == true)
                {
                    if (Input.GetKeyDown(KeyCode.A))
                    {
                        dash2 = true;
                    }
                }
            }
            if (Input.GetKeyUp(KeyCode.A))
            {
                StartCoroutine(Počkej2());
            }
            if (dash2 == true)
            {
                transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX3, transform.position.y+Time.deltaTime*speedY3, 0);
                StartCoroutine(CoolDown());
            }
        }

    //dash nahoru
        if (POCKEJ == false)
        {
            if (coolDown3 == true)
            {
                if (Input.GetKeyUp(KeyCode.W) || cas3 == true)
                {
                    if (Input.GetKeyDown(KeyCode.W))
                    {
                        dash3 = true;
                    }
                }
            }
            if (Input.GetKeyUp(KeyCode.W))
            {
                StartCoroutine(Počkej3());
            }
            if (dash3 == true)
            {
                transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX4, transform.position.y+Time.deltaTime*speedY4, 0);
                StartCoroutine(CoolDown());
            }
        }

    //dash dolů
        if (POCKEJ == false)
        {
            if (coolDown4 == true)
            {
                if (Input.GetKeyUp(KeyCode.S) || cas4 == true)
                {
                    if (Input.GetKeyDown(KeyCode.S))
                    {
                        dash4 = true;
                    }
                }
            }
            if (Input.GetKeyUp(KeyCode.S))
            {
                StartCoroutine(Počkej4());
            }
            if (dash4 == true)
            {
                transform.position = new Vector3(transform.position.x+Time.deltaTime*speedX5, transform.position.y+Time.deltaTime*speedY5, 0);
                StartCoroutine(CoolDown());
            }
        }
    }
    public IEnumerator Počkej()
    {
        cas = true;
        coolDown = true;
        yield return new WaitForSeconds(0.2f);
        coolDown = false;
        cas = false;
        dash = false;
    }
    public IEnumerator Počkej2()
    {
        cas2 = true;
        coolDown2 = true;
        yield return new WaitForSeconds(0.2f);
        coolDown2 = false;
        cas2 = false;
        dash2 = false;
    }
    public IEnumerator Počkej3()
    {
        cas3 = true;
        coolDown3 = true;
        yield return new WaitForSeconds(0.2f);
        coolDown3 = false;
        cas3 = false;
        dash3 = false;
    }
    public IEnumerator Počkej4()
    {
        cas4 = true;
        coolDown4 = true;
        yield return new WaitForSeconds(0.2f);
        coolDown4 = false;
        cas4 = false;
        dash4 = false;
    }
    public IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(0.2f);
        POCKEJ = true;
        dashUI.spustSlider = true;
        yield return new WaitForSeconds(2.0f);
        dashUI.zmensise = true;
        dashUI.spustSlider = false;
        POCKEJ = false;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "omítka")
        {
            canDash = false;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "omítka")
        {
            canDash = true;
        }
    }
}