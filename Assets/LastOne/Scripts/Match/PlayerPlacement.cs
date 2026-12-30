using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Replicated final placement assigned by the authoritative match manager.</summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class PlayerPlacement : NetworkBehaviour
    {
        public NetworkVariable<int> Place = new(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    }
}
