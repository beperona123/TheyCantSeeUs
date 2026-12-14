using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Mirrors the lead ant's animation state onto each follower ant in the colony.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AntFollower : MonoBehaviour
    {
        private Animator animator;
        private Animator masterAntAnim;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (transform.parent != null)
            {
                masterAntAnim = transform.parent.GetComponent<Animator>();
            }
        }

        private void Update()
        {
            if (masterAntAnim == null)
            {
                return;
            }

            int currentStateHash = masterAntAnim.GetCurrentAnimatorStateInfo(0).shortNameHash;
            if (currentStateHash == GameConstants.AnimatorStates.AntPushing)
            {
                animator.SetBool(GameConstants.AnimatorParams.Pushing, true);
            }
            else if (currentStateHash == GameConstants.AnimatorStates.AntIdle)
            {
                animator.SetBool(GameConstants.AnimatorParams.Pushing, false);
                animator.SetBool(GameConstants.AnimatorParams.Walking, false);
            }
            else if (currentStateHash == GameConstants.AnimatorStates.AntWalk)
            {
                animator.SetBool(GameConstants.AnimatorParams.Pushing, false);
                animator.SetBool(GameConstants.AnimatorParams.Walking, true);
            }
        }
    }
}
