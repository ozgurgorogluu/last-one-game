using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Attach to the scene's NetworkManager object.</summary>
    [RequireComponent(typeof(NetworkManager))]
    public sealed class LastOneNetworkBootstrap : MonoBehaviour
    {
        private NetworkManager networkManager;

        private void Awake()
        {
            networkManager = GetComponent<NetworkManager>();
        }

        public void StartHost()
        {
            if (!networkManager.IsListening)
                networkManager.StartHost();
        }

        public void StartClient()
        {
            if (!networkManager.IsListening)
                networkManager.StartClient();
        }

        public void StartDedicatedServer()
        {
            if (!networkManager.IsListening)
                networkManager.StartServer();
        }
    }
}
