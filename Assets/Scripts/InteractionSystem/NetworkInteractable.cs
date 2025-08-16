using Unity.Netcode;

namespace Interaction_system
{
    public abstract class NetworkInteractable : NetworkBehaviour, IInteractable
    {
        public void OnInteract(ulong playerId)
        {
            if (IsServer)
            {
                // If we're the server (host), run it directly
                HandleInteract(playerId);
            }
            else if (IsClient)
            {
                // If we're a client, request the server to run it
                RequestInteractRpc(playerId);
            }
        }

        [Rpc(SendTo.Server, RequireOwnership = false)]
        private void RequestInteractRpc(ulong playerId)
        {
            HandleInteract(playerId);
        }

        protected abstract void HandleInteract(ulong playerId);
    }
}