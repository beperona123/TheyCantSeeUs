using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Pulses a UI Image alpha smoothly in a loop (e.g., "Press Start" prompt).
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class FadeInLogo : MonoBehaviour
    {
        private const float HoldDurationSeconds = 1.0f;

        [SerializeField] private float fadeDuration = 1.0f;

        private Image image;
        private Color startColor;
        private Color endColor;
        private WaitForSeconds holdWait;

        private void Awake()
        {
            image = GetComponent<Image>();
            holdWait = new WaitForSeconds(HoldDurationSeconds);
        }

        private void Start()
        {
            startColor = image.color;
            endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
            StartCoroutine(AnimateFadeLoop());
        }

        private IEnumerator AnimateFadeLoop()
        {
            while (true)
            {
                yield return LerpImageColor(startColor, endColor);
                yield return holdWait;
                yield return LerpImageColor(endColor, startColor);
                yield return holdWait;
            }
        }

        private IEnumerator LerpImageColor(Color from, Color to)
        {
            if (fadeDuration <= 0f)
            {
                image.color = to;
                yield break;
            }

            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                image.color = Color.Lerp(from, to, timer / fadeDuration);
                yield return null;
            }

            image.color = to;
        }
    }
}
