using System.Collections.Generic;
using Inventory;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerUI
{
    public class InventoryUI : NetworkBehaviour
    {
        [System.Serializable]
        public class SlotUI
        {
            public Image background;
            public Image icon;
            public TextMeshProUGUI countText;
        }

        public List<SlotUI> slots = new List<SlotUI>();
        [SerializeField] private GameObject inventoryUI;
        [SerializeField] private InventoryManager inventoryManager;
        
        private Color selectedColor = new Color(0.8f, 0.8f, 0f, 0.5f);
        private Color deselectedColor = new Color(0.8f, 0.8f, 0.8f, 0.5f);

        void Start()
        {
            if (!IsOwner)
            {
                inventoryUI.SetActive(false);
                enabled = false;
                return;
            }
        }

        void Update() // TODO change this to an event based system to remove every frame updates
        {
            if (!IsOwner) return;
            
            if (inventoryManager == null) return;

            var items = inventoryManager.GetItems();

            for (int i = 0; i < slots.Count; i++)
            {
                if (i < items.Count)
                {
                    slots[i].icon.sprite = items[i].item.icon;
                    slots[i].icon.enabled = true;

                    slots[i].countText.text = items[i].count > 1 ? items[i].count.ToString() : "";
                }
                else
                {
                    slots[i].icon.enabled = false;
                    slots[i].countText.text = "";
                }
            }
            
            int currentIndex = inventoryManager.GetCurrentIndex();
            
            for (int i = 0; i < slots.Count; i++)
            {
                if (i == currentIndex)
                {
                    slots[i].background.color = selectedColor;
                }
                else
                {
                    slots[i].background.color = deselectedColor;
                }
            }
        }
    }
}