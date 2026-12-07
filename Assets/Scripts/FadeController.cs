using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public class FadeController : MonoBehaviour
{
    private Image fader;
    private bool fading;
    private bool fadeIn;
    private bool waiting;
    private bool addingAnt;
    [SerializeField]
    private float fadeSpeed;
    [SerializeField]
    private float blackScreenTime;
    [SerializeField]
    private Ant antScript;

    void Start()
    {
        fader = GetComponent<Image>();
        fader.color = GetColorWithAlpha(fader.color, 0);
        waiting = false;
    }
    Color GetColorWithAlpha(Color color, float a)
    {
        Color finalColor = new Color(color.r, color.g, color.b, a);
        return finalColor;
    }
    // Update is called once per frame
    void Update()
    {
        TryFading();
    }

    private void TryFading()
    {
        if (fading && !waiting)
        {
            if (fadeIn )
            {
                fader.color = Color.Lerp(fader.color, GetColorWithAlpha(fader.color, 0), Time.deltaTime * fadeSpeed);
                if (fader.color.a >= 0.9)
                {
                    fader.color = GetColorWithAlpha(fader.color, 0);
                    fading = false;
                }
            }
            else
            {
                fader.color = Color.Lerp(fader.color, GetColorWithAlpha(fader.color, 1), Time.deltaTime * fadeSpeed);
                if (fader.color.a >= 0.9)
                {
                    fader.color = GetColorWithAlpha(fader.color, 1);
                    StartCoroutine(WaitToFadeIn());
                }
            }
        }
    }

    IEnumerator WaitToFadeIn()
    {
        waiting = true;
        if(addingAnt)
        {
            antScript.AddAnt();
        }
        else
        {
            antScript.DestroyLastAntAndRespawn();
        }
        yield return new WaitForSeconds(blackScreenTime);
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


}
