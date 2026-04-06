using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;

namespace Shooting
{
    public class PlayerShoot : NetworkBehaviour
    {
        [FormerlySerializedAs("predictedBulletPrefab")]
        [Header("Prefabs")]
        [SerializeField] private GameObject clientBulletPrefab;
        [SerializeField] private GameObject networkBulletPrefab;
        
        [Header("Shooting")]
        [SerializeField] private Transform shotOrigin;
        [SerializeField] private float bulletSpeed = 20f;
        [SerializeField] private float fireCooldown = 0.25f;
        [SerializeField] private float maxOriginError = 0.5f;
        [SerializeField] private float maxAngleError = 8f;

        private float lastFireTime;
        private Camera playerCamera;
        
        public override void OnNetworkSpawn()
        {
            if (!IsOwner) return;

            playerCamera = Camera.main;

            if (playerCamera == null)
            {
                Debug.LogError("PlayerShoot: Main Camera not found!");
            }
        }

        private void Update()
        {
            if (!IsOwner) return;

            if (Input.GetMouseButtonDown(0))
            {
                if (shotOrigin != null)
                {
                    shotOrigin.position = playerCamera.transform.position + playerCamera.transform.forward;
                    Fire();
                }
                else
                {
                    Debug.Log("ShotOrigin is null");
                }
            }
        }

        private void Fire()
        {
            if (Time.time - lastFireTime < fireCooldown)
                return;

            lastFireTime = Time.time;

            Vector3 origin = shotOrigin.position;
            Vector3 direction = playerCamera.transform.forward;

            SpawnClientBullet(origin, direction);
            
            RequestShootServerRpc(origin, direction);
        }

        private void SpawnClientBullet(Vector3 origin, Vector3 direction)
        {
            GameObject bullet = Instantiate(clientBulletPrefab, origin, Quaternion.identity);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.linearVelocity = direction * bulletSpeed;
        }

        [ServerRpc]
        private void RequestShootServerRpc(Vector3 origin, Vector3 direction, ServerRpcParams rpcParams = default)
        {
            ulong clientId = rpcParams.Receive.SenderClientId;

            if (!ValidateShot(clientId, origin, direction))
            {
                return;
            }

            // Spawn network bullet
            GameObject bullet = Instantiate(networkBulletPrefab, origin, Quaternion.identity);
            NetworkObject networkObject = bullet.GetComponent<NetworkObject>();
            networkObject.Spawn();

            // Initialize bullet
            bullet.GetComponent<NetworkBullet>()
                .InitializeOnServer(direction, bulletSpeed, clientId);
        }

        private bool ValidateShot(ulong clientId, Vector3 origin, Vector3 direction)
        {
            NetworkObject player = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;
            if (player == null) return false;

            Transform playerTransform = player.transform;

            // Check origin
            if (Vector3.Distance(origin, playerTransform.position) > maxOriginError)
            {
                Debug.Log("Bullet shooting validation failed! Cause: position");
                return false;
            }

            // Check direction
            Vector3 flatPlayerForward = Vector3.ProjectOnPlane(
                playerTransform.forward,
                Vector3.up
            ).normalized;

            Vector3 flatShotDirection = Vector3.ProjectOnPlane(
                direction,
                Vector3.up
            ).normalized;

            float angle = Vector3.Angle(flatPlayerForward, flatShotDirection);
            if (angle > maxAngleError)
            {
                Debug.Log("Bullet shooting validation failed! Cause: direction");
                return false;
            }

            return true;
        }
    }
}