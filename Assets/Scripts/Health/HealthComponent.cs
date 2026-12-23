using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;


public class HealthComponent : MonoBehaviour, IHasHealth
{
    float _hp;
    public Animator animator;

    public GameObject sprite;
    public AudioSource audioSource;
    public AudioClipArray[] damageClips;
    [Range(0.0f,1.0f)]
    public float AudioPitchRandomValue;
    [Range(0.0f, 1.0f)]
    public float AudioVolumeRandomValue;

    float DefaultVolume;

    protected float HP
    {
        get { return _hp; }
        set
        {
            _hp = value;
            if (value > MaxHP)
                _hp = MaxHP;
            UpdateHPBar();
        }
    }

    public float MaxHP = 1000;

    public HealthBar healthBar;

    public _OnDeath OnDeath { get; set; }

    void SetAnimatorHP()
    {
        // set as a percent of max health
        if (animator != null)
            animator.SetFloat("health", HP / MaxHP);

    }

    public void Start()
    {
        HP = MaxHP;


        // if we haven't set in inspector
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (animator == null)
            animator = GetComponent<Animator>();

        if (audioSource)
        {
            DefaultVolume = audioSource.volume;
        }
        

        SetAnimatorHP();
    }


    void IHasHealth.Damage(float dmg)
    {
        HP -= dmg;

        float percentOfHpDone = dmg / MaxHP;

        // Play random damaged sound effect, at a random pitch and volume
        float pitch = UnityEngine.Random.Range(1.0f - AudioPitchRandomValue, 1.0f + AudioPitchRandomValue);
        float volume = UnityEngine.Random.Range(DefaultVolume - AudioVolumeRandomValue, DefaultVolume + AudioVolumeRandomValue);
        AudioArrayPlayer.PlaySoundLinearLevel(audioSource, damageClips, percentOfHpDone, volume,pitch);

        if (HP <= 0)
        {
            if (animator && animator.HasParameter("death"))
            {
                animator.SetTrigger("death");
            }
            // remove the sprite from this object's tree, so that we can destroy this gameobject, and still have the death animation stick around
            if (sprite)
            { 
                sprite.transform.parent = null;
                Rigidbody2D rigid = sprite.AddComponent<Rigidbody2D>();
                rigid.includeLayers = LayerMask.GetMask("floor");
                // Exclude everything (~0) except the floor
                rigid.excludeLayers = (~0) & ~LayerMask.GetMask("floor");
                rigid.freezeRotation = true;
                rigid.linearVelocity = GetComponent<Rigidbody2D>().linearVelocity;


                CircleCollider2D collider = sprite.AddComponent<CircleCollider2D>();
                CircleCollider2D thisCollider = GetComponent<CircleCollider2D>();
                collider.radius = thisCollider.radius;
                collider.offset = thisCollider.offset;

                sprite.gameObject.layer = 0;
                sprite.gameObject.tag = "Untagged";
            }
            GameObject.Destroy(this.gameObject);
            if (OnDeath != null)
                OnDeath();
            return;
        }
        else
            SetAnimatorHP();
    }
    float IHasHealth.GetHealth()
    {
        return HP;
    }
    void UpdateHPBar()
    {
        float percent = HP / MaxHP;
        if (healthBar != null)
            healthBar.SetHP(percent);
    }

}

