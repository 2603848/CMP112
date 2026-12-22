using System; 
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoFire : MonoBehaviour
{
    Tower tower;

    GameObject target;
    Collider2D targetCollider;

    public Animator cannonAnimator;

    float timer = 0.0f;
    public float Range = 100.0f;

    // If this is true, then the script will not automatically call Fire, but instead just the animator     
    public bool FireFromAnimator = false;
    public bool PickingShallowerAngle = true;
    // Start is called before the first frame update
    void Start()
    {
        tower = GetComponent<Tower>();
    }

    Tuple<GameObject, Collider2D> FindTarget()
    {
        GameObject[] list;
        if (tag == "TeamEnemy")
        {
            list = GameObject.FindGameObjectsWithTag("TeamPlayer");
        }
        else //if (tag == "TeamPlayer")
        {
            list = GameObject.FindGameObjectsWithTag("TeamEnemy");
        }

        float lowestDist = Range;
        GameObject lowestDistObj = null;
        for (int i = 0; i < list.Length; i++)
        {
            float dist = Vector2.Distance(this.transform.position, list[i].transform.position);
            if (dist <= lowestDist)
            {
                lowestDist = dist;
                lowestDistObj = list[i];
            }
        }
        Collider2D collider = null; 
        if (lowestDistObj)
        {
            collider = lowestDistObj.GetComponent<Collider2D>();
        }
        return new Tuple<GameObject,Collider2D>(lowestDistObj, collider);
    }
    // Fires, picking the shallower angle
    // This is a seperate function as it can be called from an animation clip Event (and for some reason passing a parameter isn't appearing)
    public void FirePickShallower()
    {
        tower._Fire(target, targetCollider, Tower.Angle.Shallower);
    }
    // Fires, picking the more upward angle
    public void FirePickDeeperAngle()
    {
        tower._Fire(target, targetCollider, Tower.Angle.Deeper);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (target == null)
        {
            (target, targetCollider) = FindTarget();
        }
        if (target)
            tower.RotateToTarget(target.transform, targetCollider, PickingShallowerAngle == true ? Tower.Angle.Shallower : Tower.Angle.Deeper);
        if (tower != null && timer > tower.GetCooldown() && target != null)
        {
            if (cannonAnimator)
            {
                cannonAnimator.SetTrigger("fire");
            }
            if (!FireFromAnimator)
                FirePickShallower();
            timer = 0;
        }
    }
}
