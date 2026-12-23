using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(AutoFire))]
public class Tower : MonoBehaviour
{
    public float FireCooldown = 0.25f;
    public GameObject BulletPrefab;
    public GameObject CannonParent;
    public float RotationSpeed = 60.0f;

    public Transform spawnPoint;

    public float DesiredForce = 100;

    public Sprite sprite;
    public string Name = "DEFAULT_NAME";
    public int cost = 10;

    public enum Angle
    { 
        Shallower,
        Deeper
    }


    public float GetCooldown()
    {
        return FireCooldown;
    }
    // Gets both possible angles to shoot at
    // One is the shallower angle, the other the higher one
    public Tuple<float, float> GetFiringAngle(Transform target, Collider2D targetCollider, float force)
    {

        // Trajectory formula
        // h = height
        // a = angle
        // v = force
        // g = gravity
        // a = atan(v2 +- sqrt( (v4 - g(gx2 + 2(y-h)v2)) / gx) 

        float v = force;

        Vector2 spawn = spawnPoint ? spawnPoint.position : this.transform.position; 

        // negative as the formula given is in the opposite coordinate space
        float gravity = -Physics.gravity.y;

        float x = target.transform.position.x - spawn.x;
        float y = target.transform.position.y - spawn.y;

        if (targetCollider != null)
        {
            x = targetCollider.bounds.center.x - spawn.x;
            y = targetCollider.bounds.center.y - spawn.y;
        }

        float mid = Mathf.Sqrt(Mathf.Pow(v, 4) - (gravity * (gravity * (x * x) + (2 * (y) * (v * v)))));

        // out of range (the value in the sqrt is negative)
        if (float.IsNaN(mid))
        {
            return null;
        }

        float plus = Mathf.Atan(((v * v) + mid) / (gravity * x));
        float minus = Mathf.Atan(((v * v) - mid) / (gravity * x));

        // return both angles
        return new Tuple<float, float>(plus, minus);
    }
    // Gets the shallowest or deepest angle from a pair of angles
    public float GetAngle(Tuple<float,float> angles, Angle angleToPick)
    {
        if (angles == null)
            return 0;

        if (angleToPick == Angle.Shallower)
        {
            if (angles.Item1 < angles.Item2)
            {
                return angles.Item2;
            }
            else
                return angles.Item1;
        }
        else
        {
            if (angles.Item1 < angles.Item2)
            {
                return angles.Item1;
            }
            else
                return angles.Item2;
        }

    }
    // Overridable for implementing own logic on seperate towers
    // This is the method that actually creates the bullet prefab, setting its speed and angle
    public virtual GameObject Fire(Transform target, Collider2D targetCollider, Angle angleToPick) 
    {
        GameObject spawned = GameObject.Instantiate(BulletPrefab);

        if (spawnPoint != null)
            spawned.transform.position = spawnPoint.transform.position;
        else
            spawned.transform.position = this.transform.position;

        float x = target.transform.position.x - spawned.transform.position.x;
        float y = target.transform.position.y - spawned.transform.position.y;

        // If there's a collider, instead set the target position to the middle of that
        if (targetCollider != null)
        {
            x = targetCollider.bounds.center.x - spawned.transform.position.x;
            y = targetCollider.bounds.center.y - spawned.transform.position.y;
        }

        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
        Tuple<float,float> pairOfPotentialAngles = GetFiringAngle(target, targetCollider, DesiredForce);
        float angle = GetAngle(pairOfPotentialAngles, angleToPick);

        // Angle to heading vector
        Vector2 heading = new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle));

        // If it's to the left of us, we need to set the heading vector to negative
        // as cos/sin only return values for the first quadrant
        if (x < 0)
            heading.x = -heading.x;

        rb.linearVelocity = (heading * DesiredForce);
        return spawned;
    }
    public void _Fire(GameObject target, Collider2D collider, Angle angleToPick)
    {
        Fire(target.transform, collider, angleToPick);
    }
    // Rotates the cannon to the target, if there is one
    public void RotateToTarget(Transform target, Collider2D targetCollider, Angle angleToPick)
    {
        if (target && CannonParent)
        {         
            Tuple<float,float> pairOfAngles = GetFiringAngle(target, targetCollider, DesiredForce);
            if (pairOfAngles == null)
            {
                return;
            }
            float angle = GetAngle(pairOfAngles, angleToPick);
            
            CannonParent.transform.rotation = Quaternion.Slerp(CannonParent.transform.rotation, Quaternion.Euler(0, 0, -angle * Mathf.Rad2Deg), Time.deltaTime * RotationSpeed);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }
}
