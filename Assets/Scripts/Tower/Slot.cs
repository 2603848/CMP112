using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slot : MonoBehaviour
{
    Tower holding;

    Collider2D collider;

    public GameObject[] AvailableTowers;

    public Color unhighlightedColour = new Color(0.25f, 0.25f, 0.25f);
    public Color highlightedColour = new Color(0.8f, 0.8f, 0.8f);

    bool mousedOver = false;

    public SpriteRenderer spriteRenderer;
    public SpriteRenderer arrowSpriteRenderer;

    // Provides a list of available prefabs to spawn at this Slot
    public GameObject[] GetAvailableTowers()
    {
        return AvailableTowers;
    }

    public Bounds GetBounds()
    {
        // transform the z factor to 0 so that a bounds check on the mouse position won't fail
        Bounds b = collider.bounds;
        b.extents = new Vector3(b.extents.x, b.extents.y, 0);
        b.center = new Vector3(b.center.x, b.center.y, 0);
        return b;
    }
    public Tower GetTower()
    {
        return holding;
    }
    // Assigns a Tower to the slot, disabling the slot itself
    public void Assign(Tower tower)
    {
        if (holding != null)
        {
            GameObject.Destroy(tower);
            holding = null;
        }

        tower.gameObject.transform.position = this.transform.position;
        holding = tower;

        spriteRenderer.enabled = false;
        arrowSpriteRenderer.enabled = false;
    }
    // Start is called before the first frame update
    void Start()
    {
        collider = GetComponent<Collider2D>();
    }
    // Sets the highlight colour when moused over
    void SetColour()
    {
        Color toColour = mousedOver ? highlightedColour : unhighlightedColour;

        float r = spriteRenderer.color.r;
        float g = spriteRenderer.color.g;
        float b = spriteRenderer.color.b;

        float t = Time.unscaledDeltaTime * 4;

        r = Mathf.Lerp(r, toColour.r, t);
        g = Mathf.Lerp(g, toColour.g, t);
        b = Mathf.Lerp(b, toColour.b, t);

        spriteRenderer.color = new Color(r, g, b);
    }

    // Update is called once per frame
    void Update()
    {
        SetColour();
    }
    private void OnMouseEnter()
    {
        mousedOver = true;
    }
    private void OnMouseExit()
    {
        mousedOver = false;

    }
}
