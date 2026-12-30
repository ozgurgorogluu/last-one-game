using TMPro;
using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>Local cinematic winner focus and optional celebration effects.</summary>
    public sealed class WinnerPresentationController : MonoBehaviour
    {
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private TMP_Text winnerBanner;
        [SerializeField] private ParticleSystem celebrationPrefab;
        [SerializeField] private AudioClip victorySound;
        [SerializeField, Range(0f, 1f)] private float soundVolume = 0.85f;

        private LastOneMatchManager match;
        private bool presentationPlayed;

        private void Update()
        {
            if (match == null) match = FindFirstObjectByType<LastOneMatchManager>();
            if (match == null || match.Phase.Value != MatchPhase.Finished) return;

            ulong winnerId = match.WinnerClientId.Value;
            if (winnerId == ulong.MaxValue)
            {
                if (winnerBanner != null) winnerBanner.text = "MAÇ TAMAMLANDI";
                return;
            }

            NetworkManager network = NetworkManager.Singleton;
            bool localWon = network != null && network.LocalClientId == winnerId;
            if (winnerBanner != null)
                winnerBanner.text = localWon ? "ŞAMPİYON SENSİN!" : "ŞAMPİYON: OYUNCU " + winnerId;

            if (presentationPlayed || network == null || !network.IsListening) return;
            if (!network.ConnectedClients.TryGetValue(winnerId, out NetworkClient winner) ||
                winner.PlayerObject == null) return;

            if (cameraRig != null) cameraRig.SetTarget(winner.PlayerObject.transform);
            if (celebrationPrefab != null)
            {
                ParticleSystem effect = Instantiate(celebrationPrefab,
                    winner.PlayerObject.transform.position, Quaternion.identity);
                effect.transform.SetParent(winner.PlayerObject.transform, true);
                effect.Play();
            }
            if (victorySound != null)
                AudioSource.PlayClipAtPoint(victorySound, winner.PlayerObject.transform.position, soundVolume);

            presentationPlayed = true;
        }
    }
}
