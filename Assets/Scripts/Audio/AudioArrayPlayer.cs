using UnityEngine;
using UnityEngine.Audio;

public class AudioArrayPlayer : MonoBehaviour
{

    // Plays a random sound from an AudioClipArray, with the level of AudioClipArray chosen by setting percentComplete,
    // e.g. if there are 3 possible levels, then 0.4 is passed, the 2nd clip level will be chosen, and a random sound from that array will be played
    public static void PlaySoundLinearLevel(AudioSource audioSource, AudioClipArray[] levels, float percentComplete, float volume, float pitch)
    {
        // clamp to 0..1 as if a value is outside of this range it will produce an index that is out of range
        percentComplete = Mathf.Clamp(percentComplete, 0, 1.0f);

        if (audioSource && levels.Length > 0)
        {
            // example: percent total hp taken is 35% (passed in as 0.35)
            // number of damage level: 5
            // so percent for each damage level is 1 / 5 = 0.2 
            // 0.35 / 0.2 = 1.75, which is floored to 1 and so the 2nd damage level in the array is chosen
            float percentForEachClip = 1 / (float)levels.Length;
            int damageLevelChosen = Mathf.FloorToInt(percentComplete / percentForEachClip) - 1;
            
            if (damageLevelChosen < 0)
                damageLevelChosen = 0;

            AudioClipArray damageLevelClips = levels[damageLevelChosen];

            int randClip = UnityEngine.Random.Range(0, damageLevelClips.clips.Length);
            AudioClip chosenClip = damageLevelClips.clips[randClip];
            audioSource.clip = chosenClip;
            
            audioSource.volume = volume;
            audioSource.pitch = pitch;

            audioSource.Play();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
