using Interaction_system;
using Unity.Netcode;
using UnityEngine;

namespace InteractableObjects
{
    public class Chest : NetworkInteractable
    {
        [SerializeField] private NetworkObject chestNetworkObject;

        protected override void HandleInteract(ulong playerId)
        {
            Debug.Log($"Chest interacted with by player {playerId}");

            if (chestNetworkObject != null && chestNetworkObject.IsSpawned)
            {
                chestNetworkObject.Despawn();
            }
            else
            {
                Debug.LogWarning("Chest NetworkObject is missing or not spawned!");
            }
        }
    }
}