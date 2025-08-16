using Interaction_system;
using Unity.Netcode;
using UnityEngine;

namespace InteractableObjects
{
    public class ChangeColorCube : NetworkInteractable
    {
        private NetworkVariable<Color> color = new NetworkVariable<Color>(Color.white);

        private void Awake()
        {
            // Update material color whenever the variable changes
            color.OnValueChanged += (oldColor, newColor) =>
            {
                GetComponent<Renderer>().material.color = newColor;
            };
        }

        protected override void HandleInteract(ulong playerId)
        {
            // Example: change color randomly
            Color newColor = Random.ColorHSV();
            color.Value = newColor;
            Debug.Log($"Player {playerId} changed color to {newColor}");
        }
    }
}