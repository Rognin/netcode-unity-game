using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Playables;

namespace WinCutscene
{
    public class PlayerWinCutsceneController : NetworkBehaviour
    {
        [Header("Refs (assign in prefab)")]
        [SerializeField] private PlayableDirector winDirector;           // WinCutsceneDirector
        [SerializeField] private Cinemachine.CinemachineVirtualCamera cutsceneVcam;
        [SerializeField] private Cinemachine.CinemachineVirtualCamera playerVcam; // regular vcam (optional)
        [SerializeField] private GameObject uiWinOverlay;                // UI_WinOverlay root
        [SerializeField] private TMP_Text youWinText;                    // Text_YouWin
        [SerializeField] private TMP_Text finalTimeText;                 // Text_FinalTime

        [Header("Movement/Control")]
        [SerializeField] private Behaviour[] scriptsToDisableDuringCutscene; // e.g. movement, look, input components

        [Header("Additional things to enable / disable")] 
        [SerializeField] private GameObject uiToDisable;

        [SerializeField] private GameObject playerRenderer;

        private bool isPlaying;

        private void Awake()
        {
            if (uiWinOverlay) uiWinOverlay.SetActive(false);
        }

        public override void OnNetworkSpawn()
        {
            ChestManager.OnAllChestsCollected += StartWinCutsceneClientRpc;
        }
        
        public override void OnNetworkDespawn()
        {
            ChestManager.OnAllChestsCollected -= StartWinCutsceneClientRpc;
        }

        // Called by server via ClientRpc, per-player
        [Rpc(SendTo.ClientsAndHost)]
        public void StartWinCutsceneClientRpc(float finalTime)
        {
            if (!IsOwner) return;
            
            int minutes = Mathf.FloorToInt(finalTime / 60f);
            int seconds = Mathf.FloorToInt(finalTime % 60f);

            string finalTimeFormatted = $"{minutes:00}:{seconds:00}";

            // Set correct final time
            if (finalTimeText) finalTimeText.text = finalTimeFormatted;

            StartWinCutsceneLocal();
        }

        private void StartWinCutsceneLocal()
        {
            
            if(!IsOwner) return;
            
            if (isPlaying) return;
            isPlaying = true;

            // Disable player control
            foreach (var b in scriptsToDisableDuringCutscene)
                if (b != null) b.enabled = false;
            
            // Disable gameplay local player UI
            uiToDisable.SetActive(false);
            
            // Show player model
            EnableRenderersRecursively(playerRenderer);

            // Give cutscene vcam priority (if you want a blend w/out activation track)
            if (cutsceneVcam) cutsceneVcam.Priority = 100;
            if (playerVcam) playerVcam.Priority = 10;

            // Play timeline
            if (winDirector != null)
            {
                winDirector.stopped -= OnDirectorStopped;
                winDirector.stopped += OnDirectorStopped;
                winDirector.time = 0;
                winDirector.Play();
            }
            else
            {
                // Fallback: if no timeline, just show UI immediately
                OnDirectorStopped(winDirector);
            }
        }

        private void OnDirectorStopped(PlayableDirector _)
        {
            if (!IsOwner) return;
            // Show UI overlay at the end of the cutscene
            if (uiWinOverlay) uiWinOverlay.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        public void OnContinueClicked()
        {
            if (!IsOwner) return;
            // Hide UI
            if (uiWinOverlay) uiWinOverlay.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // Return camera to player
            if (cutsceneVcam) cutsceneVcam.Priority = 0;
            if (playerVcam) playerVcam.Priority = 100;

            // Re-enable controls
            foreach (var b in scriptsToDisableDuringCutscene)
                if (b != null) b.enabled = true;
            
            uiToDisable.SetActive(true);
            
            // Hide player model
            DisableRenderersRecursively(playerRenderer);

            isPlaying = false;
        }

        // Button hook
        public void OnExitClicked()
{
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
}
        
        private void DisableRenderersRecursively(GameObject obj)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.enabled = false;

            foreach (Transform child in obj.transform)
                DisableRenderersRecursively(child.gameObject);
        }
        
        private void EnableRenderersRecursively(GameObject obj)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.enabled = true;

            foreach (Transform child in obj.transform)
                EnableRenderersRecursively(child.gameObject);
        }
    }
}
