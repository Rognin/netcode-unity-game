using UnityEngine;

namespace Shooting
{
    public class ClientBullet : MonoBehaviour
    {
        [SerializeField] private float lifetime = 10f;

        private float spawnTime;

        private void Awake()
        {
            spawnTime = Time.time;
        }

        private void Update()
        {
            if (Time.time - spawnTime >= lifetime)
            {
                Destroy(gameObject);
            }
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            NetworkDamageable target = collision.gameObject.GetComponent<NetworkDamageable>();
            if (target != null)
            {
                Destroy(gameObject);
            }
        }
    }
}