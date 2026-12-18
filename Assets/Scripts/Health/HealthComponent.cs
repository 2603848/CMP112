using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public class DamageAudioClip
{
    public AudioClip[] clips;
}

public class HealthComponent : MonoBehaviour, IHasHealth
{
    float _hp;
    public Animator animator;

    public GameObject sprite;
    public AudioSource audioSource;
    public DamageAudioClip[] damageClips;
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
        
        SetAnimatorHP();
    }

    void PlayDamageSound(float percentageOfTotalHpTaken)
    {
        // clamp to 0..1 as if a value is outside of this range it will produce an index that is out of range
        percentageOfTotalHpTaken = Mathf.Clamp(percentageOfTotalHpTaken, 0, 1.0f);

        if (audioSource && damageClips.Length > 0)
        {
            // example: percent total hp taken is 35% (passed in as 0.35)
            // number of damage level: 5
            // so percent for each damage level is 1 / 5 = 0.2 
            // 0.35 / 0.2 = 1.75, which is floored to 1 and so the 2nd damage level in the array is chosen
            float percentForEachClip = 1 / (float)damageClips.Length;
            int damageLevelChosen = Mathf.FloorToInt(percentageOfTotalHpTaken / percentForEachClip)-1;

            DamageAudioClip damageLevelClips = damageClips[damageLevelChosen];

            int randClip = UnityEngine.Random.Range(0, damageLevelClips.clips.Length);
            AudioClip chosenClip = damageLevelClips.clips[randClip];
            audioSource.clip = chosenClip;
            audioSource.Play();
        }
    }

    void IHasHealth.Damage(float dmg)
    {
        HP -= dmg;

        float percentOfHpDone = dmg / MaxHP;
        PlayDamageSound(percentOfHpDone);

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
                rigid.excludeLayers = (~0) & ~LayerMask.GetMask("floor");
                rigid.freezeRotation = true;
                rigid.linearVelocity = GetComponent<Rigidbody2D>().linearVelocity;


                CircleCollider2D collider = sprite.AddComponent<CircleCollider2D>();
                CircleCollider2D thisCollider = GetComponent<CircleCollider2D>();
                collider.radius = thisCollider.radius;
                collider.offset = thisCollider.offset;

            }
            GameObject.Destroy(this.gameObject);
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

