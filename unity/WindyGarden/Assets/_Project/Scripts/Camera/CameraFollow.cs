using UnityEngine;

namespace WindyGarden.View
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 10f, -10f);
        [SerializeField, Min(0f)] private float smoothTime = 0.15f;

        private Vector3 followVelocity;

        private void OnEnable()
        {
            followVelocity = Vector3.zero;
        }

        private void Start()
        {
            if (target != null)
            {
                transform.position = target.position + offset;
                ApplyViewAngle();
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, desiredPosition, ref followVelocity, smoothTime);
            ApplyViewAngle();
        }

        private void ApplyViewAngle()
        {
            // Keep the view independent of the character's facing direction.
            if (offset.sqrMagnitude > 0.001f)
            {
                Vector3 viewDirection = -offset.normalized;
                Vector3 up = Mathf.Abs(Vector3.Dot(viewDirection, Vector3.up)) > 0.999f
                    ? Vector3.forward
                    : Vector3.up;
                transform.rotation = Quaternion.LookRotation(viewDirection, up);
            }
        }
    }
}
