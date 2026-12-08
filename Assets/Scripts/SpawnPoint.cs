using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public Color colour = new Color(0.9f, 0.8f, 0.3f, 0.6f);

    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        Gizmos.color = colour;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, new Vector3(0.25f,0.25f,0.25f));
#endif
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
