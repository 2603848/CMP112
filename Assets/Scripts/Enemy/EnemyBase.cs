using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public float ConstantForce = 10.0f;
    Rigidbody2D rigidBody;
    public Animator animator;



    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        rigidBody.AddForce(Vector2.right * ConstantForce);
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
