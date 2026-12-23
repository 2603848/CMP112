using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageOnHit : MonoBehaviour
{
    public float damage = 10;
    bool CanDamage = true;
    // 'iframes' counting on this object rather than the other one
    public float CanDamageTimer = 0.2f;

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

        // If the collided object's tag is Enemy, and we are Player
        if (collision.gameObject.CompareTag("TeamEnemy"))
        {
            if (this.gameObject.CompareTag("TeamPlayer"))
            {
                collisionHasHappened = true;
            }
        }
        // If the collided object's tag is Player, and we are Enemy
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
                    // Allow damage to happen again once CanDamageTimer amount of time has passed
                    this.Invoke(nameof(ResetDamageTimer), CanDamageTimer);
                }
            }
        }
    }

}
