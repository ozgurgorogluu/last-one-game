using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Client-side spectator camera. Place on a scene object with a Camera.
    /// When the local player object is gone, it follows another connected player.
    /// A UI button can call CycleTarget().
    /// </summary>
    public sealed class SpectatorCameraController : MonoBehaviour
    {
        [SerializeField] private Camera spectatorCamera;
        [SerializeField, Min(1f)] private float followDistance = 7f;
        [SerializeField, Min(0.1f)] private float followHeight = 3f;
        [SerializeField, Min(0.1f)] private float followSmooth = 6f;
        [SerializeField, Min(0.1f)] private float lookSmooth = 8f;

        private readonly List<Transform> targets = new();
        private Transform currentTarget;
        private int targetIndex;
        private bool spectatorActive;
        private bool hasSeenLocalPlayer;

        private void Awake()
        {
            if (spectatorCamera == null) spectatorCamera = GetComponentInChildren<Camera>(true);
            if (spectatorCamera != null) spectatorCamera.enabled = false;
        }

        private void Update()
        {
            NetworkManager manager = NetworkManager.Singleton;
            if (manager == null || !manager.IsClient || !manager.IsListening) return;

            NetworkClient localClient;
            if (!manager.ConnectedClients.TryGetValue(manager.LocalClientId, out localClient)) return;

            if (localClient.PlayerObject != null) hasSeenLocalPlayer = true;
            bool eliminated = hasSeenLocalPlayer && localClient.PlayerObject == null;
            if (!eliminated)
            {
                spectatorActive = false;
                if (spectatorCamera != null) spectatorCamera.enabled = false;
                currentTarget = null;
                return;
            }

            if (!spectatorActive)
            {
                spectatorActive = true;
                if (spectatorCamera != null) spectatorCamera.enabled = true;
                RefreshTargets();
                SelectTarget(0);
            }

            if (currentTarget == null)
            {
                RefreshTargets();
                SelectTarget(0);
            }

            if (currentTarget == null || spectatorCamera == null) return;

            Vector3 desiredPosition = currentTarget.position -
                currentTarget.forward * followDistance + Vector3.up * followHeight;
            spectatorCamera.transform.position = Vector3.Lerp(
                spectatorCamera.transform.position, desiredPosition, followSmooth * Time.deltaTime);

            Vector3 lookPoint = currentTarget.position + Vector3.up * 1.2f;
            Quaternion desiredRotation = Quaternion.LookRotation(
                lookPoint - spectatorCamera.transform.position, Vector3.up);
            spectatorCamera.transform.rotation = Quaternion.Slerp(
                spectatorCamera.transform.rotation, desiredRotation, lookSmooth * Time.deltaTime);
        }

        public void CycleTarget()
        {
            if (!spectatorActive) return;
            RefreshTargets();
            if (targets.Count == 0)
            {
                currentTarget = null;
                return;
            }
            targetIndex = (targetIndex + 1) % targets.Count;
            SelectTarget(targetIndex);
        }

        private void RefreshTargets()
        {
            targets.Clear();
            NetworkManager manager = NetworkManager.Singleton;
            if (manager == null) return;

            foreach (NetworkClient client in manager.ConnectedClientsList)
            {
                if (client.PlayerObject == null) continue;
                if (client.ClientId == manager.LocalClientId) continue;
                targets.Add(client.PlayerObject.transform);
            }

            if (targetIndex >= targets.Count) targetIndex = 0;
        }

        private void SelectTarget(int index)
        {
            if (targets.Count == 0)
            {
                currentTarget = null;
                return;
            }
            targetIndex = Mathf.Clamp(index, 0, targets.Count - 1);
            currentTarget = targets[targetIndex];
        }
    }
}
