using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CanvasControl : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 1.0f;
    public float delayBeforeFade = 5.0f;

    private void Start()
    {
        // Certifique-se de que o CanvasGroup esteja definido
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        // Inicie o processo após o atraso especificado
        Invoke("StartFadeOut", delayBeforeFade);
    }

    private void StartFadeOut()
    {
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startAlpha = canvasGroup.alpha;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / fadeDuration);
            yield return null;
        }

        // Garanta que o alpha seja 0
        canvasGroup.alpha = 0f;

        // Desabilite o CanvasGroup (e, portanto, o painel)
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}





