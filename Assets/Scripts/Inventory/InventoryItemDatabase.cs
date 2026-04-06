using System.Collections.Generic;
using UnityEngine;

namespace Inventory
{
    public class InventoryItemDatabase : MonoBehaviour
    {
        public static InventoryItemDatabase Instance;
        public List<InventoryItemSO> items;
        private Dictionary<string, InventoryItemSO> itemDict = new();

        void Awake()
        {
            Instance = this;
            foreach (var item in items)
            {
                itemDict[item.itemId] = item;
            }
        }

        public InventoryItemSO GetItem(string id)
        {
            return itemDict.GetValueOrDefault(id);
        }
    }
}