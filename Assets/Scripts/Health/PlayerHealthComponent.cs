using UnityEngine;

public class PlayerHealthComponent : HealthComponent, IHasHealth
{
    void IHasHealth.Damage(float dmg)
    {
        HP -= dmg;

        if (HP <= 0)
        {
            GameController.Lose();
            GameObject.Destroy(this.gameObject);
        }
    }
}
