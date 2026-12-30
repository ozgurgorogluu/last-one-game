using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Server-authoritative platform that drops after a player steps on it,
    /// stays hidden for a cooldown, then returns for the next round.
    /// Requires NetworkObject and NetworkTransform on the platform root.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class CollapsingPlatform : NetworkBehaviour
    {
        [SerializeField, Min(0f)] private float warningDelay = 0.65f;
        [SerializeField, Min(0.1f)] private float fallDistance = 12f;
        [SerializeField, Min(0.1f)] private float fallDuration = 0.45f;
        [SerializeField, Min(0.1f)] private float respawnDelay = 4f;
        [SerializeField] private Renderer[] platformRenderers;
        [SerializeField] private Collider[] platformColliders;

        private readonly NetworkVariable<bool> isVisible = new(
            true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private Vector3 homePosition;
        private float timer;
        private float fallElapsed;
        private float fallStartY;
        private bool falling;
        private bool dropping;

        public override void OnNetworkSpawn()
        {
            homePosition = transform.position;
            isVisible.OnValueChanged += OnVisibilityChanged;
            ApplyVisibility(isVisible.Value);
        }

        public override void OnNetworkDespawn() => isVisible.OnValueChanged -= OnVisibilityChanged;

        private void OnCollisionEnter(Collision collision)
        {
            if (!IsServer || !IsSpawned || falling || !isVisible.Value) return;
            if (collision.collider.GetComponentInParent<NetworkObject>() == null) return;
            falling = true;
            dropping = false;
            timer = warningDelay;
            fallElapsed = 0f;
            fallStartY = transform.position.y;
        }

        private void Update()
        {
            if (!IsServer || !IsSpawned || !falling) return;

            if (!dropping)
            {
                timer -= Time.deltaTime;
                if (timer > 0f) return;
                dropping = true;
            }

            if (isVisible.Value)
            {
                fallElapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(fallElapsed / fallDuration);
                transform.position = new Vector3(homePosition.x,
                    Mathf.Lerp(fallStartY, fallStartY - fallDistance, progress),
                    homePosition.z);
                if (progress >= 1f)
                {
                    isVisible.Value = false;
                    timer = respawnDelay;
                }
            }
            else
            {
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    transform.position = homePosition;
                    isVisible.Value = true;
                    falling = false;
                    dropping = false;
                }
            }
        }

        private void OnVisibilityChanged(bool previous, bool current) => ApplyVisibility(current);

        private void ApplyVisibility(bool visible)
        {
            if (platformRenderers != null)
                foreach (Renderer item in platformRenderers)
                    if (item != null) item.enabled = visible;
            if (platformColliders != null)
                foreach (Collider item in platformColliders)
                    if (item != null) item.enabled = visible;
        }
    }
}
