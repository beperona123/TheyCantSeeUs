using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkingShoe : MonoBehaviour
{
   
    private float maxShadowAlpha;
    private float shoeScale;
    private float maxShadowScale;
    private float minShadowScale;
    private float initialLegSpeed;
    private int steps;
    private bool walking;

    private Color almostOpaqueColor;
    private PolygonCollider2D col;
    private SpriteRenderer spriteRend;
    private Animator animator;
    private Rigidbody2D rBody;
    private AudioSource audioS;

    private float legSpeed;
    private float shadowDuration;
    private float loweringAndRaisingDuration;
    private float waitingDuration;
    private int stepsToDestroy;

    public void StartWalking()
    {
        walking = true;
    }
    public void StopWalking()
    {
        walking = false;
    }

    public void Hide()
    {
        spriteRend.enabled = false;
    }
    public void Show()
    {
        spriteRend.enabled = true;
    }

    public void SetWalkingParamaters(float legD, float shadowD, float loweringAndRaisingD, float waitingD, int maxstepsToDestroy)
    {
        this.legSpeed = legD;
        this.shadowDuration = shadowD;
        this.loweringAndRaisingDuration = loweringAndRaisingD;
        waitingDuration = waitingD;
        stepsToDestroy = maxstepsToDestroy;
        initialLegSpeed = legD;
    }
    public enum ShoeStates
    {
        OnTheGround,
        ShadowForming,
        Lowering,
        Stomping,
        Raising,
        ShadowUnforming,
        Waiting
    }

    private ShoeStates curState;
    public ShoeStates CurState
    {
        get
        {
            return this.curState;
        }
    }

    private void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
        spriteRend = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        col = GetComponent<PolygonCollider2D>();
        audioS = GetComponent<AudioSource>();
    }
    void Start()
    {
        shoeScale = Mathf.Abs(transform.localScale.x);
        col.enabled = false;
        col.isTrigger = false;
        maxShadowScale = 4 * shoeScale;
        minShadowScale = 2 * shoeScale;
        almostOpaqueColor = GetColorWithAlpha(spriteRend.color, 0.9f);
    }

    void FixedUpdate()
    {
        if(walking)
        {
            CheckToMoveForward();
        }
        
    }
    public void IncreaseLegSpeed()
    {
        legSpeed = initialLegSpeed * 2;
    }
    public void ReduceLegSpeed()
    {
        legSpeed = initialLegSpeed * 0.5f;
    }

    public void NormalizeLegSpeed()
    {
        legSpeed = initialLegSpeed;
    }


    Color GetColorWithAlpha(Color color, float a)
    {
        Color finalColor = new Color(color.r, color.g, color.b, a);
        return finalColor;
    }
    void CheckToMoveForward()
    {
        if (curState != ShoeStates.OnTheGround && curState != ShoeStates.Lowering && curState != ShoeStates.Raising && curState != ShoeStates.Stomping)
        {
            GoForward(legSpeed);
        }
    }
    private IEnumerator RaiseShoe(float timeToComplete)
    {
        float interpolation = 0.0f;
        float rate = 1.0f/ timeToComplete;
        Vector3 startScale = Vector3.one * shoeScale;
        Vector3 endScale = Vector3.one * minShadowScale;
        while (interpolation < 1.0)
        {
            interpolation += Time.deltaTime * rate;
            transform.localScale = Vector3.Lerp(startScale, endScale, interpolation);
            yield return null;
        }
        SetShadowUnformingState();
    }
    private IEnumerator UnformShadow(float timeToComplete)
    {
        float interpolation = 0.0f;
        float rate = 1.0f / timeToComplete;
        Vector3 startScale = Vector3.one * minShadowScale;
        Vector3 endScale = Vector3.one * maxShadowScale;
        Color startColor = spriteRend.color;
        Color endColor = GetColorWithAlpha(spriteRend.color, 0);
        while (interpolation < 1.0)
        {
            interpolation += Time.deltaTime * rate;
            spriteRend.color = Color.Lerp(startColor, endColor, interpolation);
            transform.localScale = Vector3.Lerp(startScale, endScale, interpolation);
            yield return null;
        }
        SetWaitingState();
    }

    private IEnumerator WaitToShow(float timeToComplete, int stepsToDestroy)
    {
        ShowShadow();
        if (steps == stepsToDestroy)
        {
            Destroy(this.gameObject);
        }
        yield return new WaitForSeconds(timeToComplete);
        SetShadowFormingState();
    }
    private IEnumerator FormShadow(float timeToComplete)
    {
        float interpolation = 0.0f;
        float rate = 1.0f / timeToComplete;
        Vector3 startScale = Vector3.one * maxShadowScale;
        Vector3 endScale = Vector3.one * minShadowScale;
        Color startColor = spriteRend.color;
        Color endColor = almostOpaqueColor;
        while (interpolation < 1.0)
        {
            interpolation += Time.deltaTime * rate;
            spriteRend.color = Color.Lerp(startColor, endColor, interpolation);
            transform.localScale = Vector3.Lerp(startScale, endScale, interpolation);
            yield return null;
        }
        SetLoweringState();
    }
    private IEnumerator LowerShoe(float timeToComplete)
    {
       
        float interpolation = 0.0f;
        float rate = 1.0f / timeToComplete;
        Vector3 startScale = Vector3.one * minShadowScale;
        Vector3 endScale = Vector3.one * shoeScale;
        while (interpolation < 1.0)
        {
            interpolation += Time.deltaTime * rate;
            transform.localScale = Vector3.Lerp(startScale, endScale, interpolation);
            yield return null;
        }
        SetStompingState();
    }

    private void GoForward(float legSpeed)
    {
        Vector3 curVelocity = transform.up * legSpeed * Time.deltaTime;
        Vector3 nextPos = this.transform.position + curVelocity;
        rBody.MovePosition(nextPos);
    }
    public void SetOnTheGroundState()
    {
        NormalizeLegSpeed();
        col.enabled = true;
        col.isTrigger = false;
        curState = ShoeStates.OnTheGround;
        ShowShoe();
    }
    public void SetRaisingState()
    {
        curState = ShoeStates.Raising;
        ShowShoe();
        col.isTrigger = false;
        col.enabled = false;
        StartCoroutine(RaiseShoe(loweringAndRaisingDuration));

    }
    public void SetShadowUnformingState()
    {
        ShowShadow();
        curState = ShoeStates.ShadowUnforming;
        StartCoroutine(UnformShadow(shadowDuration));
    }
    public void SetWaitingState()
    {
        curState = ShoeStates.Waiting;
        spriteRend.color = GetColorWithAlpha(spriteRend.color, 0);
        StartCoroutine(WaitToShow(waitingDuration, stepsToDestroy));
    }
    public void SetShadowFormingState()
    {
        ShowShadow();
        curState = ShoeStates.ShadowForming;
        StartCoroutine(FormShadow(shadowDuration));
    }
    public void SetLoweringState()
    {
        curState = ShoeStates.Lowering;
        spriteRend.color = GetColorWithAlpha(spriteRend.color, 1);
        ShowShoe();
        rBody.velocity = Vector3.zero;
        StartCoroutine(LowerShoe(loweringAndRaisingDuration));
    }
    public void SetStompingState()
    {
        col.enabled = true;
        col.isTrigger = true;
        curState = ShoeStates.Stomping;
        animator.SetTrigger("stomp");
        audioS.Play();
        rBody.velocity = Vector3.zero;
        steps++;
    }
    private void ShowShadow()
    {
        animator.SetBool("isShadow", true);
    }

    private void ShowShoe()
    {
        animator.SetBool("isShadow", false);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {

        if (col.CompareTag("Player"))
        {      
            if (curState == ShoeStates.Stomping)
            {
                if(col.GetComponent<Ant>() != null) 
                    col.GetComponent<Ant>().LoseAnt();
                if (col.GetComponent<MasterAnt>() != null)
                    col.GetComponent<MasterAnt>().LoseAnt();
            }
        }
    }

}
