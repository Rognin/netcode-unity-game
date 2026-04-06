using System.Collections.Generic;
using UnityEngine;

namespace Effects
{
    public class ParticlePool : MonoBehaviour
    {
        [SerializeField] private GameObject particlePrefab;
        [SerializeField] private int initialSize = 10;
        
        private Queue<ParticleSystem> pool = new Queue<ParticleSystem>();
        
        public static ParticlePool Instance { get; private set; }

        private void Awake()
        {
            
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            for (int i = 0; i < initialSize; i++)
            {
                CreateNewParticle();
            }
        }

        // In case the pool is out of Particles
        private ParticleSystem CreateNewParticle()
        {
            GameObject obj = Instantiate(particlePrefab, transform);
            obj.SetActive(false);
            var ps = obj.GetComponent<ParticleSystem>();
            pool.Enqueue(ps);
            return ps;
        }

        public ParticleSystem GetParticle(Vector3 position, Quaternion rotation)
        {
            
            // In case the pool is out of particles
            
            if (pool.Count == 0)
            {
                CreateNewParticle();
            }

            var ps = pool.Dequeue();
            ps.gameObject.SetActive(true);
            ps.transform.SetPositionAndRotation(position, Quaternion.LookRotation(Vector3.up));

            ps.Play();

            // The effect doesn't loop so we move it back to the pool a bit later to let it play out
            StartCoroutine(ReturnToPoolAfter(ps, ps.main.duration + 3));

            return ps;
        }

        private System.Collections.IEnumerator ReturnToPoolAfter(ParticleSystem ps, float delay)
        {
            yield return new WaitForSeconds(delay);

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.gameObject.SetActive(false);
            pool.Enqueue(ps);
        }
    }
}
