using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    public sealed class OwnerCameraBinder : NetworkBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private ThirdPersonCameraRig rig;

        public override void OnNetworkSpawn()
        {
            if (playerCamera != null) playerCamera.gameObject.SetActive(IsOwner);
            if (IsOwner && rig != null)
                rig.SetTarget(transform);
        }
    }
}
