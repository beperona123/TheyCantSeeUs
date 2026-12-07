using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeInLogo : MonoBehaviour
{
    public float fadeDuration = 1.0f; // Duração de fade em segundos
    private Image image;
    private Color startColor;
    private Color endColor;

    private void Start()
    {
        image = GetComponent<Image>();
        startColor = image.color;
        endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        StartCoroutine(AnimateFade());
    }

    private IEnumerator AnimateFade()
    {
        while (true)
        {
            // Fade In
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float progress = timer / fadeDuration;
                image.color = Color.Lerp(startColor, endColor, progress);
                yield return null;
            }

            // Aguarda por um curto período
            yield return new WaitForSeconds(1.0f);

            // Fade Out
            timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float progress = timer / fadeDuration;
                image.color = Color.Lerp(endColor, startColor, progress);
                yield return null;
            }

            // Aguarda por um curto período antes de repetir
            yield return new WaitForSeconds(1.0f);
        }
    }
}