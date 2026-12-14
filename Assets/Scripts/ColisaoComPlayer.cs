using System.Collections;
using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Triggers the ending sequence when a pushable object reaches the final trigger zone.
    /// </summary>
    public class ColisaoComPlayer : MonoBehaviour
    {
        private const float EndPanelDelaySeconds = 4f;

        [SerializeField] private AudioSource clickSound;
        [SerializeField] private GameObject endOfTheWorldPanel;
        [SerializeField] private GameObject player;

        private Animator endOfTheWorldAnimator;
        private bool hasTriggered;

        private void Awake()
        {
            if (endOfTheWorldPanel != null)
            {
                endOfTheWorldAnimator = endOfTheWorldPanel.GetComponent<Animator>();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasTriggered || !other.CompareTag(GameConstants.Tags.Pushable))
            {
                return;
            }

            hasTriggered = true;

            if (clickSound != null)
            {
                clickSound.Play();
            }

            if (player != null)
            {
                player.SetActive(false);
            }

            StartCoroutine(ActivateEndOfTheWorldAfterDelay());
        }

        private IEnumerator ActivateEndOfTheWorldAfterDelay()
        {
            yield return new WaitForSeconds(EndPanelDelaySeconds);

            if (endOfTheWorldPanel != null)
            {
                endOfTheWorldPanel.SetActive(true);
            }

            if (endOfTheWorldAnimator != null)
            {
                endOfTheWorldAnimator.SetTrigger(GameConstants.AnimatorParams.FadeIn);
            }
        }
    }
}
