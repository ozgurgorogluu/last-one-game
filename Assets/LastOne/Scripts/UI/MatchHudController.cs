using TMPro;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System.Text;

namespace LastOne
{
    /// <summary>
    /// Lightweight match HUD. Assign TMP labels and the elimination panel in the
    /// Inspector. The spectator button can call CycleSpectatorTarget().
    /// </summary>
    public sealed class MatchHudController : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private TMP_Text phaseLabel;
        [SerializeField] private TMP_Text timerLabel;
        [SerializeField] private TMP_Text aliveLabel;
        [SerializeField] private TMP_Text resultLabel;
        [SerializeField] private TMP_Text standingsLabel;
        [SerializeField] private GameObject waitingPanel;
        [SerializeField] private GameObject matchFinishedPanel;

        [Header("Elimination")]
        [SerializeField] private GameObject eliminatedPanel;
        [SerializeField] private TMP_Text eliminatedMessage;
        [SerializeField] private SpectatorCameraController spectatorController;

        private LastOneMatchManager match;
        private bool hasSpawnedLocalPlayer;
        private bool isEliminated;

        private void Update()
        {
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || !network.IsListening)
            {
                SetText(phaseLabel, "BAĞLANTI BEKLENİYOR");
                return;
            }

            if (match == null)
                match = FindFirstObjectByType<LastOneMatchManager>();

            if (match != null)
            {
                SetText(phaseLabel, PhaseText(match.Phase.Value));
                SetText(timerLabel, match.Phase.Value == MatchPhase.Countdown
                    ? Mathf.CeilToInt(match.CountdownClock.Value).ToString("0")
                    : FormatTime(match.MatchClock.Value));
                SetText(aliveLabel, "KALAN: " + match.AlivePlayers.Value);
                if (waitingPanel != null)
                    waitingPanel.SetActive(match.Phase.Value == MatchPhase.Waiting);
                if (matchFinishedPanel != null)
                    matchFinishedPanel.SetActive(match.Phase.Value == MatchPhase.Finished);
                UpdateResult(match, network);
                UpdateStandings(match);
            }

            if (network.IsClient && network.ConnectedClients.TryGetValue(network.LocalClientId, out NetworkClient local))
            {
                if (local.PlayerObject != null) hasSpawnedLocalPlayer = true;
                bool eliminatedNow = hasSpawnedLocalPlayer && local.PlayerObject == null;
                if (eliminatedNow != isEliminated)
                {
                    isEliminated = eliminatedNow;
                    if (eliminatedPanel != null) eliminatedPanel.SetActive(isEliminated);
                    SetText(eliminatedMessage, "ELENDİN\nMaçı izlemeye devam et.");
                }
            }
        }

        private void UpdateStandings(LastOneMatchManager manager)
        {
            if (standingsLabel == null || manager.Phase.Value != MatchPhase.Finished) return;
            StringBuilder text = new StringBuilder("MAÇ SIRALAMASI");
            List<MatchResultEntry> sortedResults = new List<MatchResultEntry>();
            foreach (MatchResultEntry entry in manager.Results)
                sortedResults.Add(entry);
            sortedResults.Sort((a, b) => a.Place.CompareTo(b.Place));

            foreach (MatchResultEntry entry in sortedResults)
                text.Append('\n').Append(entry.Place).Append(". OYUNCU ").Append(entry.ClientId);
            standingsLabel.text = text.ToString();
        }

        public void CycleSpectatorTarget()
        {
            if (spectatorController != null) spectatorController.CycleTarget();
        }

        private void UpdateResult(LastOneMatchManager manager, NetworkManager network)
        {
            if (manager.Phase.Value != MatchPhase.Finished)
            {
                SetText(resultLabel, string.Empty);
                return;
            }

            ulong winner = manager.WinnerClientId.Value;
            if (winner == ulong.MaxValue)
            {
                SetText(resultLabel, "MAÇ TAMAMLANDI");
                return;
            }

            string winnerText = winner == network.LocalClientId
                ? "🏆 KAZANDIN!\nSON HAYATTA KALAN SENSİN"
                : "🏆 KAZANAN: OYUNCU " + winner;
            SetText(resultLabel, winnerText);
        }

        private static string PhaseText(MatchPhase phase)
        {
            switch (phase)
            {
                case MatchPhase.Waiting: return "OYUNCULAR BEKLENİYOR";
                case MatchPhase.Countdown: return "MAÇ BAŞLIYOR";
                case MatchPhase.Running: return "HAYATTA KAL!";
                case MatchPhase.Finished: return "MAÇ BİTTİ";
                default: return string.Empty;
            }
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }

        private static void SetText(TMP_Text label, string value)
        {
            if (label != null) label.text = value;
        }
    }
}
