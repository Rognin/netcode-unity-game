using StarterAssets;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(menuName = "Inventory/Items/BottleOfRum")]
    public class BottleOfRum : InventoryItemSO
    {
        public float jumpForce = 20f;
        public override void Use(GameObject player)
        {
            FirstPersonController controller = player.GetComponent<FirstPersonController>();
            if (controller != null)
            {
                Debug.Log("Jump with the Rrrrrrum!");
                controller.AddVerticalBoost(jumpForce);
            }
        }
    }
}