using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    [RequireComponent(typeof(Collider))]
    public sealed class EliminationZone : NetworkBehaviour
    {
        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsServer) return;

            NetworkObject player = other.GetComponentInParent<NetworkObject>();
            if (player == null || !player.IsPlayerObject) return;

            // First pass: despawn eliminated players. A later milestone will add
            // spectator mode, placement tracking and reconnect-safe match records.
            LastOneMatchManager manager = FindFirstObjectByType<LastOneMatchManager>();
            if (manager != null) manager.RegisterElimination(player.OwnerClientId);
            EliminationEffects effects = player.GetComponent<EliminationEffects>();
            if (effects != null) effects.PlayFromServer();
            player.Despawn(true);
        }
    }
}
