using MoreMountains.Feedbacks;
using UnityEngine;

namespace Effects
{
    public class ChestOpenFeedbacks : MonoBehaviour
    {

        [SerializeField] private MMF_Player player;

        public void PlayChestFeedbacks()
        {
            // Playing chest open feedbacks
            Debug.Log("Trying to play feedbacks");
            player.PlayFeedbacks();
        }
    }
}

