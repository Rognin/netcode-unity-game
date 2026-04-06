using Interaction_system;
using Unity.Netcode;
using UnityEngine;

namespace Inventory
{
    public class InventoryItemWorld : NetworkInteractable
    {
        [SerializeField] private InventoryItemSO item;

        protected override void HandleInteract(ulong playerId)
        {
            if (!IsServer) return; // Only let the server perform the pickup

            NetworkObject playerObj = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(playerId);

            if (playerObj != null)
            {
                var inventory = playerObj.GetComponent<InventoryManager>();
                if (inventory != null)
                {
                    // Tell the client to add item locally
                    AddItemClientRpc(playerId, item.itemId);

                    // Remove the item from the world
                    NetworkObject.Despawn();
                }
            }
        }

        [Rpc(SendTo.ClientsAndHost)]
        private void AddItemClientRpc(ulong targetClientId, string itemId)
        {
            if (NetworkManager.Singleton.LocalClientId != targetClientId) return;

            var inv = NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject().GetComponent<InventoryManager>();
            inv.AddItem(itemId);
        }
    }
}
