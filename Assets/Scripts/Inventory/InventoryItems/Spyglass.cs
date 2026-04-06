using StarterAssets;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(menuName = "Inventory/Items/Spyglass")]
    public class Spyglass : InventoryItemSO
    {
        public override void Use(GameObject player)
        {
            Debug.Log("Use method of Spyglass called");
        }
    }
}