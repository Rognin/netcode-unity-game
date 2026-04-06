using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Inventory
{
    
    [System.Serializable]
    public class InventorySlot
    {
        public InventoryItemSO item;
        public int count;

        public InventorySlot(InventoryItemSO item)
        {
            this.item = item;
            count = 1;
        }
    }
    
    public class InventoryManager : NetworkBehaviour
    {
        public List<InventorySlot> items = new List<InventorySlot>();
        private int heldIndex = 0; // Number of currently selected inventory slot

        public void AddItem(string itemId)
        {
            if (!IsOwner) return;
            
            // Increment item count or add a new slot if needed
            var item = InventoryItemDatabase.Instance.GetItem(itemId);

            var slot = items.Find(s => s.item.itemId == itemId);
            if (slot != null)
            {
                slot.count++;
            }
            else
            {
                items.Add(new InventorySlot(item));
            }
            // Update currently held item if nothing was previously held
            if (items.Count == 1)
                heldIndex = 0;

            Debug.Log($"Picked up {itemId}. Count = {GetItemCount(itemId)}");
        }

        public void RemoveItem(string itemId)
        {
            if (!IsOwner) return;
            
            var slot = items.Find(s => s.item.itemId == itemId);
            if (slot != null)
            {
                slot.count--;
                if (slot.count <= 0)
                    items.Remove(slot);
            }
            
            // Adjust index if needed
            if (heldIndex >= items.Count)
                heldIndex = Mathf.Max(0, items.Count - 1);
        }
        
        public void UseHeldItem()
        {
            if (!IsOwner || items.Count == 0) return;

            var slot = items[heldIndex];
            if (slot != null && slot.count > 0)
            {
                Debug.Log($"Using {slot.item.displayName}");
                slot.item.Use(gameObject);
                RemoveItem(slot.item.itemId);
            }
        }
        
        public void NextItem()
        {
            if (items.Count == 0) return;
            heldIndex = (heldIndex + 1) % items.Count;
            Debug.Log($"Now holding {items[heldIndex].item.displayName}");
        }

        public void PreviousItem()
        {
            if (items.Count == 0) return;
            heldIndex = (heldIndex - 1 + items.Count) % items.Count;
            Debug.Log($"Now holding {items[heldIndex].item.displayName}");
        }
        
        public List<InventorySlot> GetItems() => items;

        public int GetItemCount(string itemId)
        {
            var slot = items.Find(s => s.item.itemId == itemId);
            return slot?.count ?? 0;
        }
        
        public InventoryItemSO GetHeldItem()
        {
            if (items.Count == 0) return null;
            return items[heldIndex].item;
        }
        
        public int GetHeldCount()
        {
            if (items.Count == 0) return 0;
            return items[heldIndex].count;
        }
        
        public int GetCurrentIndex()
        {
            return heldIndex;
        }
        
        void Update()
        {
            if (!IsOwner) return;

            
            // TODO: move to a separate input handler
            if (Input.GetMouseButtonDown(1)) // Right click
                UseHeldItem();

            // Cycle on mouse wheel
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f) // scroll up
                PreviousItem();
            else if (scroll < 0f) // scroll down
                NextItem();
        }
    }
}
