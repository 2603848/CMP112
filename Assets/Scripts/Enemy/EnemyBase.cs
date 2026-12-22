using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Immutable;
public class EnemyBase : MonoBehaviour
{
    public float ConstantForce = 10.0f;
    public float ForceGainPerSecond = 0.1f;

    Rigidbody2D rigidBody;
    public Animator animator;

    Vector2 ForceOffset = new Vector2(0, 0.1f);

    public SpriteRenderer spriteRenderer;
    [SerializeField]
    public Color[] FromColours;
    [SerializeField]
    public Color[] ToColours;

    Material material;

    public int MoneyForKill = 1;

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        material = spriteRenderer.material;

        // THREE HOURS OF DEBUGGING FOR THIS
        // Passing them in as a raw array has them in the wrong colour space
        // so we need to convert them to linear here
        for (int i = 0; i < FromColours.Length; i++)
        {
            FromColours[i] = FromColours[i].linear;
            ToColours[i] = ToColours[i].linear;
        }
        // parameters for lookup table shader 
        spriteRenderer.material.SetColorArray("_FromColours", FromColours);
        spriteRenderer.material.SetColorArray("_ToColours", ToColours);
        spriteRenderer.material.SetInt("_NumColours", FromColours.Length);

        // Event called when the bauble dies, to give the player some bonus money
        GetComponent<IHasHealth>().OnDeath += () => { Player.AddMoney(MoneyForKill); };

    }
    // Function is called when a parameter is changed in the inspector, for updating the material so it is previewable in the inspector
    public void OnValidate()
    {
        Material m = spriteRenderer.sharedMaterial;
        if (m)
        {
            // Create copy so that we don't overwrite the set value
            Color[] from = new Color[FromColours.Length];
            Color[] to = new Color[ToColours.Length];

            // Convert to linear colourspace
            for (int i = 0; i < FromColours.Length; i++)
            {
                from[i] = FromColours[i].linear;
                to[i] = ToColours[i].linear;
            }
            // set parameters for lookup table shader
            m.SetColorArray("_FromColours", from);
            m.SetColorArray("_ToColours", to);
            m.SetInt("_NumColours", FromColours.Length);
        }
    }
    private void FixedUpdate()
    {
        // Add some acceleration per second so it doesn't get stuck on a hill forever
        ConstantForce += ForceGainPerSecond * Time.fixedDeltaTime;
        // Add very slight offset to the force, again to help with hills
        rigidBody.AddForce((Vector2.right + ForceOffset) * ConstantForce);
    }
    
    protected void UpdateAnimatorSpeed()
    {
        if (animator)
        {
            float speed = rigidBody.linearVelocity.magnitude;
            //Debug.Log(speed);
            if (animator.HasParameter("speed"))
                animator.SetFloat("speed", speed); 
        }
    }

    // Update is called once per frame
    void Update()
    {
         UpdateAnimatorSpeed();
    }
}
