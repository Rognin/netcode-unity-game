using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class MapMarkerManager : NetworkBehaviour
{
    [Header("Map UI")] public RectTransform mapPanel; // The map image
    public GameObject markerPrefab; // Prefab for the markers

    [Header("Scaling")] public float worldToMapScale = 1f; // Unity world units → map units

    private PlayerIndexState indexState;
    private int playerIndex = -1;

    // chestId -> marker instance
    private readonly Dictionary<int, GameObject> _markers = new Dictionary<int, GameObject>();

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        indexState = GetComponent<PlayerIndexState>();
        if (indexState == null)
        {
            Debug.LogError("PlayerIndexState missing on player.");
            return;
        }

        // If index already assigned, use it; otherwise wait for assignment
        if (indexState.PlayerIndex.Value >= 0)
        {
            playerIndex = indexState.PlayerIndex.Value;
            HookChestManager();
            RefreshAllMarkers();
        }

        indexState.PlayerIndex.OnValueChanged += OnPlayerIndexChanged;
    }

    public override void OnNetworkDespawn()
    {
        if (indexState != null)
            indexState.PlayerIndex.OnValueChanged -= OnPlayerIndexChanged;

        UnhookChestManager();
        ClearAllMarkers();
    }

    private void OnPlayerIndexChanged(int prev, int curr)
    {
        playerIndex = curr;
        HookChestManager();
        RefreshAllMarkers();
    }

    private void HookChestManager()
    {
        if (ChestManager.Instance == null) return;

        // Subscribe to list changes
        ChestManager.Instance.Chests.OnListChanged -= OnChestListChanged;
        ChestManager.Instance.Chests.OnListChanged += OnChestListChanged;
    }

    private void UnhookChestManager()
    {
        if (ChestManager.Instance == null) return;
        ChestManager.Instance.Chests.OnListChanged -= OnChestListChanged;
    }

    private void OnChestListChanged(NetworkListEvent<ChestEntry> change)
    {
        switch (change.Type)
        {
            case NetworkListEvent<ChestEntry>.EventType.Add:
            case NetworkListEvent<ChestEntry>.EventType.Value:
                TryEnsureMarker(change.Value);
                break;

            case NetworkListEvent<ChestEntry>.EventType.Remove:
                RemoveMarker(change.Value.Id);
                break;

            case NetworkListEvent<ChestEntry>.EventType.Clear:
                ClearAllMarkers();
                break;

            default:
                RefreshAllMarkers();
                break;
        }
    }

    private void RefreshAllMarkers()
    {
        if (playerIndex < 0 || ChestManager.Instance == null) return;

        var seen = new HashSet<int>();
        foreach (var entry in ChestManager.Instance.Chests)
        {
            TryEnsureMarker(entry);
            if (entry.AssignedIndex == playerIndex && !entry.IsOpened)
                seen.Add(entry.Id);
        }

        var toRemove = new List<int>();
        foreach (var kvp in _markers)
            if (!seen.Contains(kvp.Key))
                toRemove.Add(kvp.Key);

        foreach (var id in toRemove)
            RemoveMarker(id);
    }

    private void TryEnsureMarker(ChestEntry entry)
    {
        if (playerIndex < 0) return;

        bool shouldShow = entry.AssignedIndex == playerIndex && !entry.IsOpened;
        if (shouldShow)
        {
            if (_markers.ContainsKey(entry.Id)) return;

            var go = Instantiate(markerPrefab, mapPanel);
            var rt = go.GetComponent<RectTransform>();
            rt.localPosition = WorldToMap(entry.Position);
            _markers[entry.Id] = go;
        }
        else
        {
            RemoveMarker(entry.Id);
        }
    }

    private void RemoveMarker(int id)
    {
        if (_markers.TryGetValue(id, out var go) && go != null)
            Destroy(go);
        _markers.Remove(id);
    }

    private void ClearAllMarkers()
    {
        foreach (var kvp in _markers)
            if (kvp.Value != null)
                Destroy(kvp.Value);
        _markers.Clear();
    }

    private Vector3 WorldToMap(Vector3 worldPos)
    {
        // Simple scaling from world units to map local units
        // Map pivot is already set at world (0,0), so 0,0 in localPosition = pivot
        return new Vector3(worldPos.x * worldToMapScale, worldPos.z * worldToMapScale, 0f);
    }
}