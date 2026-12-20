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

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (target == null)
        {
            (target, targetCollider) = FindTarget();
        }
        tower.RotateToTarget(target.transform, targetCollider);
        if (tower != null && timer > tower.GetCooldown() && target != null)
        {
            if (cannonAnimator)
            {
                cannonAnimator.SetTrigger("fire");
            }
            tower._Fire(target, targetCollider);
            timer = 0;
        }
    }
}
