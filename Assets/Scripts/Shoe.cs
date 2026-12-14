using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Controls a stationary/patrolling shoe hazard cycle: shadow telegraph, stomp, raise, and turn.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
    [RequireComponent(typeof(PolygonCollider2D), typeof(AudioSource))]
    public class Shoe : MonoBehaviour
    {
        private const float ShadowUnformAlphaThreshold = 0.2f;
        private const float LoweredScaleThreshold = 1.1f;
        private const float TurnAngleDegrees = 180f;

        private enum ShoeStates
        {
            Waiting,
            ShadowForming,
            Lowering,
            Stomping,
            Raising,
            ShadowUnforming
        }

        [SerializeField] private float legSpeed;
        [SerializeField] private float stompSpeed;
        [SerializeField] private float shadowSpeed;
        [SerializeField] private float waitTime;
        [SerializeField] private float startTime;
        [Range(0.1f, 1.0f)]
        [SerializeField] private float maxShadowAlpha = 0.9f;
        [SerializeField] private float maxShadowScale;
        [SerializeField] private float minShadowScale;
        [SerializeField] private int stepsToTurn;
        [SerializeField] private Ant antScript;
        [SerializeField] private ShoeStates curState;

        private AudioSource audioSource;
        private PolygonCollider2D polygonCollider;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private Rigidbody2D rBody;

        private WaitForSeconds startWait;
        private WaitForSeconds cycleWait;
        private Color almostOpaqueColor;
        private int steps;
        private bool startedWait;
        private bool started;

        private void Awake()
        {
            rBody = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            polygonCollider = GetComponent<PolygonCollider2D>();
            audioSource = GetComponent<AudioSource>();

            startWait = new WaitForSeconds(startTime);
            cycleWait = new WaitForSeconds(waitTime);
        }

        private void Start()
        {
            polygonCollider.enabled = false;
            almostOpaqueColor = WithAlpha(spriteRenderer.color, maxShadowAlpha);
            SetWaitingState();
            StartCoroutine(FirstStart());
        }

        private void FixedUpdate()
        {
            if (started)
            {
                StepStateMachine();
            }
        }

        private IEnumerator FirstStart()
        {
            started = false;
            yield return startWait;
            started = true;
        }

        private void StepStateMachine()
        {
            switch (curState)
            {
                case ShoeStates.Waiting:
                    GoForward();
                    if (!startedWait)
                    {
                        StartCoroutine(WaitToStart());
                    }
                    break;
                case ShoeStates.ShadowForming:
                    FormShadow();
                    GoForward();
                    break;
                case ShoeStates.Lowering:
                    LowerShoe();
                    break;
                case ShoeStates.Raising:
                    RaiseShoe();
                    break;
                case ShoeStates.ShadowUnforming:
                    UnformShadow();
                    GoForward();
                    break;
            }
        }

        private void UnformShadow()
        {
            spriteRenderer.color = Color.Lerp(
                spriteRenderer.color,
                WithAlpha(spriteRenderer.color, 0f),
                Time.fixedDeltaTime * shadowSpeed);
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                Vector3.one * maxShadowScale,
                Time.fixedDeltaTime * shadowSpeed);

            if (spriteRenderer.color.a <= ShadowUnformAlphaThreshold)
            {
                steps++;
                SetWaitingState();
            }
        }

        private void RaiseShoe()
        {
            polygonCollider.enabled = false;
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                Vector3.one * minShadowScale,
                Time.fixedDeltaTime * stompSpeed);

            if (transform.localScale.x >= minShadowScale - 0.1f)
            {
                SetShadowUnformingState();
                animator.SetTrigger(GameConstants.AnimatorParams.Shadow);
            }
        }

        private void LowerShoe()
        {
            spriteRenderer.color = WithAlpha(spriteRenderer.color, 1f);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, Time.fixedDeltaTime * stompSpeed);

            if (transform.localScale.x <= LoweredScaleThreshold)
            {
                SetStompingState();
                animator.SetTrigger(GameConstants.AnimatorParams.Stomp);
                audioSource.Play();
                rBody.linearVelocity = Vector2.zero;
                polygonCollider.enabled = true;
            }
        }

        private void FormShadow()
        {
            spriteRenderer.color = Color.Lerp(
                spriteRenderer.color,
                almostOpaqueColor,
                Time.fixedDeltaTime * shadowSpeed);
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                Vector3.one * minShadowScale,
                Time.fixedDeltaTime * shadowSpeed);

            if (spriteRenderer.color.a >= maxShadowAlpha - 0.1f)
            {
                animator.SetTrigger(GameConstants.AnimatorParams.Lower);
                rBody.linearVelocity = Vector2.zero;
                SetLoweringState();
            }
        }

        private void GoForward()
        {
            Vector2 displacement = (Vector2)transform.up * (legSpeed * Time.fixedDeltaTime);
            rBody.MovePosition(rBody.position + displacement);
        }

        private void SetWaitingState()
        {
            curState = ShoeStates.Waiting;
            spriteRenderer.color = WithAlpha(spriteRenderer.color, 0f);
            transform.localScale = Vector3.one * maxShadowScale;
        }

        public void SetLoweringState() => curState = ShoeStates.Lowering;

        public void SetRaisingState() => curState = ShoeStates.Raising;

        public void SetStompingState() => curState = ShoeStates.Stomping;

        public void SetShadowUnformingState() => curState = ShoeStates.ShadowUnforming;

        private IEnumerator WaitToStart()
        {
            if (steps == stepsToTurn)
            {
                transform.RotateAround(transform.position, transform.forward, TurnAngleDegrees);
                steps = 0;
            }

            startedWait = true;
            yield return cycleWait;
            curState = ShoeStates.ShadowForming;
            startedWait = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (curState == ShoeStates.Stomping && other.CompareTag(GameConstants.Tags.Player))
            {
                if (antScript != null)
                {
                    antScript.LoseAnt();
                }
                else if (other.TryGetComponent<Ant>(out var ant))
                {
                    ant.LoseAnt();
                }
            }
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }
    }
}
