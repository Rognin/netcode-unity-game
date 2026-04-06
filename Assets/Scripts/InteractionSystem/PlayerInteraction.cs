using Interaction_system;
using Unity.Netcode;
using UnityEngine;

public class PlayerInteraction : NetworkBehaviour
{
    [SerializeField] private float interactDistance = 5f;
    private Camera playerCamera;

    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        playerCamera = Camera.main;
    }
    
    private void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.E)) // TODO change to a separate input detecting object and add ability to assign controls
        {
            Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                // Look for IInteractable in parent objects as well
                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    // Tell the server that this player interacted
                    interactable.OnInteract(OwnerClientId);
                }
            }
        }
    }
}