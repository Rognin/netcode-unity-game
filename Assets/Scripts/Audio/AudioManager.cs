using UnityEngine;
using Unity.Netcode;

public class AudioManager : NetworkBehaviour
{
    [Header("Audio")]
    public AudioClip musicClip;
    public float volume = 1f;

    private AudioSource audioSource;
    private bool isMuted = false;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = musicClip;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        audioSource.Play();
    }

    void Update()
    {
        if (!IsOwner || audioSource == null) return;

        // Toggle mute
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;
            audioSource.mute = isMuted;
        }

        // Volume down
        if (Input.GetKeyDown(KeyCode.Comma)) // , key
        {
            volume = Mathf.Clamp01(volume - 0.1f);
            audioSource.volume = volume;
        }

        // Volume up
        if (Input.GetKeyDown(KeyCode.Period)) // . key
        {
            volume = Mathf.Clamp01(volume + 0.1f);
            audioSource.volume = volume;
        }
    }
}
