using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Returns to the Start scene when the ending sequence finishes.
    /// </summary>
    public class BackToStart : MonoBehaviour
    {
        // Invoked by an Animation Event at the end of Assets/Animations/End.anim.
        public void GoBackToStart()
        {
            SceneManager.LoadScene(GameConstants.Scenes.Start);
        }
    }
}
