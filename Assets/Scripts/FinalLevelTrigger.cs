using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Transitions to the final scene when the player reaches the level exit trigger.
    /// </summary>
    public class FinalLevelTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(GameConstants.Tags.Player))
            {
                SceneManager.LoadScene(GameConstants.Scenes.FinalScene);
            }
        }
    }
}
