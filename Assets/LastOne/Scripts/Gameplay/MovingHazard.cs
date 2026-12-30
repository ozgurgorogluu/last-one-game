using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Server-driven moving obstacle with server-authoritative knockback.</summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class MovingHazard : NetworkBehaviour
    {
        [SerializeField] private Vector3 localAxis = Vector3.right;
        [SerializeField, Min(0.1f)] private float distance = 4f;
        [SerializeField, Min(0.1f)] private float cyclesPerSecond = 0.25f;
        [SerializeField, Min(0f)] private float knockbackStrength = 10f;
        [SerializeField, Min(0f)] private float upwardBoost = 3f;

        private Vector3 startPosition;
        private double serverStartTime;

        public override void OnNetworkSpawn()
        {
            startPosition = transform.localPosition;
            if (IsServer) serverStartTime = NetworkManager.ServerTime.Time;
        }

        private void Update()
        {
            if (!IsServer || !IsSpawned) return;
            float phase = (float)(NetworkManager.ServerTime.Time - serverStartTime) *
                cyclesPerSecond * Mathf.PI * 2f;
            transform.localPosition = startPosition +
                localAxis.normalized * (Mathf.Sin(phase) * distance);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!IsServer || !IsSpawned || knockbackStrength <= 0f) return;
            NetworkKnockbackReceiver receiver =
                collision.collider.GetComponentInParent<NetworkKnockbackReceiver>();
            if (receiver == null) return;

            Vector3 away = receiver.transform.position - transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = -transform.forward;
            Vector3 impulse = away.normalized * knockbackStrength + Vector3.up * upwardBoost;
            receiver.ApplyServerImpulse(impulse);
        }
    }
}
