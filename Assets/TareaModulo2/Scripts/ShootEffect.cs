using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ShootEffect : MonoBehaviour

{
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayToySound()
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }
    }
}
