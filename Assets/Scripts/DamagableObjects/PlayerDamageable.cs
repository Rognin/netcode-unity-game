using HelperNetworkScripts;
using Shooting;
using StarterAssets;
using Unity.Netcode;
using UnityEngine;

namespace DamagableObjects
{
    public class PlayerDamageable : NetworkDamageable
    {

        void Awake()
        {
            currentHealth = startingHealth;
        }
        protected override void HandleHit(int damage, ulong playerId)
        {
            if (!IsServer)
            {
                return;
            }
            
            Debug.Log("Don't shoot other players!");
            
            ApplyVerticalBoostClientRpc(
                new ClientRpcParams
                {
                    Send = new ClientRpcSendParams
                    {
                        TargetClientIds = new[] { OwnerClientId }
                    }
                }
            );
        }
        
        [ClientRpc]
        private void ApplyVerticalBoostClientRpc(ClientRpcParams rpcParams = default)
        {
            Debug.Log($"[ClientRpc] ApplyVerticalBoost on client {NetworkManager.Singleton.LocalClientId}, IsOwner={IsOwner}");

            var controller = GetComponent<FirstPersonController>();
            Debug.Log($"Controller found: {controller != null}");

            if (controller != null)
            {
                controller.AddVerticalBoost(4f);
            }
        }

        protected override void HandleDeath(ulong playerId)
        {
            
        }
    }
}