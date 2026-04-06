using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerIndexManager : NetworkBehaviour
{
    public static PlayerIndexManager Instance { get; private set; }

    // Maps clientId → playerIndex
    private readonly Dictionary<ulong, int> playerIndexes = new Dictionary<ulong, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public int GetOrAssignIndex(ulong clientId)
    {
        if (playerIndexes.TryGetValue(clientId, out int idx))
            return idx;

        int next = playerIndexes.Count;
        playerIndexes[clientId] = next;
        return next;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        // Ensure already-connected clients have indexes (covers host & reconnects)
        foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
            GetOrAssignIndex(clientId);

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!IsServer) return;
        GetOrAssignIndex(clientId);
    }
}