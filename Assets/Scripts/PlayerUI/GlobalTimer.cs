using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;

public class GlobalTimer : NetworkBehaviour
{
    private float startTime;
    private bool isRunning;

    public NetworkVariable<float> timeSinceStart = new NetworkVariable<float>(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public static event Action OnTimerEnded;

    void OnEnable()
    {
        ChestManager.OnFirstChestCollected += StartTimer;
        ChestManager.OnAllChestsCollected += EndTimer;
    }

    void OnDisable()
    {
        ChestManager.OnFirstChestCollected -= StartTimer;
        ChestManager.OnAllChestsCollected -= EndTimer;
    }

    void Update()
    {
        if (!IsServer || !isRunning) return;

        float timePassed = Time.time - startTime;
        timeSinceStart.Value = timePassed;
    }

    private void StartTimer()
    {
        if (!IsServer || isRunning) return;
        startTime = Time.time;
        isRunning = true;
    }
    
    private void EndTimer(float _)
    {
        if (!IsServer || !isRunning) return;
        isRunning = false;
        EndTimerNotificationRpc();
    }
    
    [Rpc(SendTo.ClientsAndHost, RequireOwnership = false)]
    private void EndTimerNotificationRpc()
    {
        OnTimerEnded?.Invoke();
    }
}