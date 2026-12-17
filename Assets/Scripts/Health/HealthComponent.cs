using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthComponent : MonoBehaviour, IHasHealth
{
    float _hp;
    public Animator animator;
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
        if (animator == null)
            animator = GetComponent<Animator>();
        SetAnimatorHP();
    }

    void IHasHealth.Damage(float dmg)
    {
        HP -= dmg;

        if (HP <= 0)
        {
            GameObject.Destroy(this.gameObject);
        }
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

