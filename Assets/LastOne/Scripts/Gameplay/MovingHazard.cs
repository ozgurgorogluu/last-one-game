using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Server-driven hazard motion. Add NetworkObject + NetworkTransform.</summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class MovingHazard : NetworkBehaviour
    {
        [SerializeField] private Vector3 localAxis = Vector3.right;
        [SerializeField, Min(0.1f)] private float distance = 4f;
        [SerializeField, Min(0.1f)] private float cyclesPerSecond = 0.25f;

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
            float phase = (float)(NetworkManager.ServerTime.Time - serverStartTime) * cyclesPerSecond * Mathf.PI * 2f;
            transform.localPosition = startPosition + localAxis.normalized * (Mathf.Sin(phase) * distance);
        }
    }
}
