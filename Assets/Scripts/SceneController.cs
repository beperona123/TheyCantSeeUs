using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Waits for the title intro to finish, then fades to black and loads the Game scene on Enter.
    /// </summary>
    public class SceneController : MonoBehaviour
    {
        private const float PostFadeLoadDelaySeconds = 3.0f;

        [SerializeField] private float delayBeforeTransition = 7.0f;
        [SerializeField] private float fadeDuration = 3.0f;

        private Image image;
        private bool canTransition;
        private bool isFading;

        private void Awake()
        {
            image = GetComponentInChildren<Image>();
        }

        private void Start()
        {
            StartCoroutine(EnableTransition());
        }

        private IEnumerator EnableTransition()
        {
            yield return new WaitForSeconds(delayBeforeTransition);
            canTransition = true;
        }

        private void Update()
        {
            if (canTransition && Input.GetKeyDown(KeyCode.Return) && !isFading)
            {
                StartCoroutine(FadeOutAndLoadScene());
            }
        }

        private IEnumerator FadeOutAndLoadScene()
        {
            isFading = true;

            if (image != null)
            {
                Color startColor = image.color;
                Color endColor = Color.black;

                if (fadeDuration > 0f)
                {
                    float timer = 0f;
                    while (timer < fadeDuration)
                    {
                        timer += Time.deltaTime;
                        image.color = Color.Lerp(startColor, endColor, timer / fadeDuration);
                        yield return null;
                    }
                }

                image.color = endColor;
            }

            yield return new WaitForSeconds(PostFadeLoadDelaySeconds);
            SceneManager.LoadScene(GameConstants.Scenes.Game);
        }
    }
}
