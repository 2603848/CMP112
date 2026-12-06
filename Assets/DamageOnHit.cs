using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageOnHit : MonoBehaviour
{
    public float damage = 10;
    bool CanDamage = true;
    // 'iframes' counting on this object rather than the other one
    public float CanDamageTimer = 0.2f;

    public bool DamageSelf = true;
    public float SelfDamage = 100000;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void ResetDamageTimer()
    {
        CanDamage = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        bool collisionHasHappened = false;

        if (collision.gameObject.CompareTag("TeamEnemy"))
        {
            if (this.gameObject.CompareTag("TeamPlayer"))
            {
                collisionHasHappened = true;
            }
        }
        if (collision.gameObject.CompareTag("TeamPlayer"))
        {
            if (this.gameObject.CompareTag("TeamEnemy"))
            {
                collisionHasHappened = true;
            }
        }

        if (collisionHasHappened)
        { 
            if (CanDamage)
            { 
                IHasHealth health = collision.gameObject.GetComponent<IHasHealth>();
                if (health != null)
                {
                    health.Damage(damage);
                    CanDamage = false;
                    this.Invoke(nameof(ResetDamageTimer), CanDamageTimer);

                    if (DamageSelf)
                    {
                        IHasHealth thisObjectHealth = this.gameObject.GetComponent<IHasHealth>();
                        if (thisObjectHealth != null)
                            thisObjectHealth.Damage(SelfDamage);
                    }
                                                        
                }
            }
        }
    }

}
