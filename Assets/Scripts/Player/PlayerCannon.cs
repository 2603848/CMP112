using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerCannon : MonoBehaviour
{

    float AmountCharged = 0.0f;
    public AnimationCurve chargeCurve;
    public float ChargeTime = 0.75f;

    [Range(0.0f, 1.0f)]
    public float PercentToMoveBack;

    public GameObject SpriteObj;

    public Transform armEnd;
    Vector3 armStart;

    public GameObject BulletPrefab;
    public Transform BulletSpawnPoint;

    public float MaxForce = 10.0f;
    public float MaxTorque = 5.0f;

    // Damage added at maximum charge, going from 0 -> DamageScaleWHenCharging at maximum, following the chargeCurve
    public float DamageScaleWhenCharging = 100;

    public float MinAngle = -60;
    public float MaxAngle = 60;
    public float MaxDegreesPerSec = 90;

    public float fireCooldown = 0.25f;
    bool CanFire = true;

    // To mask the upper section of the roof only if the cannon is pointing downwards
    public SpriteMask UpperMask;
    public float AngleToApplyUpperMaskAt = -5;

    public AudioClipArray[] FiringSounds;
    public AudioSource audioSource;
    // maps strength -> volume
    public AnimationCurve FiringAudioVolumeCurve;
    float defaultVolume = 0.0f;

    public Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        armStart = SpriteObj.transform.localPosition;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource)
            defaultVolume = audioSource.volume;
    }
    void RotateToMouse()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 thisPos = new Vector2(transform.position.x, transform.position.y);

        // Get headinv vector between this and the mouse
        Vector2 desiredVec = thisPos - mousePos;

        // DeltaAngle to transform to between -180,180 rather than 0-360  
        float newZ = Mathf.DeltaAngle(0f, Quaternion.FromToRotation(thisPos, desiredVec).eulerAngles.z);
        newZ = Mathf.Clamp(newZ, MinAngle, MaxAngle);

        // Perform transformation
        float moveTowards = Mathf.MoveTowardsAngle(transform.eulerAngles.z, newZ, MaxDegreesPerSec * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, moveTowards);

    }
    void SetSliderPosition(Vector2 pos)
    {
        SpriteObj.transform.localPosition = pos;
    }
    void ChargeShot()
    {
        // Clamp AmountCharged to 0..ChargeTime
        AmountCharged = Mathf.Min(AmountCharged + Time.deltaTime, ChargeTime);

        // Sample curve to get a non-linear response
        float percentCharged = chargeCurve.Evaluate(AmountCharged / ChargeTime);

        // Take it as a percentage of the length of armStart to armEnd
        float change = (armEnd.transform.localPosition.x - armStart.x) * percentCharged;

        SetSliderPosition(new Vector2(armStart.x + change,0));
    }
    void Shoot()
    {
        float percentCharged = chargeCurve.Evaluate(AmountCharged / ChargeTime);
        // Reset position of arm
        SetSliderPosition(armStart);

        GameObject bullet = Instantiate<GameObject>(BulletPrefab);
        bullet.transform.position = BulletSpawnPoint.position;

        float angle = BulletSpawnPoint.transform.localRotation.eulerAngles.z - 90;
        Vector3 forward = Quaternion.Euler(0, 0, angle) * transform.right;

        Vector3 force = forward * (AmountCharged * MaxForce);

        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        rbBullet.AddForce(force);
        rbBullet.AddTorque(-AmountCharged * MaxTorque);

        // Add the extra damage from DamageScaleWhenCharging
        DamageOnHit damageComponent = bullet.GetComponent<DamageOnHit>();
        damageComponent.damage += percentCharged * DamageScaleWhenCharging;

        // Play random audio clip at a volume defined by the charge percent
        float volume = FiringAudioVolumeCurve.Evaluate(percentCharged) * defaultVolume;
        AudioArrayPlayer.PlaySoundLinearLevel(audioSource, FiringSounds, percentCharged, volume, 1.0f);

        animator.SetTrigger("fire");

        AmountCharged = 0;

        CanFire = false;
        Invoke(nameof(SetCanFire), fireCooldown);
    }
    void SetCanFire()
    {
        CanFire = true;
    }
    // Applies the upper (roof) mask if the angle is < (delta)
    // This is necessary as otherwise it is rendering above the roof and looks wrong
    void ApplyMaskIfRotatedDownwards()
    {
        float z = Mathf.DeltaAngle(0f, this.transform.eulerAngles.z);
        if (z > AngleToApplyUpperMaskAt)
        {
            // everything
            UpperMask.renderingLayerMask = 255;
        }
        else
        {
            // nothing
            UpperMask.renderingLayerMask = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        RotateToMouse();
        ApplyMaskIfRotatedDownwards();
        // if we are in a current wave 
        if (GameController.GameState == GameController.State.Wave)
        { 
            if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space)) && CanFire)
            {
                ChargeShot();
            }
            if ((Input.GetMouseButtonUp(0) || Input.GetKeyUp(KeyCode.Space)) && AmountCharged > 0.0001f)
            {
                Shoot();
            }
        }
    }
}
