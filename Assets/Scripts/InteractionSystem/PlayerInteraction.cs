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

        if (Input.GetMouseButtonDown(0)) // TODO change to a separate object and add ability to assign controls
        {
            Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                var interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    // Tell the server that this player interacted
                    interactable.OnInteract(OwnerClientId);
                }
            }
        }
    }
}