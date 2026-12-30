using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Replicated knockback signal. The server decides the impulse; the owning
    /// player applies it through its CharacterController.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkKnockbackReceiver : NetworkBehaviour
    {
        [SerializeField, Min(0.1f)] private float recovery = 5f;
        private readonly NetworkVariable<Vector3> pendingImpulse = new(
            Vector3.zero, NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);
        private CharacterController controller;
        private Vector3 velocity;

        private void Awake() => controller = GetComponent<CharacterController>();

        public override void OnNetworkSpawn()
        {
            pendingImpulse.OnValueChanged += OnImpulseChanged;
        }

        public override void OnNetworkDespawn()
        {
            pendingImpulse.OnValueChanged -= OnImpulseChanged;
        }

        /// <summary>Call only from server-side gameplay code.</summary>
        public void ApplyServerImpulse(Vector3 impulse)
        {
            if (!IsServer || !IsSpawned) return;
            pendingImpulse.Value = impulse;
        }

        private void OnImpulseChanged(Vector3 previous, Vector3 current)
        {
            if (IsOwner) velocity += current;
        }

        private void Update()
        {
            if (!IsOwner || !IsSpawned || controller == null || !controller.enabled) return;
            if (velocity.sqrMagnitude < 0.01f)
            {
                velocity = Vector3.zero;
                return;
            }

            controller.Move(velocity * Time.deltaTime);
            velocity = Vector3.MoveTowards(velocity, Vector3.zero, recovery * Time.deltaTime);
        }
    }
}
