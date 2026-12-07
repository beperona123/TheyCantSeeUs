using System.Collections;
using UnityEngine;

public class FirstTrack : MonoBehaviour
{
    public float fadeDuration = 2.0f; // Duração do fade em segundos
    private AudioSource audioSource;
    private float initialVolume;
    private bool isFading = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        initialVolume = audioSource.volume;
        audioSource.volume = 0; // Começa com o volume zero para o fade-in
        audioSource.Play();

        // Inicia o fade-in
        StartCoroutine(FadeIn());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && !isFading)
        {
            // Inicia o fade-out quando o jogador pressionar Enter
            StartCoroutine(FadeOut());
        }
    }

    private IEnumerator FadeIn()
    {
        isFading = true;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float volume = Mathf.Lerp(0f, initialVolume, timer / fadeDuration);
            audioSource.volume = volume;
            yield return null;
        }

        audioSource.volume = initialVolume;
        isFading = false;
    }

    private IEnumerator FadeOut()
    {
        isFading = true;
        float timer = 0f;
        float currentVolume = audioSource.volume;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float volume = Mathf.Lerp(currentVolume, 0f, timer / fadeDuration);
            audioSource.volume = volume;
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
        isFading = false;
    }
}