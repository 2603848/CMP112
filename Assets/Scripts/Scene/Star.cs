using UnityEngine;
using UnityEditor.Animations;
using UnityEditor;

[RequireComponent(typeof(Animator))]
public class Star : MonoBehaviour
{
    Animator animationController;

    public float MinTimeToTwinkle = 4.0f;
    public float MaxTimeToTwinkle = 10.0f;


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
