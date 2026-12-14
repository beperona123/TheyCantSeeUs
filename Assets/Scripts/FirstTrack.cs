using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Fades in the title screen audio on start and fades it out when Enter is pressed.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class FirstTrack : MonoBehaviour
    {
        [SerializeField] private float fadeDuration = 2.0f;

        private AudioSource audioSource;
        private float initialVolume;
        private bool isFading;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            initialVolume = audioSource.volume;
            audioSource.volume = 0f;
            audioSource.Play();

            StartCoroutine(FadeIn());
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) && !isFading)
            {
                StartCoroutine(FadeOut());
            }
        }

        private IEnumerator FadeIn()
        {
            isFading = true;

            if (fadeDuration > 0f)
            {
                float timer = 0f;
                while (timer < fadeDuration)
                {
                    timer += Time.deltaTime;
                    audioSource.volume = Mathf.Lerp(0f, initialVolume, timer / fadeDuration);
                    yield return null;
                }
            }

            audioSource.volume = initialVolume;
            isFading = false;
        }

        private IEnumerator FadeOut()
        {
            isFading = true;
            float currentVolume = audioSource.volume;

            if (fadeDuration > 0f)
            {
                float timer = 0f;
                while (timer < fadeDuration)
                {
                    timer += Time.deltaTime;
                    audioSource.volume = Mathf.Lerp(currentVolume, 0f, timer / fadeDuration);
                    yield return null;
                }
            }

            audioSource.volume = 0f;
            audioSource.Stop();
            isFading = false;
        }
    }
}
