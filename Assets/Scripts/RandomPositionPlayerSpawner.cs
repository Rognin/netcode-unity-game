using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(NetworkManager))]
public class RandomPositionPlayerSpawner : MonoBehaviour
{
    [SerializeField] private SpawnMethod m_SpawnMethod;
    [SerializeField] private List<Vector3> m_SpawnPositions = new List<Vector3>() { Vector3.zero };

    private int m_RoundRobinIndex = -1;
    private NetworkManager m_NetworkManager;

    private void Awake()
    {
        m_NetworkManager = GetComponent<NetworkManager>();

        // Make sure "Enable Connection Approval" is checked in NetworkManager inspector
        m_NetworkManager.ConnectionApprovalCallback += ConnectionApprovalWithRandomSpawnPos;

        // Handle host spawn after server starts
        m_NetworkManager.OnServerStarted += HandleServerStarted;
    }

    /// <summary>
    /// Picks the next spawn position based on the spawn method.
    /// </summary>
    public Vector3 GetNextSpawnPosition()
    {
        if (m_SpawnPositions == null || m_SpawnPositions.Count == 0)
            return Vector3.zero;

        switch (m_SpawnMethod)
        {
            case SpawnMethod.Random:
                return m_SpawnPositions[Random.Range(0, m_SpawnPositions.Count)];

            case SpawnMethod.RoundRobin:
                m_RoundRobinIndex = (m_RoundRobinIndex + 1) % m_SpawnPositions.Count;
                return m_SpawnPositions[m_RoundRobinIndex];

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
        if (m_NetworkManager.IsHost)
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

        var playerObj = m_NetworkManager.LocalClient.PlayerObject;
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
