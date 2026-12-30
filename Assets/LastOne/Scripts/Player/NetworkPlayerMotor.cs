using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerMotor : NetworkBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0.1f)] private float moveSpeed = 7f;
        [SerializeField] private float gravity = -24f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.8f;
        [SerializeField, Min(1f)] private float turnSpeed = 16f;
        [SerializeField] private Transform cameraRoot;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private bool jumpQueued;

        private void Awake() => controller = GetComponent<CharacterController>();

        public override void OnNetworkSpawn()
        {
            if (cameraRoot != null) cameraRoot.gameObject.SetActive(IsOwner);
        }

        private void Update()
        {
            if (!IsOwner || !IsSpawned || !controller.enabled) return;

            Vector2 input = MobileGameInput.Move;
#if ENABLE_INPUT_SYSTEM
            if (input.sqrMagnitude < 0.01f && UnityEngine.InputSystem.Keyboard.current != null)
            {
                var keyboard = UnityEngine.InputSystem.Keyboard.current;
                input = new Vector2(
                    (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f) -
                    (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f),
                    (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f) -
                    (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f));
            }
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame) jumpQueued = true;
#else
            if (input.sqrMagnitude < 0.01f)
                input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetButtonDown("Jump")) jumpQueued = true;
#endif
            input = Vector2.ClampMagnitude(input, 1f);

            Transform basis = cameraRoot != null ? cameraRoot : transform;
            Vector3 forward = Vector3.ProjectOnPlane(basis.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(basis.right, Vector3.up).normalized;
            Vector3 move = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

            if (move.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (jumpQueued && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpQueued = false;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move((move * moveSpeed + verticalVelocity) * Time.deltaTime);
        }

        public void QueueJump()
        {
            if (IsOwner) jumpQueued = true;
        }
    }
}
