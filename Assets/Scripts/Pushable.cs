using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Locks a heavy object as Kinematic until enough ants push it together.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Pushable : MonoBehaviour
    {
        [SerializeField] private int antsToPush;

        private Rigidbody2D rBody;

        private void Awake()
        {
            rBody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            LockBody();
        }

        public bool CanAntsPush(int numberOfAnts)
        {
            if (numberOfAnts < antsToPush)
            {
                return false;
            }

            rBody.bodyType = RigidbodyType2D.Dynamic;
            return true;
        }

        public void Stop()
        {
            rBody.linearVelocity = Vector2.zero;
            rBody.angularVelocity = 0f;
            LockBody();
        }

        private void LockBody()
        {
            // Full kinematic contacts ensure collision callbacks still fire while locked.
            rBody.bodyType = RigidbodyType2D.Kinematic;
            rBody.useFullKinematicContacts = true;
        }
    }
}
