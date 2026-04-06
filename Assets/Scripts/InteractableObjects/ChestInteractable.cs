using Effects;
using Interaction_system;
using Unity.Netcode;
using UnityEngine;

namespace InteractableObjects
{
    public class ChestInteractable : NetworkInteractable
    {
        [SerializeField] private GameObject chestVisual;
        [SerializeField] private ChestEffects chestEffects;

        private NetworkVariable<bool> isOpened = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        // Set by ChestManager on the server so the chest can report its list-id back when opened
        private int managerListId = -1;

        public void SetManagerIndex(int id) => managerListId = id; // server-side

        public override void OnNetworkSpawn()
        {
            isOpened.OnValueChanged += OnOpenedChanged;
            ApplyVisual(isOpened.Value);
        }

        public override void OnNetworkDespawn()
        {
            isOpened.OnValueChanged -= OnOpenedChanged;
        }

        private void OnOpenedChanged(bool previous, bool current)
        {
            ApplyVisual(current);
        }

        private void ApplyVisual(bool opened)
        {
            if (chestVisual != null)
            {
                chestVisual.SetActive(!opened);
            }
        }
        
        [Rpc(SendTo.Server, RequireOwnership = false)]
        public void RequestOpenRpc(ulong playerId)
        {
            if (isOpened.Value) return;
            
            // Spawn particle system
            chestEffects.PlayChestOpenEffect(transform.position);

            // Apply FEEL feedbacks
            PlayChestFeedbacksForPlayer(playerId);
            
            isOpened.Value = true;

            // Tell ChestManager to update replicated list so all clients remove their markers
            if (ChestManager.Instance != null && managerListId >= 0)
                ChestManager.Instance.ServerMarkOpened(managerListId);
        }

        private void PlayChestFeedbacksForPlayer(ulong playerId)
        {
            if (IsServer)
            {
                RpcParams rpcParams = new RpcSendParams();
                
                rpcParams.Send.Target = RpcTarget.Single(playerId, RpcTargetUse.Temp);
                
                Debug.Log("Trying to invoke effects Rpc");
                
                PlayChestFeedbacksClientRpc(rpcParams);
            }
        }

        [Rpc(SendTo.SpecifiedInParams)]
        private void PlayChestFeedbacksClientRpc(RpcParams rpcSendParams = default)
        {
            var localPlayer = NetworkManager.Singleton.LocalClient?.PlayerObject;
            if (localPlayer != null && localPlayer.TryGetComponent(out ChestOpenFeedbacks feedbacks))
            {
                Debug.Log("Inside effects Rpc");
                feedbacks.PlayChestFeedbacks();
            }
        }

        protected override void HandleInteract(ulong playerId)
        {
            if (IsOwner)
            {
                Debug.Log($"Client {playerId} requested to open chest");
                RequestOpenRpc(playerId);
            }
        }
    }
}