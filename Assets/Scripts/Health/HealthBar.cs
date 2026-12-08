using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    float HPShowing = 0;

    public AnimationCurve TweenCurve;

    public GameObject foregroundParent;

    public void SetHP(float newHp)
    {
        DOTween.To(() => HPShowing, 
            x => HPShowing = x, newHp, 0.5f).SetEase(TweenCurve);
    }

    void ScaleHealthbar()
    {
        float percent = HPShowing;
        if (percent < 0)
            percent = 0;
        foregroundParent.transform.localScale = new Vector3(percent, 1, 1);

    }

    // Start is called before the first frame update
    void Start()
    {
        HPShowing = 1;
    }

    // Update is called once per frame
    void Update()
    {
        ScaleHealthbar();
    }
}
