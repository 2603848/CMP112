using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    Vector2 InitialOffset;

    public Vector2 ParallaxScale = new Vector2(0.1f,0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialOffset = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 cameraPos = Camera.main.transform.position;

        Vector2 offset = (InitialOffset - cameraPos) * ParallaxScale;

        this.transform.position = offset;
    }
}
