using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    public float delayBeforeTransition = 7.0f;
    public float fadeDuration = 3.0f;
    private bool canTransition = false;
    private bool isFading = false;
    private Image image;

    private void Start()
    {
        image = GetComponentInChildren<Image>();
        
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
        float timer = 0f;
        Color startColor = image.color;
        Color endColor = Color.black;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;
            image.color = Color.Lerp(startColor, endColor, progress);
            yield return null;
        }

        // Certifique-se de que a cor seja completamente preta no final do fade-out.
        image.color = endColor;

        // Aguarde 3 segundos antes de mudar de cena.
        yield return new WaitForSeconds(3.0f);

        // Carregue a cena "Game".
        SceneManager.LoadScene("Game");
    }
}