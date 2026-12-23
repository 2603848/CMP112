using UnityEngine;

public class BoundsChecker : MonoBehaviour
{
    // this might be a fairly expensive process, so only run only every n seconds
    public float TimeToRunBoundsCheck = 5.0f;

    public Bounds bounds;
    public bool DrawBounds = false;
    // Draw bounds as a gizmo
    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        if (DrawBounds)
        { 
            Gizmos.color = new Color(1.0f, 0.95f, 0.6f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawLine(bounds.min, bounds.max);
        }
#endif

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke(nameof(BoundsCheck), TimeToRunBoundsCheck);
    }

    void BoundsCheck()
    {
        GameObject[] allObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject g in allObjects)
        {
            // Set z position to 0 as we are in 2D space, therefore no z check is needed
            Vector3 pos = g.transform.position;
            pos.z = 0;

            // Destroy object if it's out of the play space bounds 
            if (!bounds.Contains(pos))
            {
                GameObject.Destroy(g);
            }
        }
        // Repeat process after n seconds
        Invoke(nameof(BoundsCheck), TimeToRunBoundsCheck);
    }
    // Update is called once per frame
    void Update()
    {
    }
}
