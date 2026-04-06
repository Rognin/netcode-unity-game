using Cinemachine;
using StarterAssets;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NetworkStuff
{
    public class ClientPlayerMove : NetworkBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private StarterAssetsInputs starterAssetsInputs;
        [SerializeField] private StarterAssets.FirstPersonController firstPersonController;
        [SerializeField] private CinemachineVirtualCamera followCamera;
        [SerializeField] private GameObject bodyRoot;

        private void Awake()
        {
            playerInput.enabled = false;
            followCamera.enabled = false;
            starterAssetsInputs.enabled = false;
            firstPersonController.enabled = false;
        }

        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                DisableRenderersRecursively(bodyRoot);
                playerInput.enabled = true;
                followCamera.enabled = true;
                starterAssetsInputs.enabled = true;
                firstPersonController.enabled = true;
                followCamera.Priority = 50;
            }
            else
            {
                followCamera.Priority = 0;
            }
        }

        private void Update()
        {
            if (!IsOwner) return;

            // Uncomment for server authoritative movement (currently doesn't work)
            // SendInputServerRpc(
            //     starterAssetsInputs.move,
            //     starterAssetsInputs.look,
            //     starterAssetsInputs.jump,
            //     starterAssetsInputs.sprint
            // );
        }

        [Rpc(SendTo.Server)]
        private void SendInputServerRpc(Vector2 move, Vector2 look, bool jump, bool sprint)
        {
            starterAssetsInputs.MoveInput(move);
            starterAssetsInputs.LookInput(look);
            starterAssetsInputs.JumpInput(jump);
            starterAssetsInputs.SprintInput(sprint);
        }

        private void DisableRenderersRecursively(GameObject obj)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.enabled = false;

            foreach (Transform child in obj.transform)
                DisableRenderersRecursively(child.gameObject);
        }
    }
}