using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Places connected player objects around the arena start ring.</summary>
    public sealed class PlayerSpawnRing : NetworkBehaviour
    {
        [SerializeField, Min(2f)] private float radius = 38f;
        [SerializeField] private float height = 1.5f;

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            NetworkManager.OnClientConnectedCallback += PlaceClient;
            foreach (ulong id in NetworkManager.ConnectedClientsIds)
                PlaceClient(id);
        }

        public override void OnNetworkDespawn()
        {
            if (NetworkManager != null)
                NetworkManager.OnClientConnectedCallback -= PlaceClient;
        }

        private void PlaceClient(ulong clientId)
        {
            if (!IsServer || !NetworkManager.ConnectedClients.TryGetValue(clientId, out NetworkClient client)
                || client.PlayerObject == null) return;

            int count = Mathf.Max(1, NetworkManager.ConnectedClientsIds.Count);
            int index = 0;
            for (int i = 0; i < NetworkManager.ConnectedClientsIds.Count; i++)
            {
                if (NetworkManager.ConnectedClientsIds[i] == clientId)
                {
                    index = i;
                    break;
                }
            }
            float angle = (index / (float)count) * Mathf.PI * 2f;
            Vector3 position = transform.position + new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
            client.PlayerObject.transform.SetPositionAndRotation(position, Quaternion.LookRotation(-position.normalized, Vector3.up));
        }
    }
}
