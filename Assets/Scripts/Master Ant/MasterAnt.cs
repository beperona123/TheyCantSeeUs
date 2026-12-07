using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(MasterAntMovement), typeof(MasterAntInput), typeof(MasterAntAudio))]
public class MasterAnt : MonoBehaviour
{
    private MasterAntInput m_Input;
    private MasterAntMovement m_Movement;
    private MasterAntAudio m_Audio;

    [SerializeField]
    private int timeToRestart;
    [SerializeField]
    private int powerUpDuration;
    [Range(1.1f,3.0f)]
    [SerializeField]
    private float speedChangeFactor;

    private int antCount;
    private bool dead;
    private Vector2 INITIALCOLSIZE;
    private Vector2 INITIALCOLOFFSET;
    private Animator animator;
    private Rigidbody2D rBody;
    private BoxCollider2D boxCollider;
  
    [SerializeField]
    private FadeController fadeControl;
    [SerializeField]
    private GameObject antFollower;

    private List<GameObject> antsToJoinCollected = new List<GameObject>();

    private GameObject lastAntToJoin;

    private void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
        m_Movement = GetComponent<MasterAntMovement>();
        m_Input = GetComponent<MasterAntInput>();
        m_Audio = GetComponent<MasterAntAudio>();
    }
    void Start()
    {

       antCount = 1;
       dead = false;
       animator = GetComponent<Animator>();
       boxCollider = GetComponent<BoxCollider2D>();
       INITIALCOLSIZE = boxCollider.size;
       INITIALCOLOFFSET = boxCollider.offset;
       rBody.mass = antCount * 3;
    }

    // Update is called once per frame
    void Update()
    {
        if (!dead)
        {
            CheckWalkingAudio();
            Animate();
        }
    }

    private void FixedUpdate()
    {
        if (!dead)
        {
            CheckToMove();
            m_Movement.PointToMouse(m_Input.MouseScreenPos);
        }
        
    }
    private bool IsWalking() => !(m_Input.MovInput.x == 0 && m_Input.MovInput.y == 0);
   

    void CheckWalkingAudio()
    {
        if (IsWalking())
        {
            m_Audio.StartWalkingClipLoop();
        }
        else 
        {

            m_Audio.StopWalkingClipLoop();
        }
    }

    void Animate()
    {
        if (IsWalking())
        {
            animator.SetBool("walking", true);
        }
        else 
        {
            animator.SetBool("walking", false);
        }
    }

    

    void CheckToMove()
    {
       
        if(IsWalking())
        {
            if(IsWalkingForward())
            {
                m_Movement.MoveForward( m_Input.MovInput);
            }
            else
            {
                m_Movement.MoveBackward( m_Input.MovInput);
            }
          
        }
      
    }

    private bool IsWalkingForward() => Vector3.Angle(this.transform.up, m_Input.MovInput) < 90;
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
        m_Audio.StopAllAudios();
        yield return new WaitForSeconds(timeToRestart);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private IEnumerator DeathByWater()
    {
        dead = true;
        animator.SetTrigger("deathWater");
        m_Audio.StopAllAudios();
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
            m_Movement.DecreaseSpeed(speedChangeFactor);
        }
        else if (col.CompareTag("Water"))
        {
            StartCoroutine(DeathByWater());
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Obstacle"))
        {
            m_Movement.NormalizeSpeed();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Pushable")
        {
            TryPushing(collision);
            StartCoroutine(m_Audio.PushLoopableClip.StartLooping());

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
            m_Audio.PushLoopableClip.StopLooping();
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
        m_Movement.IncreaseSpeed(speedChangeFactor);
        yield return new WaitForSeconds(powerUpDuration);
        m_Movement.NormalizeSpeed();
    }

  
}
