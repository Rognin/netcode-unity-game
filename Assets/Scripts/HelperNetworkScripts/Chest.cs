using Effects;
using Unity.Netcode;
using UnityEngine;

namespace HelperNetworkScripts
{
    public class Chest : NetworkBehaviour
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
            OpenChestServer(playerId);
        }
        
        public void OpenChestServer(ulong playerId)
        {
            if (isOpened.Value) return;

            isOpened.Value = true;

            chestEffects.PlayChestOpenEffect(transform.position);

            PlayChestFeedbacksForPlayer(playerId); // Optional visual RPC to shooter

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
    }
}