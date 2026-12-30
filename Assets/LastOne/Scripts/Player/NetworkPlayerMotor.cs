using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerMotor : NetworkBehaviour
    {
        [SerializeField] private float moveSpeed = 6.5f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float turnSpeed = 14f;
        [SerializeField] private Transform cameraRoot;

        private CharacterController controller;
        private Vector3 verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public override void OnNetworkSpawn()
        {
            if (cameraRoot != null)
                cameraRoot.gameObject.SetActive(IsOwner);
        }

        private void Update()
        {
            if (!IsOwner || !IsSpawned) return;

            // Temporary keyboard/gamepad input for the first greybox.
            // Replace with Input System actions and on-screen mobile controls.
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);

            Vector3 forward = cameraRoot != null
                ? Vector3.ProjectOnPlane(cameraRoot.forward, Vector3.up).normalized
                : Vector3.forward;
            Vector3 right = cameraRoot != null
                ? Vector3.ProjectOnPlane(cameraRoot.right, Vector3.up).normalized
                : Vector3.right;

            Vector3 move = (forward * input.z + right * input.x);
            if (move.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(move.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move((move * moveSpeed + verticalVelocity) * Time.deltaTime);
        }
    }
}
