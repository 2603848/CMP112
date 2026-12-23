using UnityEngine;

public class NumHitsDamageElement : MonoBehaviour, IHasHealth
{
    // Number of hits to destroy this object
    public int NumHits = 3;

    public _OnDeath OnDeath { get; set; }

    void IHasHealth.Damage(float dmg)
    {
        NumHits--;
        if (NumHits <= 0)
        {
            Collider2D collider = GetComponent<Collider2D>();
            GameObject.Destroy(collider);
        }
    }
    float IHasHealth.GetHealth()
    {
        return NumHits;   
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
