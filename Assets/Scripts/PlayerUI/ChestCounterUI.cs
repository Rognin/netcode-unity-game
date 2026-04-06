using TMPro;
using Unity.Netcode;
using UnityEngine;

namespace PlayerUI
{
    public class ChestCounterUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text counterText;

        private void Start()
        {
            Debug.Log("Chest collected counter UI Start()");
            if (ChestManager.Instance == null)
            {
                Debug.Log("Chest manager instance is null");
                return;
            }

            // Update immediately and subscribe to changes
            // Should not work as the ChestManager is not synced with the server at this point
            UpdateCounter(ChestManager.Instance.chestsCollected.Value);
            
            // Subscribe to the chestCollected network variable
            ChestManager.Instance.chestsCollected.OnValueChanged += OnChestCountChanged;
            ChestManager.SyncChestsCollectedValue += UpdateCounter;
        }

        private void OnDestroy()
        {
            if (ChestManager.Instance != null)
                ChestManager.Instance.chestsCollected.OnValueChanged -= OnChestCountChanged;
        }

        private void OnChestCountChanged(int prev, int cur)
        {
            UpdateCounter(cur);
        }

        private void UpdateCounter(int value)
        {
            counterText.text = $"Chests collected: {value}";
        }
    }
}
