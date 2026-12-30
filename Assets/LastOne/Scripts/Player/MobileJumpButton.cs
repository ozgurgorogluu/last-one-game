using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LastOne
{
    /// <summary>Attach to the on-screen jump button; forwards input only to the local player's motor.</summary>
    public sealed class MobileJumpButton : MonoBehaviour, IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening) return;
            foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
            {
                if (client.ClientId != NetworkManager.Singleton.LocalClientId || client.PlayerObject == null) continue;
                NetworkPlayerMotor motor = client.PlayerObject.GetComponent<NetworkPlayerMotor>();
                if (motor != null) motor.QueueJump();
                return;
            }
        }
    }
}