using Interaction_system;
using Unity.Netcode;
using UnityEngine;

namespace Effects
{
    public class ChestEffects : NetworkBehaviour
    {
        private ParticlePool pool;

        public override void OnNetworkSpawn()
        {
            pool = ParticlePool.Instance;
        }
        
        public void PlayChestOpenEffect(Vector3 position)
        {
            if (IsServer)
            {
                // Only the clients see the VFX
                PlayEffectClientRpc(position);
            }
        }

        [Rpc(SendTo.ClientsAndHost)]
        private void PlayEffectClientRpc(Vector3 position)
        {
            SpawnEffect(position);
        }

        private void SpawnEffect(Vector3 position)
        {
            if (pool != null)
            {
                pool.GetParticle(position, Quaternion.identity);
            }
        }
    }
}