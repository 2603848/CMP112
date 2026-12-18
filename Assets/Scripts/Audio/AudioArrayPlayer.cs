using UnityEngine;
using UnityEngine.Audio;

public class AudioArrayPlayer : MonoBehaviour
{

    public static void PlaySoundLinearLevel(AudioSource audioSource, AudioClipArray[] levels, float percentageOfTotalHpTaken, float volume, float pitch)
    {
        // clamp to 0..1 as if a value is outside of this range it will produce an index that is out of range
        percentageOfTotalHpTaken = Mathf.Clamp(percentageOfTotalHpTaken, 0, 1.0f);

        if (audioSource && levels.Length > 0)
        {
            // example: percent total hp taken is 35% (passed in as 0.35)
            // number of damage level: 5
            // so percent for each damage level is 1 / 5 = 0.2 
            // 0.35 / 0.2 = 1.75, which is floored to 1 and so the 2nd damage level in the array is chosen
            float percentForEachClip = 1 / (float)levels.Length;
            int damageLevelChosen = Mathf.FloorToInt(percentageOfTotalHpTaken / percentForEachClip) - 1;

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
