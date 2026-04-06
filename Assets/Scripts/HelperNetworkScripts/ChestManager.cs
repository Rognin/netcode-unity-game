using System;
using System.Collections.Generic;
using HelperNetworkScripts;
using InteractableObjects;
using Unity.Netcode;
using UnityEngine;

public struct ChestEntry : INetworkSerializable, IEquatable<ChestEntry>
{
    public int Id;                 // id inside the list
    public Vector3 Position;       // world position
    public int AssignedIndex;      // which player (by index) sees the chest
    public bool IsOpened;          // is the chest opened?

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Id);
        serializer.SerializeValue(ref Position);
        serializer.SerializeValue(ref AssignedIndex);
        serializer.SerializeValue(ref IsOpened);
    }

    public bool Equals(ChestEntry other)
        => Id == other.Id && Position == other.Position && AssignedIndex == other.AssignedIndex && IsOpened == other.IsOpened;
}

public class ChestManager : NetworkBehaviour
{
    public static ChestManager Instance { get; private set; }

    [Tooltip("How many players are expected to play.")]
    public int expectedPlayerCount = 2;

    // Replicated list of all chests (position + assignment + opened state)
    public NetworkList<ChestEntry> Chests { get; private set; }

    // Server-only map from Chest -> index in Chests
    private readonly Dictionary<Chest, int> serverChestToListIndex = new();

    public NetworkVariable<int> chestsCollected;
    
    public static event Action OnFirstChestCollected;
    public static event Action<float> OnAllChestsCollected;
    public static event Action<int> SyncChestsCollectedValue;
    // The total number of chests that are children of this object
    private int totalChests;
    
    // Determines if the players need all chests to finish the game
    [SerializeField] private bool allChestsRequired;
    
    // How many chests the players need to finish the game if not all are required
    [SerializeField] private int chestsToCollect = 2;
    
    // Reference to the global timer to know the final time
    [SerializeField] private GlobalTimer timerRef;

    private void Awake()
    {
        Debug.Log("Chest manager Awake()");

        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Chests = new NetworkList<ChestEntry>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            Debug.Log("Chest manager OnNetworkSpawn()");
            BuildAssignmentsServer();
            NetworkManager.Singleton.OnClientConnectedCallback += SyncChestCollectedVarRpc;
        }
    }

    void Start()
    {
        Debug.Log("Chest manager Start()");

        // Assuming all chests are children of this manager
        totalChests = GetComponentsInChildren<Chest>().Length;
        if (allChestsRequired)
        {
            chestsToCollect = totalChests;
        }
    }
    
    private void BuildAssignmentsServer()
    {
        // Collect all pre-placed chests under this manager
        var chestComponents = new List<Chest>(GetComponentsInChildren<Chest>(true));

        // Shuffle for fairness/randomness
        for (int i = chestComponents.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (chestComponents[i], chestComponents[j]) = (chestComponents[j], chestComponents[i]);
        }

        // Round-robin assign so distribution is as equal as possible
        int idCounter = 0;
        for (int i = 0; i < chestComponents.Count; i++)
        {
            var c = chestComponents[i];
            int assigned = expectedPlayerCount > 0 ? (i % expectedPlayerCount) : 0;

            var entry = new ChestEntry
            {
                Id = idCounter,
                Position = c.transform.position,
                AssignedIndex = assigned,
                IsOpened = false,
            };

            Chests.Add(entry);
            serverChestToListIndex[c] = idCounter;

            // Let the chest know which list index it maps to (server-only)
            c.SetManagerIndex(idCounter);

            idCounter++;
        }

        foreach (var chest in Chests)
        {
            Debug.Log($"Chest at {chest.Position} (id {chest.Id}) assigned to player {chest.AssignedIndex}");
        }
    }

    /// <summary>Called by a Chest (server-side) when it gets opened to update the list.</summary>
    public void ServerMarkOpened(int chestListId)
    {
        if (!IsServer) return;

        // Find by Id in the list (Id == index here, but search is safer if future changes reorder)
        for (int i = 0; i < Chests.Count; i++)
        {
            if (Chests[i].Id == chestListId)
            {
                var e = Chests[i];
                if (!e.IsOpened)
                {
                    e.IsOpened = true;
                    Chests[i] = e; // Modify-in-place to replicate change
                    OnChestCollected();
                }
                return;
            }
        }
    }

    public void OnChestCollected()
    {
        if (!IsServer) return; // Only server tracks progress
        
        chestsCollected.Value++;

        if (chestsCollected.Value == 1)
        {
            // Fire event when first chest is collected
            Debug.Log("First chest is opened");
            OnFirstChestCollected?.Invoke();
        }

        if (chestsCollected.Value == chestsToCollect)
        {
            // Fire event when last chest is collected
            Debug.Log("All chests have been opened");
            OnAllChestsCollected?.Invoke(timerRef.timeSinceStart.Value);
        }
    }

    [Rpc(SendTo.ClientsAndHost, RequireOwnership = false)]

    private void SyncChestCollectedVarRpc(ulong clientId)
    {
        SyncChestsCollectedValue?.Invoke(chestsCollected.Value);
    }
}
