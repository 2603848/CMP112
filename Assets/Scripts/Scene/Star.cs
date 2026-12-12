using UnityEngine;
using UnityEditor.Animations;
using UnityEditor;

[RequireComponent(typeof(Animator))]
public class Star : MonoBehaviour
{
    Animator animationController;

    public float MinTimeToTwinkle = 4.0f;
    public float MaxTimeToTwinkle = 10.0f;

    float gizmoSize = 0.25f;

    // draw gizmo for editor positioning
    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        Gizmos.color = new Color(1.0f,0.95f,0.6f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawLine(Vector3.zero, new Vector3(gizmoSize, 0, 1));
        Gizmos.DrawLine(Vector3.zero, new Vector3(-gizmoSize, 0, 1));

        Gizmos.DrawLine(Vector3.zero, new Vector3(0, gizmoSize, 1));
        Gizmos.DrawLine(Vector3.zero, new Vector3(0, -gizmoSize, 1));

        Gizmos.DrawSphere(Vector3.zero, gizmoSize / 4.0f);
#endif
    }

    float GetNextTwinkleTime()
    {
        return Random.Range(MinTimeToTwinkle, MaxTimeToTwinkle);
    }

    void Twinkle()
    {
        animationController.Play("Twinkle");
        Debug.Log("aaaa");
        Invoke(nameof(Twinkle), GetNextTwinkleTime());
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animationController = GetComponent<Animator>();
        Invoke(nameof(Twinkle), GetNextTwinkleTime());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
