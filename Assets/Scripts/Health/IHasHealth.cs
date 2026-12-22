using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void _OnDeath();

public interface IHasHealth
{
    void Damage(float dmg);
    float GetHealth();
    public  _OnDeath OnDeath { get; set; }
}

