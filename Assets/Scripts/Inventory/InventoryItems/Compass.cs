using StarterAssets;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(menuName = "Inventory/Items/Compass")]
    public class Compass : InventoryItemSO
    {
        public override void Use(GameObject player)
        {
            Debug.Log("Use method of Compass called");
        }
    }
}