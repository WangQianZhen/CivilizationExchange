using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// Smooth, tilted top-down camera. Attach to Main Camera.
    /// </summary>
    public class TopDownCameraFollow : MonoBehaviour
    {
        public Transform target;
        [Tooltip("World-space offset, producing a tilted top-down view.")]
        public Vector3 offset = new Vector3(0f, 13f, -10f);
        [Min(0.01f)] public float smoothTime = 0.12f;
        public bool lookAtTarget = true;

        private Vector3 velocity;

        public void SnapToTarget()
        {
            if(target==null)return;
            velocity=Vector3.zero;
            transform.position=target.position+offset;
            if(lookAtTarget)transform.rotation=Quaternion.LookRotation(target.position-transform.position,Vector3.up);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            transform.position = Vector3.SmoothDamp(
                transform.position,
                target.position + offset,
                ref velocity,
                smoothTime);

            if (lookAtTarget)
                transform.rotation = Quaternion.LookRotation(
                    target.position - transform.position, Vector3.up);
        }
    }
}
