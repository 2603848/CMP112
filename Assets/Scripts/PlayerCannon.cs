using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.FilePathAttribute;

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

    // Start is called before the first frame update
    void Start()
    {
        armStart = SpriteObj.transform.localPosition;
    }
    void RotateToMouse()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 thisPos = new Vector2(transform.position.x, transform.position.y);

        Vector2 desiredVec = thisPos - mousePos;

        transform.rotation = Quaternion.FromToRotation(thisPos, desiredVec);

    }
    void SetSliderPosition(Vector2 pos)
    {
        SpriteObj.transform.localPosition = pos;
    }
    void ChargeShot()
    {
        AmountCharged = Mathf.Min(AmountCharged + Time.deltaTime, ChargeTime);
        float percentCharged = chargeCurve.Evaluate(AmountCharged / ChargeTime);

        float change = (armEnd.transform.localPosition.x - armStart.x) * percentCharged;

        SetSliderPosition(new Vector2(armStart.x + change,0));
    }
    void Shoot()
    {
        SetSliderPosition(armStart);

        GameObject bullet = Instantiate<GameObject>(BulletPrefab);
        bullet.transform.position = BulletSpawnPoint.position;

        float angle = BulletSpawnPoint.transform.localRotation.eulerAngles.z - 90;
        Vector3 forward = Quaternion.Euler(0, 0, angle) * transform.right;

        Vector3 force = forward * (AmountCharged * MaxForce);
        bullet.GetComponent<Rigidbody2D>().AddForce(force);

        AmountCharged = 0;

    }

    // Update is called once per frame
    void Update()
    {
        RotateToMouse();

        if (Input.GetMouseButton(0))
        {
            ChargeShot();
        }
        if (Input.GetMouseButtonUp(0))
        {
            Shoot();
        }
    }
}
