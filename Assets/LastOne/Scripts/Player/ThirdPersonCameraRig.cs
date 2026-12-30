using UnityEngine;

namespace LastOne
{
    /// <summary>Smoothed third-person follow camera with wall obstruction handling.</summary>
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -7.5f);
        [SerializeField, Range(1f, 30f)] private float followSharpness = 12f;
        [SerializeField, Range(1f, 30f)] private float lookSharpness = 14f;
        [SerializeField] private float lookHeight = 1.5f;
        [SerializeField, Min(.05f)] private float collisionRadius = .22f;
        [SerializeField, Min(0f)] private float collisionPadding = .12f;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float minimumDistance = 1.1f;

        private Vector3 currentVelocity;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            Vector3 desiredPosition = target.TransformPoint(offset);
            Vector3 fromTarget = desiredPosition - lookPoint;
            float desiredDistance = fromTarget.magnitude;
            Vector3 direction = desiredDistance > .001f ? fromTarget / desiredDistance : -target.forward;
            float allowedDistance = desiredDistance;

            if (Physics.SphereCast(lookPoint, collisionRadius, direction, out RaycastHit hit,
                desiredDistance, collisionMask, QueryTriggerInteraction.Ignore))
            {
                allowedDistance = Mathf.Max(minimumDistance, hit.distance - collisionPadding);
            }

            Vector3 safePosition = lookPoint + direction * Mathf.Min(desiredDistance, allowedDistance);
            float smooth = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.SmoothDamp(transform.position, safePosition,
                ref currentVelocity, Mathf.Max(.001f, 1f / followSharpness));

            Vector3 aim = lookPoint - transform.position;
            if (aim.sqrMagnitude > .001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(aim, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
                    1f - Mathf.Exp(-lookSharpness * Time.deltaTime));
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            currentVelocity = Vector3.zero;
        }
    }
}