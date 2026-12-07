using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Shoe : MonoBehaviour
{
    private AudioSource audioS;
    [SerializeField]
    private float legSpeed;
    [SerializeField]
    private float stompSpeed;
    [SerializeField]
    private float shadowSpeed;
    [SerializeField]
    private float waitTime;
    [SerializeField]
    private float startTime;
    [Range(0.1f,1.0f)]
    [SerializeField]
    private float maxShadowAlpha;
    [SerializeField]
    private float maxShadowScale;
    [SerializeField]
    private float minShadowScale;
    [SerializeField]
    private int stepsToTurn;

    private int steps;

    private bool startedWait;
    private bool started;

    private Color almostOpaqueColor;

    private PolygonCollider2D col;
    private SpriteRenderer spriteRend;
    private Animator animator;
    private Rigidbody2D rBody;
    [SerializeField]
    private Ant antScript;
    private enum ShoeStates
    {
        Waiting,
        ShadowForming,
        Lowering,
        Stomping,
        Raising,
        ShadowUnforming
    }
    [SerializeField]
    private ShoeStates curState;
    void Start()
    {
        StartCoroutine(FirstStart());

        rBody = GetComponent<Rigidbody2D>();
        spriteRend = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        col = GetComponent<PolygonCollider2D>();
        audioS = GetComponent<AudioSource>();
        col.enabled = false;
        almostOpaqueColor = GetColorWithAlpha(spriteRend.color, maxShadowAlpha);
        SetWaitingState();
    }

    void FixedUpdate()
    {
        if(started)
        {
            Stomp();
        }
    }

     IEnumerator FirstStart()
    {
        started = false;
        yield return new WaitForSeconds(startTime);
        started = true;
    }
    Color GetColorWithAlpha(Color color, float a)
    {
        Color finalColor = new Color(color.r, color.g, color.b, a);
        return finalColor;
    }
    void Stomp()
    {
        if( curState == ShoeStates.Waiting)
        {
            GoForward();
            if(!startedWait)
            { 
                StartCoroutine(WaitToStart());
            }
        }
        else if(curState == ShoeStates.ShadowForming)
        {
            FormShadow();
            GoForward();
        }
        else if (curState == ShoeStates.Lowering)
        {
            LowerShoe();
        }
        else if (curState == ShoeStates.Raising)
        {
            RaiseShoe();
        }
        else if (curState == ShoeStates.ShadowUnforming)
        {
            UnformShadow();
            GoForward();
        }

    }

    private void UnformShadow()
    {
        spriteRend.color = Color.Lerp(spriteRend.color, GetColorWithAlpha(spriteRend.color, 0), Time.fixedDeltaTime * shadowSpeed);
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * maxShadowScale, Time.fixedDeltaTime * shadowSpeed);

       

        if (spriteRend.color.a <= 0.2f)
        {
            steps++;
            SetWaitingState();
        }
    }

    private void RaiseShoe()
    {
        col.enabled = false;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * minShadowScale, Time.fixedDeltaTime * stompSpeed);

        if (transform.localScale.x >= 1 * minShadowScale - 0.1f)
        {
            SetShadowUnformingState();
            animator.SetTrigger("shadow");
        }
    }

    private void LowerShoe()
    {
        spriteRend.color = GetColorWithAlpha(spriteRend.color, 1);
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, Time.fixedDeltaTime * stompSpeed);

        if (transform.localScale.x <= 1.1f)
        {
            SetStompingState();
            animator.SetTrigger("stomp");
            audioS.Play();
            rBody.velocity = Vector3.zero;
            col.enabled = true;

        }
    }

    private void FormShadow()
    {
        spriteRend.color = Color.Lerp(spriteRend.color, almostOpaqueColor, Time.fixedDeltaTime * shadowSpeed);
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * minShadowScale, Time.fixedDeltaTime * shadowSpeed);

        if (spriteRend.color.a >= maxShadowAlpha - 0.1f)
        {
            animator.SetTrigger("lower");
            rBody.velocity = Vector3.zero;
            SetLoweringState();
        }
    }

    private void GoForward()
    {
        Vector3 curVelocity = transform.up * legSpeed * Time.fixedDeltaTime;
        Vector3 nextPos = this.transform.position + curVelocity;
        rBody.MovePosition(nextPos);
    }

    void SetWaitingState()
    {
        curState = ShoeStates.Waiting;
        spriteRend.color = GetColorWithAlpha(spriteRend.color, 0);
        transform.localScale = Vector3.one * maxShadowScale;
    }
    public void SetLoweringState()
    {
        curState = ShoeStates.Lowering;
    }

    public void SetRaisingState()
    {
        curState = ShoeStates.Raising;
    }

    public void SetStompingState()
    {
        curState = ShoeStates.Stomping;
    }

    public void SetShadowUnformingState()
    {
        curState = ShoeStates.ShadowUnforming;
    }

    IEnumerator WaitToStart()
    {
        if (steps == stepsToTurn)
        {
            transform.RotateAround(transform.position, transform.forward, 180f);
            steps = 0;
        }
        startedWait = true;
        yield return new WaitForSeconds(waitTime);
        curState = ShoeStates.ShadowForming;
        startedWait = false;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        
        if (col.CompareTag("Player"))
        {
            if (curState == ShoeStates.Stomping)
            {
                
                antScript.LoseAnt();
            }
        }
    }

}
