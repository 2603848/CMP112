using UnityEngine;

public class Cat : MonoBehaviour
{
    public Transform WalkToPosition;
    public float WalkSpeed = 3.0f;

    public Animator CatAnimator;
        
    public enum CatState
    { 
        Walking,
        Idling,
        Attacking
    }
    CatState state;

    public Transform AttackSpawnedPosition;
    public GameObject AttackObjPrefab;
    public Vector2 AttackObjVelocity;

    public float MinAttackTime = 2.5f;
    public float MaxAttackTime = 8.0f;

    void SetState(CatState _state)
    {
        CatState from = state;
        state = _state;

        if (state == CatState.Walking)
        {
            CatAnimator.SetBool("walking", true);
        }
        if (state == CatState.Idling)
        {
            CatAnimator.SetBool("walking", false);
            CatAnimator.SetBool("attacking", false);

            // just incase we have any remaining Invoke calls, cancel them now
            CancelInvoke();
            // We need to re-trigger the Attack at a random time
            float randTIme = Random.Range(MinAttackTime, MaxAttackTime);
            Invoke(nameof(Attack), randTIme);
        }
        if (state == CatState.Attacking)
        {
            CatAnimator.SetBool("attacking", true);
        }
    }

    public void SpawnAttackObject()
    {
        GameObject spawned = GameObject.Instantiate(AttackObjPrefab);

        spawned.transform.position = AttackSpawnedPosition.position;
        spawned.transform.localScale = AttackSpawnedPosition.localScale;
        spawned.GetComponent<Rigidbody2D>().linearVelocity = AttackObjVelocity;

    }
    public void AttackAnimFinished()
    {
        SetState(CatState.Idling);
    }
    public void Attack()
    {
        SetState(CatState.Attacking);
    }
    public void TriggerWalkIn()
    {
        SetState(CatState.Walking);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (state == CatState.Walking)
        {
            transform.position = Vector3.MoveTowards(transform.position, WalkToPosition.position, WalkSpeed * Time.deltaTime);

            // we have reached the target position
            if (Vector3.Distance(transform.position, WalkToPosition.position) < 0.01f)
            {
                SetState(CatState.Idling);
            }
        }

    }
}
