using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCursor : NetworkBehaviour
{
    [SerializeField] private Image crosshairImage;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
            return;

        if (crosshairImage != null)
        {
            crosshairImage.enabled = true;
        }
        else
        {
            Debug.LogWarning("[PlayerCursor] Crosshair image is null");
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner && crosshairImage != null)
            crosshairImage.enabled = false;
    }
}