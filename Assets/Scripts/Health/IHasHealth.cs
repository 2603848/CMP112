using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void _OnDeath();

public interface IHasHealth
{
    // Damages the object by dmg amount
    void Damage(float dmg);
    // Returns the health of the object
    float GetHealth();
    // Callback called when the object dies
    public  _OnDeath OnDeath { get; set; }
}

