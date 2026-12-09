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

    public Transform spawnPoint;

    public float DesiredForce = 100;

    public Sprite sprite;
    public string Name = "DEFAULT_NAME";
    public int cost = 10;

    public float GetCooldown()
    {
        return FireCooldown;
    }

    public virtual GameObject Fire(Transform target) {
        GameObject spawned = GameObject.Instantiate(BulletPrefab);

        if (spawnPoint != null)
            spawned.transform.position = spawnPoint.transform.position;
        else
            spawned.transform.position = this.transform.position;

        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();

        // taken from https://en.wikipedia.org/wiki/Projectile_motion#Angle_%CE%B8_required_to_hit_coordinate_(x,_y)

        // Trajectory formula
        // h = height
        // a = angle
        // v = force
        // g = gravity
        // a = atan(v2 +- sqrt( (v4 - g(gx2 + 2(y-h)v2)) / gx) 

        float v = DesiredForce / rb.mass;

        // negative as the formula given is in the opposite coordinate space
        float gravity = -Physics.gravity.y;

        float x = target.transform.position.x - spawned.transform.position.x;
        float y = target.transform.position.y - spawned.transform.position.y;

        Collider2D targetCollider = target.GetComponent<Collider2D>();
        if (targetCollider != null)
        {
            x = targetCollider.bounds.center.x - spawned.transform.position.x;
            y = targetCollider.bounds.center.y - spawned.transform.position.y;
        }

        float h = spawned.transform.position.y;
        float mid = Mathf.Sqrt(Mathf.Pow(v, 4) - (gravity * (gravity * (x * x) + (2 * (y) * (v * v)))));

        // out of range (the value in the sqrt is negative)
        if (float.IsNaN(mid))
        {
            GameObject.Destroy(spawned);
            return null;
        }

        float plus = Mathf.Atan(((v * v) + mid) / (gravity * x));
        float minus = Mathf.Atan(((v * v) - mid) / (gravity * x));

        float angle = 0;
        // select the shallowest path
        if (plus < minus)
            angle = minus;
        else
            angle = plus;


        Vector2 heading = new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle));
        if (x < 0)
            heading.x = -heading.x;

        rb.linearVelocity = (heading * DesiredForce);
        return spawned;
    }
    public void _Fire(GameObject target)
    {
        Fire(target.transform);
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
