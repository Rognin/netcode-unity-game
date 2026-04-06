using Unity.Netcode;
using UnityEngine;

namespace Shooting
{
    public abstract class NetworkDamageable : NetworkBehaviour, IDamageable
    {
        
        protected int currentHealth;
        [SerializeField] protected int startingHealth;
        
        public void OnHit(int damage, ulong playerId)
        {
            if (IsServer)
            {
                // If we're the server (host), run it directly
                HandleHit(damage, playerId);
            }
            else if (IsClient)
            {
                // If we're a client, request the server to run it
                RequestHitRpc(damage, playerId);
            }
        }

        public void OnDeath(ulong playerId)
        {
            if (IsServer)
            {
                // If we're the server (host), run it directly
                HandleDeath(playerId);
            }
            else if (IsClient)
            {
                // If we're a client, request the server to run it
                RequestDeathRpc(playerId);
            }
        }
        
        [Rpc(SendTo.Server, RequireOwnership = false)]
        private void RequestHitRpc(int damage, ulong playerId)
        {
            HandleHit(damage, playerId);
        }
        
        [Rpc(SendTo.Server, RequireOwnership = false)]
        private void RequestDeathRpc(ulong playerId)
        {
            HandleDeath(playerId);
        }

        protected abstract void HandleHit(int damage, ulong playerId);
        
        protected abstract void HandleDeath(ulong playerId);
    }
}