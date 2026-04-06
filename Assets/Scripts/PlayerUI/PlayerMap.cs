using UnityEngine;
using Unity.Netcode;

public class PlayerMap : NetworkBehaviour
{
    [SerializeField] private GameObject mapUI;

    private void Start()
    {
        if (!IsOwner)
        {
            // Only the owner should be able to open their map
            mapUI.SetActive(false);
            enabled = false;
            return;
        }

        // Hide map by default
        mapUI.SetActive(false);
    }

    private void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Tab)) // TODO change to a separate input script
        {
            Debug.Log("Map toggled");
            mapUI.SetActive(!mapUI.activeSelf);
        }
    }
}