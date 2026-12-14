using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Follows the lead ant in LateUpdate so camera movement runs after physics updates.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        private const float CameraZOffset = -10f;

        [SerializeField] private Transform antTrans;

        private void LateUpdate()
        {
            if (antTrans == null)
            {
                return;
            }

            Vector3 targetPosition = antTrans.position;
            transform.position = new Vector3(targetPosition.x, targetPosition.y, CameraZOffset);
        }
    }
}
