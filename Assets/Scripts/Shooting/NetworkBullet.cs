using DamagableObjects;
using Unity.Netcode;
using UnityEngine;

namespace Shooting
{
    public class NetworkBullet : NetworkBehaviour
    {
        
        [SerializeField] private float lifetime = 10f;
        
        private float spawnTime;
        
        private Rigidbody rb;
        private ulong ownerClientId;
        
        [ClientRpc]
        private void HideForShooterClientRpc(ClientRpcParams rpcParams)
        {
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
        }

        public void InitializeOnServer(Vector3 direction, float speed, ulong shooterId)
        {
            if (!IsServer) return;
            
            ownerClientId = shooterId;  
            
            spawnTime = Time.time;
            rb = GetComponent<Rigidbody>();
            rb.linearVelocity = direction * speed;
            
            HideForShooterClientRpc(new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new[] { shooterId }
                }
            });
        }

        private void FixedUpdate()
        {
            if (!IsServer) return;

            if (Time.time - spawnTime >= lifetime)
            {
                GetComponent<NetworkObject>().Despawn();
            }
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (!IsServer) return;

            NetworkDamageable target = collision.gameObject.GetComponent<NetworkDamageable>();
            if (target != null)
            {
                Debug.Log("Bullet hit chest!");
                target.OnHit(1, ownerClientId); // Damage hardcoded to 1 for now

                GetComponent<NetworkObject>().Despawn();
            }
        }
    }
}