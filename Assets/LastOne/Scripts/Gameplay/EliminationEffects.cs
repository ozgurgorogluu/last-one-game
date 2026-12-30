using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Plays the configured elimination effect locally on every connected client.</summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class EliminationEffects : NetworkBehaviour
    {
        [SerializeField] private GameObject eliminationEffectPrefab;

        public void PlayFromServer()
        {
            if (!IsServer || !IsSpawned) return;
            PlayEliminationClientRpc(transform.position);
        }

        [ClientRpc]
        private void PlayEliminationClientRpc(Vector3 position)
        {
            if (eliminationEffectPrefab == null) return;

            GameObject effect = Instantiate(eliminationEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 5f);
        }
    }
}
