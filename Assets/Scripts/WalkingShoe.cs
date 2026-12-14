using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Controls an individual shoe belonging to a WalkingPerson hazard.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
    [RequireComponent(typeof(PolygonCollider2D), typeof(AudioSource))]
    public class WalkingShoe : MonoBehaviour
    {
        private const float ShadowPeakAlpha = 0.9f;
        private const float MaxShadowScaleMultiplier = 4f;
        private const float MinShadowScaleMultiplier = 2f;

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

        private PolygonCollider2D polygonCollider;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private Rigidbody2D rBody;
        private AudioSource audioSource;

        private Color almostOpaqueColor;
        private ShoeStates curState;
        private float shoeScale;
        private float maxShadowScale;
        private float minShadowScale;
        private float initialLegSpeed;
        private float legSpeed;
        private float shadowDuration;
        private float loweringAndRaisingDuration;
        private float waitingDuration;
        private int stepsToDestroy;
        private int steps;
        private bool walking;

        public ShoeStates CurState => curState;

        private void Awake()
        {
            rBody = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            polygonCollider = GetComponent<PolygonCollider2D>();
            audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            shoeScale = Mathf.Abs(transform.localScale.x);
            polygonCollider.enabled = false;
            polygonCollider.isTrigger = false;
            maxShadowScale = MaxShadowScaleMultiplier * shoeScale;
            minShadowScale = MinShadowScaleMultiplier * shoeScale;
            almostOpaqueColor = WithAlpha(spriteRenderer.color, ShadowPeakAlpha);
        }

        private void FixedUpdate()
        {
            if (walking)
            {
                MoveIfAirborne();
            }
        }

        public void StartWalking() => walking = true;

        public void StopWalking() => walking = false;

        public void Hide() => spriteRenderer.enabled = false;

        public void Show() => spriteRenderer.enabled = true;

        public void SetWalkingParameters(
            float legSpeedValue,
            float shadowDurationValue,
            float loweringAndRaisingDurationValue,
            float waitingDurationValue,
            int maxStepsToDestroy)
        {
            legSpeed = legSpeedValue;
            shadowDuration = shadowDurationValue;
            loweringAndRaisingDuration = loweringAndRaisingDurationValue;
            waitingDuration = waitingDurationValue;
            stepsToDestroy = maxStepsToDestroy;
            initialLegSpeed = legSpeedValue;
        }

        public void IncreaseLegSpeed() => legSpeed = initialLegSpeed * 2f;

        public void ReduceLegSpeed() => legSpeed = initialLegSpeed * 0.5f;

        public void NormalizeLegSpeed() => legSpeed = initialLegSpeed;

        private void MoveIfAirborne()
        {
            if (curState != ShoeStates.OnTheGround
                && curState != ShoeStates.Lowering
                && curState != ShoeStates.Raising
                && curState != ShoeStates.Stomping)
            {
                Vector2 displacement = (Vector2)transform.up * (legSpeed * Time.fixedDeltaTime);
                rBody.MovePosition(rBody.position + displacement);
            }
        }

        private IEnumerator RaiseShoe(float duration)
        {
            yield return InterpolateScale(Vector3.one * shoeScale, Vector3.one * minShadowScale, duration);
            SetShadowUnformingState();
        }

        private IEnumerator UnformShadow(float duration)
        {
            yield return InterpolateScaleAndColor(
                Vector3.one * minShadowScale,
                Vector3.one * maxShadowScale,
                spriteRenderer.color,
                WithAlpha(spriteRenderer.color, 0f),
                duration);
            SetWaitingState();
        }

        private IEnumerator WaitToShow(float duration, int maxSteps)
        {
            ShowShadow();
            if (steps == maxSteps)
            {
                Destroy(gameObject);
                yield break;
            }

            yield return new WaitForSeconds(duration);
            SetShadowFormingState();
        }

        private IEnumerator FormShadow(float duration)
        {
            yield return InterpolateScaleAndColor(
                Vector3.one * maxShadowScale,
                Vector3.one * minShadowScale,
                spriteRenderer.color,
                almostOpaqueColor,
                duration);
            SetLoweringState();
        }

        private IEnumerator LowerShoe(float duration)
        {
            yield return InterpolateScale(Vector3.one * minShadowScale, Vector3.one * shoeScale, duration);
            SetStompingState();
        }

        private IEnumerator InterpolateScale(Vector3 startScale, Vector3 endScale, float duration)
        {
            if (duration <= 0f)
            {
                transform.localScale = endScale;
                yield break;
            }

            float t = 0f;
            float rate = 1f / duration;
            while (t < 1f)
            {
                t = Mathf.Min(1f, t + Time.deltaTime * rate);
                transform.localScale = Vector3.Lerp(startScale, endScale, t);
                yield return null;
            }
        }

        private IEnumerator InterpolateScaleAndColor(
            Vector3 startScale,
            Vector3 endScale,
            Color startColor,
            Color endColor,
            float duration)
        {
            if (duration <= 0f)
            {
                transform.localScale = endScale;
                spriteRenderer.color = endColor;
                yield break;
            }

            float t = 0f;
            float rate = 1f / duration;
            while (t < 1f)
            {
                t = Mathf.Min(1f, t + Time.deltaTime * rate);
                spriteRenderer.color = Color.Lerp(startColor, endColor, t);
                transform.localScale = Vector3.Lerp(startScale, endScale, t);
                yield return null;
            }
        }

        // Invoked by Animation Events at the end of stomp clips (highHeel_stomp, shoe1_Stomp, sneakers_Stomp).
        public void SetOnTheGroundState()
        {
            NormalizeLegSpeed();
            polygonCollider.enabled = true;
            polygonCollider.isTrigger = false;
            curState = ShoeStates.OnTheGround;
            ShowShoe();
        }

        public void SetRaisingState()
        {
            curState = ShoeStates.Raising;
            ShowShoe();
            polygonCollider.isTrigger = false;
            polygonCollider.enabled = false;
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
            spriteRenderer.color = WithAlpha(spriteRenderer.color, 0f);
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
            spriteRenderer.color = WithAlpha(spriteRenderer.color, 1f);
            ShowShoe();
            rBody.linearVelocity = Vector2.zero;
            StartCoroutine(LowerShoe(loweringAndRaisingDuration));
        }

        public void SetStompingState()
        {
            polygonCollider.enabled = true;
            polygonCollider.isTrigger = true;
            curState = ShoeStates.Stomping;
            animator.SetTrigger(GameConstants.AnimatorParams.Stomp);
            audioSource.Play();
            rBody.linearVelocity = Vector2.zero;
            steps++;
        }

        private void ShowShadow() => animator.SetBool(GameConstants.AnimatorParams.IsShadow, true);

        private void ShowShoe() => animator.SetBool(GameConstants.AnimatorParams.IsShadow, false);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (curState == ShoeStates.Stomping
                && other.CompareTag(GameConstants.Tags.Player)
                && other.TryGetComponent<Ant>(out var ant))
            {
                ant.LoseAnt();
            }
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }
    }
}
