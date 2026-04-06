using Unity.Netcode;
using UnityEngine;

public class PlayerIndexState : NetworkBehaviour
{
    public NetworkVariable<int> PlayerIndex = new NetworkVariable<int>(
        -1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            PlayerIndexManager mgr = PlayerIndexManager.Instance;
            int idx = mgr != null ? mgr.GetOrAssignIndex(OwnerClientId) : -1;
            PlayerIndex.Value = idx;
        }
    }
}