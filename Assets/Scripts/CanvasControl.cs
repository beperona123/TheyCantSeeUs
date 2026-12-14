using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Fades out an introductory CanvasGroup overlay after an initial delay.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class CanvasControl : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float fadeDuration = 1.0f;
        [SerializeField] private float delayBeforeFade = 5.0f;

        private void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }
        }

        private void Start()
        {
            StartCoroutine(FadeOutAfterDelay());
        }

        private IEnumerator FadeOutAfterDelay()
        {
            yield return new WaitForSeconds(delayBeforeFade);

            float startAlpha = canvasGroup.alpha;
            if (fadeDuration > 0f)
            {
                float timer = 0f;
                while (timer < fadeDuration)
                {
                    timer += Time.deltaTime;
                    canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / fadeDuration);
                    yield return null;
                }
            }

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
