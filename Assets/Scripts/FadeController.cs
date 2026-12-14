using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Handles full-screen fade transitions when adding or losing a colony ant.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class FadeController : MonoBehaviour
    {
        private const float FadeOutThreshold = 0.95f;
        private const float FadeInThreshold = 0.05f;

        [SerializeField] private float fadeSpeed;
        [SerializeField] private float blackScreenTime;
        [SerializeField] private Ant antScript;

        private Image fader;
        private WaitForSeconds blackScreenWait;
        private bool fading;
        private bool fadeIn;
        private bool waiting;
        private bool addingAnt;

        private void Awake()
        {
            fader = GetComponent<Image>();
            blackScreenWait = new WaitForSeconds(blackScreenTime);
        }

        private void Start()
        {
            fader.color = WithAlpha(fader.color, 0f);
            waiting = false;
        }

        private void Update()
        {
            TryFading();
        }

        private void TryFading()
        {
            if (!fading || waiting)
            {
                return;
            }

            if (fadeIn)
            {
                fader.color = Color.Lerp(fader.color, WithAlpha(fader.color, 0f), Time.deltaTime * fadeSpeed);
                if (fader.color.a <= FadeInThreshold)
                {
                    fader.color = WithAlpha(fader.color, 0f);
                    fading = false;
                }
            }
            else
            {
                fader.color = Color.Lerp(fader.color, WithAlpha(fader.color, 1f), Time.deltaTime * fadeSpeed);
                if (fader.color.a >= FadeOutThreshold)
                {
                    fader.color = WithAlpha(fader.color, 1f);
                    StartCoroutine(WaitToFadeIn());
                }
            }
        }

        private IEnumerator WaitToFadeIn()
        {
            waiting = true;

            if (antScript != null)
            {
                if (addingAnt)
                {
                    antScript.AddAnt();
                }
                else
                {
                    antScript.DestroyLastAntAndRespawn();
                }
            }

            yield return blackScreenWait;
            fadeIn = true;
            waiting = false;
        }

        public void StartFadingToAdd()
        {
            fading = true;
            fadeIn = false;
            addingAnt = true;
        }

        public void StartFadingToDestroy()
        {
            fading = true;
            fadeIn = false;
            addingAnt = false;
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }
    }
}
