using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Plays local elimination particles/audio on every connected client.</summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class EliminationEffects : NetworkBehaviour
    {
        [SerializeField] private ParticleSystem eliminationPrefab;
        [SerializeField] private AudioClip eliminationSound;
        [SerializeField, Range(0f, 1f)] private float soundVolume = 0.8f;

        public void PlayFromServer()
        {
            if (!IsServer || !IsSpawned) return;
            PlayEliminationClientRpc(transform.position);
        }

        [ClientRpc]
        private void PlayEliminationClientRpc(Vector3 position)
        {
            if (eliminationPrefab != null)
            {
                ParticleSystem effect = Instantiate(eliminationPrefab, position, Quaternion.identity);
                float lifetime = effect.main.duration + effect.main.startLifetime.constantMax;
                Destroy(effect.gameObject, Mathf.Max(1f, lifetime));
                effect.Play();
            }

            if (eliminationSound != null)
                AudioSource.PlayClipAtPoint(eliminationSound, position, soundVolume);
        }
    }
}
