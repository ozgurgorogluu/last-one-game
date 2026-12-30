using Unity.Netcode;
using UnityEngine;
using Unity.Collections;
using System;

namespace LastOne
{
    public struct MatchResultEntry : INetworkSerializable, IEquatable<MatchResultEntry>
    {
        public ulong ClientId;
        public int Place;

        public MatchResultEntry(ulong clientId, int place)
        {
            ClientId = clientId;
            Place = place;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref Place);
        }

        public bool Equals(MatchResultEntry other) => ClientId == other.ClientId && Place == other.Place;
    }
    public enum MatchPhase : byte { Waiting, Countdown, Running, Finished }

    /// <summary>Server-authoritative match lifecycle and last-player-standing check.</summary>
    public sealed class LastOneMatchManager : NetworkBehaviour
    {
        public NetworkVariable<MatchPhase> Phase = new(
            MatchPhase.Waiting, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> MatchClock = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<float> CountdownClock = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<int> AlivePlayers = new(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        public NetworkVariable<ulong> WinnerClientId = new(
            ulong.MaxValue, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        [SerializeField, Min(2)] private int minimumPlayers = 2;
        [SerializeField, Min(1)] private float countdownSeconds = 5f;
        [SerializeField, Min(30)] private float matchDurationSeconds = 300f;

        public NetworkList<MatchResultEntry> Results = new();

        private float countdown;
        private int nextEliminationPlace;
        private int startingPlayerCount;

        public override void OnNetworkSpawn()
        {
            if (IsServer) ResetMatch();
        }

        private void Update()
        {
            if (!IsServer || NetworkManager == null) return;
            switch (Phase.Value)
            {
                case MatchPhase.Waiting:
                    AlivePlayers.Value = NetworkManager.ConnectedClientsIds.Count;
                    if (AlivePlayers.Value >= minimumPlayers)
                    {
                        countdown = countdownSeconds;
                        CountdownClock.Value = countdown;
                        Phase.Value = MatchPhase.Countdown;
                    }
                    break;
                case MatchPhase.Countdown:
                    countdown -= Time.deltaTime;
                    CountdownClock.Value = Mathf.Max(0f, countdown);
                    if (NetworkManager.ConnectedClientsIds.Count < minimumPlayers)
                    {
                        CountdownClock.Value = 0f;
                        Phase.Value = MatchPhase.Waiting;
                        break;
                    }
                    if (countdown <= 0f)
                    {
                        startingPlayerCount = NetworkManager.ConnectedClientsIds.Count;
                        nextEliminationPlace = 0;
                        MatchClock.Value = matchDurationSeconds;
                        Phase.Value = MatchPhase.Running;
                    }
                    break;
                case MatchPhase.Running:
                    MatchClock.Value = Mathf.Max(0f, MatchClock.Value - Time.deltaTime);
                    CheckLastPlayer();
                    if (MatchClock.Value <= 0f) FinishWithLastSurvivor();
                    break;
            }
        }

        public void RegisterElimination(ulong clientId)
        {
            if (!IsServer || Phase.Value != MatchPhase.Running) return;
            NetworkClient client;
            if (!NetworkManager.ConnectedClients.TryGetValue(clientId, out client)) return;
            if (client.PlayerObject == null) return;

            PlayerPlacement placement = client.PlayerObject.GetComponent<PlayerPlacement>();
            if (placement != null && placement.Place.Value == 0)
            {
                int place = Mathf.Max(2, startingPlayerCount - nextEliminationPlace);
                placement.Place.Value = place;
                Results.Add(new MatchResultEntry(clientId, place));
            }
            nextEliminationPlace++;
        }

        private void CheckLastPlayer()
        {
            ulong lastId = ulong.MaxValue;
            int alive = 0;
            foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
            {
                if (client.PlayerObject == null) continue;
                alive++;
                lastId = client.ClientId;
            }
            AlivePlayers.Value = alive;
            if (alive <= 1 && startingPlayerCount >= minimumPlayers)
            {
                WinnerClientId.Value = alive == 1 ? lastId : ulong.MaxValue;
                if (alive == 1 && NetworkManager.ConnectedClients.TryGetValue(lastId, out NetworkClient winner))
                {
                    PlayerPlacement placement = winner.PlayerObject != null
                        ? winner.PlayerObject.GetComponent<PlayerPlacement>() : null;
                    if (placement != null)
                    {
                        placement.Place.Value = 1;
                        bool alreadyRecorded = false;
                        foreach (MatchResultEntry entry in Results)
                            if (entry.ClientId == lastId) alreadyRecorded = true;
                        if (!alreadyRecorded) Results.Add(new MatchResultEntry(lastId, 1));
                    }
                }
                Phase.Value = MatchPhase.Finished;
            }
        }

        private void FinishWithLastSurvivor()
        {
            ulong lastId = ulong.MaxValue;
            int alive = 0;
            foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
            {
                if (client.PlayerObject == null) continue;
                alive++;
                lastId = client.ClientId;
            }

            WinnerClientId.Value = alive == 1 ? lastId : ulong.MaxValue;
            if (alive == 1 && NetworkManager.ConnectedClients.TryGetValue(lastId, out NetworkClient winner))
            {
                PlayerPlacement placement = winner.PlayerObject != null
                    ? winner.PlayerObject.GetComponent<PlayerPlacement>() : null;
                if (placement != null)
                {
                    placement.Place.Value = 1;
                    bool recorded = false;
                    foreach (MatchResultEntry entry in Results)
                        if (entry.ClientId == lastId) recorded = true;
                    if (!recorded) Results.Add(new MatchResultEntry(lastId, 1));
                }
            }
            Phase.Value = MatchPhase.Finished;
        }

        public void ResetMatch()
        {
            if (!IsServer) return;
            MatchClock.Value = 0f;
            CountdownClock.Value = 0f;
            nextEliminationPlace = 0;
            startingPlayerCount = 0;
            Results.Clear();
            AlivePlayers.Value = NetworkManager != null ? NetworkManager.ConnectedClientsIds.Count : 0;
            WinnerClientId.Value = ulong.MaxValue;
            Phase.Value = MatchPhase.Waiting;
        }
    }
}
