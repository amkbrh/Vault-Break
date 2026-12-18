using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip keycardSound;
    public AudioClip laserSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayKeycard()
    {
        audioSource.PlayOneShot(keycardSound);
    }

    public void PlayLaser()
    {
        audioSource.PlayOneShot(laserSound);
    }

    public void PlayWin()
    {
        audioSource.PlayOneShot(winSound);
    }

    public void PlayLose()
    {
        audioSource.PlayOneShot(loseSound);
    }
}