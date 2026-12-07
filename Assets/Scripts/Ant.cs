using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Ant : MonoBehaviour
{
    private MasterAntMovement m_Movement;
    [SerializeField]
    private float maxSpeed;
    [SerializeField]
    private float backSpeed;
    [SerializeField]
    private int timeToRestart;
    [SerializeField]
    private int powerUpDuration;
    [Range(1.1f,3.0f)]
    [SerializeField]
    private float speedChangeFactor;
    private float antToMouseAngle;
    [Range(1.0f,5.0f)]
    [SerializeField]
    private float rotationSpeed;

    private int antCount;
    private bool walking;
    private bool dead;
    private bool walkAudioStarted;
    private Vector2 INITIALCOLSIZE;
    private Vector2 INITIALCOLOFFSET;
    private Animator animator;
    private Rigidbody2D rBody;
    private BoxCollider2D boxCollider;
    [SerializeField]
    private AudioClip walkAudio;
    [SerializeField]
    private AudioClip pushAudio;
    [SerializeField]
    private AudioClip eatAudio;
    private AudioSource audioS;
    [SerializeField]
    private FadeController fadeControl;
    private Vector2 inputVector;
    [SerializeField]
    private GameObject antFollower;

    private List<GameObject> antsToJoinCollected = new List<GameObject>();

    private GameObject lastAntToJoin;
    private GameObject lastPushable;

    private void Awake()
    {
        m_Movement = GetComponent<MasterAntMovement>();
    }
    void Start()
    {
       walkAudioStarted = false;
       antCount = 1;
       dead = false;
       animator = GetComponent<Animator>();
       rBody = GetComponent<Rigidbody2D>();
       audioS = GetComponent<AudioSource>();
       boxCollider = GetComponent<BoxCollider2D>();
       INITIALCOLSIZE = boxCollider.size;
       INITIALCOLOFFSET = boxCollider.offset;
       rBody.mass = antCount * 3;
    }

    // Update is called once per frame
    void Update()
    {

        HandleAudio();
        if (!dead)
        {
            CheckInputs();
            Animate();
        }
    }

    private void FixedUpdate()
    {
        if (!dead)
        {
            Move();
            Rotate();
        }
        
    }
    void CheckInputs()
    {
        inputVector.x = Input.GetAxis("Horizontal");
        inputVector.y = Input.GetAxis("Vertical");
        if (inputVector.x == 0 && inputVector.y == 0)
        {
            walking = false;
        }
        else
        {
            walking = true;
           

        }

    }

    void HandleAudio()
    {
        if (walking && !walkAudioStarted)
        {
            audioS.clip = walkAudio;
            audioS.loop = true;
            audioS.Play();
            walkAudioStarted = true;
        }
        else if (!walking)
        {

            audioS.Stop();
            walkAudioStarted = false;
        }
    }

    void Animate()
    {
        if (walking)
        {
            animator.SetBool("walking", true);
        }
        else 
        {
            animator.SetBool("walking", false);
        }
    }

    void Rotate()
    {
        Vector2 mouseInput = Input.mousePosition;
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mouseInput);
        worldMousePos = new Vector3(worldMousePos.x, worldMousePos.y, 0);
        Vector3 antToMouseDir = worldMousePos - transform.position;
        antToMouseAngle = Mathf.Atan2(antToMouseDir.y, antToMouseDir.x) * Mathf.Rad2Deg;
        Vector3 antToMouseRot = new Vector3(0,0, antToMouseAngle-90);
        Quaternion antToMouseQuat = Quaternion.Euler(antToMouseRot);
        transform.rotation = Quaternion.Slerp(transform.rotation, antToMouseQuat, Time.fixedDeltaTime * rotationSpeed);
    }
    

    void Move()
    {
       
        if(walking)
        {
            if(inputVector.y >= 0)
            {
                Vector3 curVelocity = inputVector * maxSpeed * Time.fixedDeltaTime;
                Vector3 nextPos = this.transform.position + curVelocity;
                rBody.MovePosition(nextPos);
            }
            else
            {
                Vector3 curVelocity = inputVector * backSpeed * Time.fixedDeltaTime;
                Vector3 nextPos = this.transform.position + curVelocity;
                rBody.MovePosition(nextPos);

            }
          
        }
      
    }

    public void LoseAnt()
    {
        antCount--;
        rBody.mass = antCount * 3;
        CheckDeath();

    }

    public void DestroyLastAntAndRespawn()
    {
        if(antCount > 1)
        {
            GameObject stompedAnt = this.gameObject.transform.GetChild(antCount - 1).gameObject;
            stompedAnt.transform.parent = this.transform.parent;
            stompedAnt.GetComponent<Animator>().SetTrigger("death");
            antsToJoinCollected[antsToJoinCollected.Count - 1].SetActive(true);
            antsToJoinCollected.RemoveAt(antsToJoinCollected.Count - 1);
            boxCollider.size = new Vector2(INITIALCOLSIZE.x, (INITIALCOLSIZE.y * antCount));
            boxCollider.offset = new Vector2(INITIALCOLOFFSET.x, INITIALCOLOFFSET.y + (0.5f * (antCount - 1) * INITIALCOLSIZE.y));
        }
    }
    public void AddAnt()
    {
        antCount++;
        rBody.mass = antCount * 3;
        antsToJoinCollected.Add(lastAntToJoin);
        antsToJoinCollected[antsToJoinCollected.Count - 1].SetActive(false);
        GameObject newAnt = Instantiate(antFollower, this.transform);
        newAnt.transform.localPosition = new Vector3(0, (antCount-1) * -0.4f, 0);
        boxCollider.size = new Vector2(INITIALCOLSIZE.x, (INITIALCOLSIZE.y * antCount));
        boxCollider.offset = new Vector2(INITIALCOLOFFSET.x, INITIALCOLOFFSET.y - (0.5f * (antCount-1) * INITIALCOLSIZE.y));

    }
    private void CheckDeath()
    {
        if (antCount == 0)
        {
            StartCoroutine(Death());
        }
        else
        {
            fadeControl.StartFadingToDestroy();
        }
    }

    private IEnumerator Death()
    {
        dead = true;
        animator.SetTrigger("death");
        audioS.Stop();
        yield return new WaitForSeconds(timeToRestart);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("AntToJoin"))
        {
            fadeControl.StartFadingToAdd();
            lastAntToJoin = col.gameObject;

        }
        else if(col.CompareTag("PowerUp"))
        {
            Destroy(col.gameObject);
            StartCoroutine(ApplySugarEffect());
        }
        else if (col.CompareTag("Obstacle"))
        {
            DecreaseSpeed();
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Obstacle"))
        {
            NormalizeSpeed();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Pushable")
        {
            TryPushing(collision);
        }
    }

    public void TryPushing(Collision2D collision)
    {
        animator.SetBool("pushing", true);
        if (!collision.gameObject.GetComponent<Pushable>().CanAntsPush(antCount))
        {
            collision.gameObject.GetComponent<Pushable>().Stop();
            StartCoroutine(CantPush());
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Pushable")
        {
            StopPushing(collision);
        }
    }

    public void StopPushing(Collision2D collision)
    {
            collision.gameObject.GetComponent<Pushable>().Stop();
            animator.SetBool("pushing", false);
    }


    private IEnumerator CantPush()
    {
        dead = true;
        yield return new WaitForSeconds(timeToRestart);
        dead = false;
        animator.SetBool("pushing", false);
    }


    private IEnumerator ApplySugarEffect()
    {
        maxSpeed *= speedChangeFactor;
        backSpeed *= speedChangeFactor;
        yield return new WaitForSeconds(powerUpDuration);
        maxSpeed /= speedChangeFactor;
        backSpeed /= speedChangeFactor;
    }

    private void DecreaseSpeed()
    {
        maxSpeed /= speedChangeFactor;
        backSpeed /= speedChangeFactor;
    }

    private void NormalizeSpeed()
    {
        maxSpeed *= speedChangeFactor;
        backSpeed *= speedChangeFactor;
    }

}
