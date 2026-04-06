using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[RequireComponent(typeof(NetworkManager))]
public class RandomPositionPlayerSpawner : MonoBehaviour
{
    [SerializeField] private SpawnMethod spawnMethod;
    private List<Vector3> spawnPositions = new List<Vector3>() { Vector3.zero };
    [SerializeField] private List<GameObject> spawnPositionObjects = new List<GameObject>() { null };

    private int roundRobinIndex = -1;
    private NetworkManager networkManager;

    private void Awake()
    {
        networkManager = GetComponent<NetworkManager>();

        // Make sure "Enable Connection Approval" is checked in NetworkManager inspector
        networkManager.ConnectionApprovalCallback += ConnectionApprovalWithRandomSpawnPos;

        // Handle host spawn after server starts
        networkManager.OnServerStarted += HandleServerStarted;

        spawnPositions = GetSpawnPositions();
    }
    
    public List<Vector3> GetSpawnPositions()
    {
        List<Vector3> positions = new List<Vector3>();
        foreach (var point in spawnPositionObjects)
        {
            positions.Add(point.transform.position);
        }
        return positions;
    }

    /// <summary>
    /// Picks the next spawn position based on the spawn method.
    /// </summary>
    public Vector3 GetNextSpawnPosition()
    {
        if (spawnPositions == null || spawnPositions.Count == 0)
            return Vector3.zero;

        switch (spawnMethod)
        {
            case SpawnMethod.Random:
                return spawnPositions[Random.Range(0, spawnPositions.Count)];

            case SpawnMethod.RoundRobin:
                roundRobinIndex = (roundRobinIndex + 1) % spawnPositions.Count;
                return spawnPositions[roundRobinIndex];

            default:
                throw new NotImplementedException();
        }
    }

    /// <summary>
    /// For joining clients — approves and sets their spawn position.
    /// </summary>
    private void ConnectionApprovalWithRandomSpawnPos(
        NetworkManager.ConnectionApprovalRequest request,
        NetworkManager.ConnectionApprovalResponse response)
    {
        response.CreatePlayerObject = true;
        response.Position = GetNextSpawnPosition();
        response.Rotation = Quaternion.identity;
        response.Approved = true;
    }

    /// <summary>
    /// Called when the server (and host) has started.
    /// </summary>
    private void HandleServerStarted()
    {
        // Only run for the host's own player
        if (networkManager.IsHost)
        {
            StartCoroutine(PlaceHostAfterSync());
        }
    }

    /// <summary>
    /// Waits a frame so NetworkTransform's initial sync doesn't overwrite the position.
    /// </summary>
    private IEnumerator PlaceHostAfterSync()
    {
        yield return null; // Wait one frame

        var playerObj = networkManager.LocalClient.PlayerObject;
        if (playerObj != null)
        {
            var pos = GetNextSpawnPosition();

            playerObj.transform.position = pos;

            // If using NetworkTransform, force immediate sync
            var nt = playerObj.GetComponent<NetworkTransform>();
            if (nt != null)
            {
                nt.Teleport(pos, playerObj.transform.rotation, playerObj.transform.localScale);
            }

            Debug.Log($"[RandomPositionPlayerSpawner] Host moved to {pos} after sync");
        }
    }
}

public enum SpawnMethod
{
    Random = 0,
    RoundRobin = 1,
}
