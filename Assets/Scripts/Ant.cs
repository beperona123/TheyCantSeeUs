using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Controls the lead ant's movement, mouse-aim rotation, colony growth,
    /// hazard damage, and pushable interactions.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(Rigidbody2D), typeof(AudioSource))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class Ant : MonoBehaviour
    {
        private const float MassPerAnt = 3f;
        private const float FollowerSpacingY = -0.4f;
        private const float SpriteForwardAngleOffset = 90f;

        [SerializeField] private float maxSpeed;
        [SerializeField] private float backSpeed;
        [SerializeField] private int timeToRestart;
        [SerializeField] private int powerUpDuration;
        [Range(1.1f, 3.0f)]
        [SerializeField] private float speedChangeFactor = 1.5f;
        [Range(1.0f, 5.0f)]
        [SerializeField] private float rotationSpeed = 2f;

        [SerializeField] private AudioClip walkAudio;
        [SerializeField] private AudioClip pushAudio;
        [SerializeField] private AudioClip eatAudio;
        [SerializeField] private FadeController fadeControl;
        [SerializeField] private GameObject antFollower;

        private readonly List<GameObject> antsToJoinCollected = new List<GameObject>();

        private Animator animator;
        private Rigidbody2D rBody;
        private BoxCollider2D boxCollider;
        private AudioSource audioSource;
        private Camera mainCamera;

        private Vector2 initialColliderSize;
        private Vector2 initialColliderOffset;
        private Vector2 inputVector;
        private Vector3 cachedMouseScreenPosition;

        private WaitForSeconds restartWait;
        private WaitForSeconds powerUpWait;

        private GameObject lastAntToJoin;
        private int antCount;
        private bool walking;
        private bool dead;
        private bool walkAudioStarted;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            rBody = GetComponent<Rigidbody2D>();
            audioSource = GetComponent<AudioSource>();
            boxCollider = GetComponent<BoxCollider2D>();
            mainCamera = Camera.main;
        }

        private void Start()
        {
            walkAudioStarted = false;
            antCount = 1;
            dead = false;
            initialColliderSize = boxCollider.size;
            initialColliderOffset = boxCollider.offset;
            rBody.mass = antCount * MassPerAnt;

            restartWait = new WaitForSeconds(timeToRestart);
            powerUpWait = new WaitForSeconds(powerUpDuration);
        }

        private void Update()
        {
            HandleAudio();

            if (!dead)
            {
                ReadInputs();
                UpdateAnimations();
            }
        }

        private void FixedUpdate()
        {
            if (!dead)
            {
                Move();
                RotateTowardsMouse();
            }
        }

        private void ReadInputs()
        {
            inputVector.x = Input.GetAxis("Horizontal");
            inputVector.y = Input.GetAxis("Vertical");
            walking = !Mathf.Approximately(inputVector.x, 0f) || !Mathf.Approximately(inputVector.y, 0f);
            cachedMouseScreenPosition = Input.mousePosition;
        }

        private void HandleAudio()
        {
            if (walking && !walkAudioStarted)
            {
                audioSource.clip = walkAudio;
                audioSource.loop = true;
                audioSource.Play();
                walkAudioStarted = true;
            }
            else if (!walking && walkAudioStarted)
            {
                audioSource.Stop();
                walkAudioStarted = false;
            }
        }

        private void UpdateAnimations()
        {
            animator.SetBool(GameConstants.AnimatorParams.Walking, walking);
        }

        private void RotateTowardsMouse()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null)
                {
                    return;
                }
            }

            Vector3 worldMousePos = mainCamera.ScreenToWorldPoint(cachedMouseScreenPosition);
            worldMousePos.z = 0f;

            Vector3 antToMouseDir = worldMousePos - transform.position;
            float targetAngle = Mathf.Atan2(antToMouseDir.y, antToMouseDir.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle - SpriteForwardAngleOffset);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * rotationSpeed);
        }

        private void Move()
        {
            if (!walking)
            {
                return;
            }

            float speed = inputVector.y >= 0f ? maxSpeed : backSpeed;
            Vector2 nextPosition = rBody.position + inputVector * (speed * Time.fixedDeltaTime);
            rBody.MovePosition(nextPosition);
        }

        public void LoseAnt()
        {
            if (dead)
            {
                return;
            }

            antCount = Mathf.Max(0, antCount - 1);
            rBody.mass = Mathf.Max(1, antCount) * MassPerAnt;
            CheckDeath();
        }

        public void DestroyLastAntAndRespawn()
        {
            if (antCount < 1 || transform.childCount == 0)
            {
                return;
            }

            // Detach the trailing follower so its death animation plays in world space.
            int childIndex = Mathf.Min(antCount, transform.childCount - 1);
            Transform stompedAnt = transform.GetChild(childIndex);
            stompedAnt.SetParent(transform.parent, true);

            if (stompedAnt.TryGetComponent<Animator>(out var followerAnimator))
            {
                followerAnimator.SetTrigger(GameConstants.AnimatorParams.Death);
            }

            if (antsToJoinCollected.Count > 0)
            {
                int lastIndex = antsToJoinCollected.Count - 1;
                if (antsToJoinCollected[lastIndex] != null)
                {
                    antsToJoinCollected[lastIndex].SetActive(true);
                }

                antsToJoinCollected.RemoveAt(lastIndex);
            }

            UpdateColonyCollider();
        }

        public void AddAnt()
        {
            if (antFollower == null)
            {
                return;
            }

            antCount++;
            rBody.mass = antCount * MassPerAnt;

            if (lastAntToJoin != null)
            {
                antsToJoinCollected.Add(lastAntToJoin);
                lastAntToJoin.SetActive(false);
                lastAntToJoin = null;
            }

            GameObject newAnt = Instantiate(antFollower, transform);
            newAnt.transform.localPosition = new Vector3(0f, (antCount - 1) * FollowerSpacingY, 0f);
            UpdateColonyCollider();
        }

        private void UpdateColonyCollider()
        {
            // Expand the lead collider vertically to cover the trailing follower line.
            boxCollider.size = new Vector2(initialColliderSize.x, initialColliderSize.y * antCount);
            boxCollider.offset = new Vector2(
                initialColliderOffset.x,
                initialColliderOffset.y - (0.5f * (antCount - 1) * initialColliderSize.y));
        }

        private void CheckDeath()
        {
            if (antCount == 0)
            {
                StartCoroutine(Death());
            }
            else if (fadeControl != null)
            {
                fadeControl.StartFadingToDestroy();
            }
        }

        private IEnumerator Death()
        {
            dead = true;
            animator.SetTrigger(GameConstants.AnimatorParams.Death);
            audioSource.Stop();
            walkAudioStarted = false;
            yield return restartWait;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag(GameConstants.Tags.AntToJoin))
            {
                lastAntToJoin = col.gameObject;
                if (fadeControl != null)
                {
                    fadeControl.StartFadingToAdd();
                }
            }
            else if (col.CompareTag(GameConstants.Tags.PowerUp))
            {
                Destroy(col.gameObject);
                StartCoroutine(ApplySugarEffect());
            }
            else if (col.CompareTag(GameConstants.Tags.Obstacle))
            {
                DecreaseSpeed();
            }
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag(GameConstants.Tags.Obstacle))
            {
                NormalizeSpeed();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag(GameConstants.Tags.Pushable))
            {
                TryPushing(collision);
            }
        }

        public void TryPushing(Collision2D collision)
        {
            if (!collision.gameObject.TryGetComponent<Pushable>(out var pushable))
            {
                return;
            }

            animator.SetBool(GameConstants.AnimatorParams.Pushing, true);
            if (!pushable.CanAntsPush(antCount))
            {
                pushable.Stop();
                StartCoroutine(CantPush());
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag(GameConstants.Tags.Pushable))
            {
                StopPushing(collision);
            }
        }

        public void StopPushing(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<Pushable>(out var pushable))
            {
                pushable.Stop();
            }

            animator.SetBool(GameConstants.AnimatorParams.Pushing, false);
        }

        private IEnumerator CantPush()
        {
            dead = true;
            yield return restartWait;
            dead = false;
            animator.SetBool(GameConstants.AnimatorParams.Pushing, false);
        }

        private IEnumerator ApplySugarEffect()
        {
            maxSpeed *= speedChangeFactor;
            backSpeed *= speedChangeFactor;
            yield return powerUpWait;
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
}
