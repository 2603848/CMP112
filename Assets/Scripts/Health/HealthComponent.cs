using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class HealthComponent : MonoBehaviour, IHasHealth
{
    float _hp;
    float HP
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

    public void Start()
    {
        HP = MaxHP;
    }

    void IHasHealth.Damage(float dmg)
    {
        HP -= dmg;

        if (HP <= 0)
        {
            GameObject.Destroy(this.gameObject);
        }
    }
    void UpdateHPBar()
    {
        float percent = HP / MaxHP;
        if (healthBar != null)
            healthBar.SetHP(percent);
    }

}

