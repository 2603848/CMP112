using UnityEngine;

public class AnimatorAudioPlayer : MonoBehaviour
{
    public AudioClip[] Clips;
    public AudioSource audioSource;
    public void PlayAudio(AudioClip audioClip)
    {
        if (audioSource)
        {
             audioSource.clip = audioClip;
             audioSource.Play();
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
