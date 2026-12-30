using UnityEngine;

namespace LastOne
{
    /// <summary>Simple owner-only follow camera for the first playable pass.</summary>
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new(0f, 4.2f, -7.5f);
        [SerializeField, Range(1f, 30f)] private float followSharpness = 12f;
        [SerializeField, Range(1f, 30f)] private float lookSharpness = 14f;
        [SerializeField] private float lookHeight = 1.5f;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            Quaternion look = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-lookSharpness * Time.deltaTime));
        }

        public void SetTarget(Transform newTarget) => target = newTarget;
    }
}
