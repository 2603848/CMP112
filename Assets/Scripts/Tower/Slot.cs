using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slot : MonoBehaviour
{
    Tower holding;

    Collider2D collider;

    public GameObject[] AvailableTowers;

    // Provides a list of available prefabs to spawn at this Slot
    public GameObject[] GetAvailableTowers()
    {
        return AvailableTowers;
    }

    public Bounds GetBounds()
    {
        return collider.bounds;
    }
    public Tower GetTower()
    {
        return holding;
    }
    public void Assign(Tower tower)
    {
        if (holding != null)
        {
            GameObject.Destroy(tower);
            holding = null;
        }

        tower.gameObject.transform.position = this.transform.position;
        holding = tower;
    }
    // Start is called before the first frame update
    void Start()
    {
        collider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
