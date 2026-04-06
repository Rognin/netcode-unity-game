using Shooting;
using Effects;
using HelperNetworkScripts;
using Unity.Netcode;
using UnityEngine;

namespace DamagableObjects
{
    public class ChestDamageable : NetworkDamageable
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
            
            Debug.Log("Chest health: " + currentHealth);
            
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
            Chest chest = GetComponent<Chest>(); 
            Debug.Log($"Client {playerId} requested to open chest");
            chest.OpenChestServer(playerId);
        }
    }
}