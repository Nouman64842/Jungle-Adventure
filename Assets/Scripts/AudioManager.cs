using UnityEngine;

// Plays sound effects. Attached to: Audio/Audio Manager
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource source;
    public AudioClip collectSound;
    public AudioClip jumpSound;
    public AudioClip hurtSound;
    public AudioClip winSound;
    public AudioClip doorSound;
    public AudioClip checkpointSound;

    void Awake()
    {
        instance = this;
    }

    public void PlayCollect() { source.PlayOneShot(collectSound); }
    public void PlayJump() { source.PlayOneShot(jumpSound); }
    public void PlayHurt() { source.PlayOneShot(hurtSound); }
    public void PlayWin() { source.PlayOneShot(winSound); }
    public void PlayDoor() { source.PlayOneShot(doorSound); }
    public void PlayCheckpoint() { source.PlayOneShot(checkpointSound); }
}
