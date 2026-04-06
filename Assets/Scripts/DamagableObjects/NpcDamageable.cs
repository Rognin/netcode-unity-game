using HelperNetworkScripts;
using Shooting;
using UnityEngine;

namespace DamagableObjects
{
    public class NpcDamageable : NetworkDamageable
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
            
            currentHealth -= damage;
            
            Debug.Log("Npc health: " + currentHealth);
            
            if (currentHealth <= 0)
            {
                HandleDeath(playerId);
            }
        }

        protected override void HandleDeath(ulong playerId)
        {
            if (!IsServer)
            {
                return;
            }
            
            gameObject.SetActive(false);
        }
    }
}