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
        [SerializeField] private float damageTick = 1f;

        public NetworkVariable<float> CurrentRadius = new(
            52f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private float elapsed;
        private float tick;

        public override void OnNetworkSpawn()
        {
            if (IsServer) CurrentRadius.Value = startRadius;
        }

        private void Update()
        {
            if (!IsSpawned) return;

            if (IsServer && FindFirstObjectByType<LastOneMatchManager>() is LastOneMatchManager match
                && match.Phase.Value == MatchPhase.Running)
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

            if (visualRing != null)
                visualRing.localScale = new Vector3(CurrentRadius.Value * 2f, visualRing.localScale.y, CurrentRadius.Value * 2f);
        }

        private void DamageOutsidePlayers()
        {
            foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
            {
                if (client.PlayerObject == null) continue;
                Vector3 p = client.PlayerObject.transform.position;
                if (new Vector2(p.x, p.z).magnitude > CurrentRadius.Value)
                {
                    // Placeholder penalty: eliminate after crossing the boundary.
                    // Replace with a replicated health component in the combat milestone.
                    client.PlayerObject.Despawn(true);
                }
            }
        }
    }
}
