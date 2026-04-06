using UnityEngine;

namespace Inventory
{
    public abstract class InventoryItemSO : ScriptableObject
    {
        public string itemId;
        public string displayName;
        public Sprite icon;
        public string description;

        public abstract void Use(GameObject player);
    }
}