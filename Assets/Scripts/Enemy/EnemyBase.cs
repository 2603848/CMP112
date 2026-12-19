using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public float ConstantForce = 10.0f;
    public float ForceGainPerSecond = 0.1f;

    Rigidbody2D rigidBody;
    public Animator animator;

    Vector2 ForceOffset = new Vector2(0, 0.1f);

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        // Add some acceleration per second so it doesn't get stuck on a hill forever
        ConstantForce += ForceGainPerSecond * Time.fixedDeltaTime;
        // Add very slight offset to the force, again to help with hills
        rigidBody.AddForce((Vector2.right + ForceOffset) * ConstantForce);

    }
    
    protected void UpdateAnimatorSpeed()
    {
        if (animator)
        {
            float speed = rigidBody.linearVelocity.magnitude;
            //Debug.Log(speed);
            if (animator.HasParameter("speed"))
                animator.SetFloat("speed", speed); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimatorSpeed();
    }
}
