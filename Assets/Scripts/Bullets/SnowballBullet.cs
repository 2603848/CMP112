using DG.Tweening;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class SnowballBullet : Bullet
{
    public SpriteRenderer spriteRenderer;
    public GameObject pivot;

    Tween tweenScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 to = pivot.transform.localScale;
        Vector3 from = new Vector3(0,0,0);

        pivot.transform.localScale = from;

        // Scale from 0,0,0 to the scale set in the prefab
        tweenScale = DOTween.To(() => from,
             x => pivot.transform.localScale = x, to, 0.1f).SetEase(Ease.InOutCubic);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        if (tweenScale != null)
            tweenScale.Kill();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        AudioArrayPlayer.PlaySoundLinearLevel(audioSource, OnHitSounds, 1.0f, audioSource.volume, 1.0f);
    }
    }
