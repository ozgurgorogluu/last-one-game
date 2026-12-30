using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    public enum MatchPhase : byte { Waiting, Countdown, Running, Finished }

    /// <summary>Server owns match phase and player elimination state.</summary>
    public sealed class LastOneMatchManager : NetworkBehaviour
    {
        public NetworkVariable<MatchPhase> Phase =
            new(MatchPhase.Waiting, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public NetworkVariable<float> MatchClock =
            new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        [SerializeField, Min(2)] private int minimumPlayers = 2;
        [SerializeField, Min(1)] private float countdownSeconds = 5f;
        [SerializeField, Min(30)] private float matchDurationSeconds = 300f;

        private float countdown;

        public override void OnNetworkSpawn()
        {
            if (IsServer) ResetMatch();
        }

        private void Update()
        {
            if (!IsServer) return;

            switch (Phase.Value)
            {
                case MatchPhase.Waiting:
                    if (NetworkManager.ConnectedClientsIds.Count >= minimumPlayers)
                    {
                        countdown = countdownSeconds;
                        Phase.Value = MatchPhase.Countdown;
                    }
                    break;

                case MatchPhase.Countdown:
                    countdown -= Time.deltaTime;
                    if (countdown <= 0f)
                    {
                        MatchClock.Value = matchDurationSeconds;
                        Phase.Value = MatchPhase.Running;
                    }
                    break;

                case MatchPhase.Running:
                    MatchClock.Value = Mathf.Max(0f, MatchClock.Value - Time.deltaTime);
                    if (MatchClock.Value <= 0f)
                        Phase.Value = MatchPhase.Finished;
                    break;
            }
        }

        public void ResetMatch()
        {
            if (!IsServer) return;
            MatchClock.Value = 0f;
            Phase.Value = MatchPhase.Waiting;
        }

        public void FinishMatchServerRpc(ServerRpcParams rpcParams = default)
        {
            if (!IsServer || Phase.Value != MatchPhase.Running) return;
            Phase.Value = MatchPhase.Finished;
        }
    }
}
