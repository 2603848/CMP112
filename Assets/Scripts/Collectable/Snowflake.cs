using UnityEngine;

public class Snowflake : MonoBehaviour
{
    public int BitsGiven = 10;
    Rigidbody2D rigidBody;

    public float MaxVertSpeed = 4.8f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (rigidBody != null)
        {
            // Add torque so that it rotates over time
            rigidBody.AddTorque(5.0f * Time.fixedDeltaTime);
            // Clamp downwards velocity
            if (Mathf.Abs(rigidBody.linearVelocity.y) > MaxVertSpeed)
            {
                rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, MaxVertSpeed * Mathf.Sign(rigidBody.linearVelocity.y));
            }

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player.AddMoney(BitsGiven);
        GameObject.Destroy(this.gameObject);
    }
}
