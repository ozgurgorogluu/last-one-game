using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Server-authoritative shrinking circular boundary.</summary>
    public sealed class ShrinkingSafeZone : NetworkBehaviour
    {
        [SerializeField] private Transform visualRing;
        [SerializeField, Min(1f)] private float startRadius = 52f;
        [SerializeField, Min(1f)] private float endRadius = 8f;
        [SerializeField, Min(10f)] private float shrinkDuration = 210f;
        [SerializeField, Min(0f)] private float damagePerSecond = 12f;
        [SerializeField, Min(0.1f)] private float damageTick = 1f;

        public NetworkVariable<float> CurrentRadius = new(
            52f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private LastOneMatchManager matchManager;
        private float elapsed;
        private float tick;
        private bool wasRunning;

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                matchManager = FindFirstObjectByType<LastOneMatchManager>();
                ResetZone();
            }
        }

        private void Update()
        {
            if (!IsSpawned) return;

            if (IsServer)
            {
                bool running = matchManager != null && matchManager.Phase.Value == MatchPhase.Running;
                if (running && !wasRunning)
                {
                    elapsed = 0f;
                    tick = 0f;
                    CurrentRadius.Value = startRadius;
                }
                else if (!running && wasRunning)
                {
                    tick = 0f;
                }

                wasRunning = running;
                if (running)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / shrinkDuration);
                    CurrentRadius.Value = Mathf.Lerp(startRadius, endRadius, t);
                    tick += Time.deltaTime;
                    if (tick >= damageTick)
                    {
                        tick = 0f;
                        DamageOutsidePlayers();
                    }
                }
            }

            if (visualRing != null)
            {
                Vector3 scale = visualRing.localScale;
                visualRing.localScale = new Vector3(CurrentRadius.Value * 2f, scale.y,
                    CurrentRadius.Value * 2f);
            }
        }

        private void ResetZone()
        {
            elapsed = 0f;
            tick = 0f;
            wasRunning = false;
            CurrentRadius.Value = startRadius;
        }

        private void DamageOutsidePlayers()
        {
            if (damagePerSecond <= 0f || NetworkManager == null) return;

            foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
            {
                if (client.PlayerObject == null) continue;
                Vector3 p = client.PlayerObject.transform.position;
                if (new Vector2(p.x, p.z).magnitude > CurrentRadius.Value)
                    client.PlayerObject.Despawn(true);
            }
        }
    }
}
