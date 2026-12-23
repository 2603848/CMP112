using DG.Tweening;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class BackgroundFader : MonoBehaviour
{
    static BackgroundFader instance;
    public PanelRenderer panel;
    VisualElement root;

    public Color ToTransitionColour;

    float Timer = 0.0f;
    float TimeToTransitionOut = 0.5f;

    int SkipFrames = 2;

    enum TransitionState
    {
        Idle,
        TransitioningIn,
        TransitioningOut
    }
    TransitionState State;
    string SceneTransitionTo;
    public AnimationCurve TransitionCurve;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance != null)
        {
            // if we've went back to the main menu from another scene, we don't want to create another BackgroundFader
            GameObject.Destroy(this.gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(this.gameObject);

        panel.RegisterUIReloadCallback(OnUIReload);
    }
    void OnUIReload(PanelRenderer panelRenderer, VisualElement _root, int version)
    { 
        if (instance.root == null)
        {
            root = _root.Q("fullscreen");
            root.style.backgroundColor = new Color(255, 0, 0, 0);
        }
    }
    public static void TransitionInOut(string SceneGoingTo, float timeToTransitionOver)
    {
        instance.State = TransitionState.TransitioningOut;
        instance.Timer = 0.0f;
        instance.TimeToTransitionOut = timeToTransitionOver;
        instance.SceneTransitionTo = SceneGoingTo;
    }
    // Performs the state logic
    // Note: not using DOTween here; transitioning the scene mid-tween can cause errors
    void DoState()
    {
        if (instance.State != TransitionState.Idle)
        {
            SkipFrames--;
            SkipFrames = Math.Max(SkipFrames,0);

            // Skip frames as there is a large difference in the delta time from normal operation when a scene is loaded
            // as the scene takes time to load, which makes the alpha value skip to complete over about 3 frames on my PC
            if (SkipFrames == 0)
                Timer += Time.unscaledDeltaTime;
        }

        // Transitioning out, so set the alpha from 0.0 -> 1.0
        if (instance.State == TransitionState.TransitioningOut)
        {
            float alpha = TransitionCurve.Evaluate(Timer / TimeToTransitionOut);
            instance.root.style.backgroundColor = new Color(ToTransitionColour.r, ToTransitionColour.g, ToTransitionColour.b, alpha);
            if (alpha >= 1.0f)
            {
                instance.State = TransitionState.TransitioningIn;
                SceneManager.LoadScene(SceneTransitionTo);
                Timer = 0;

                // We need to skip a few frames to get the deltaTime to stabilise again after its loaded the scene (due to load time); this should be unnoticable anyway
                SkipFrames = 10;
            }
        }
        // Moving back in, so set the alpha from 1.0 -> 0.0
        if (instance.State == TransitionState.TransitioningIn)
        {
            float alpha = 1.0f - TransitionCurve.Evaluate(Timer / TimeToTransitionOut);
            instance.root.style.backgroundColor = new Color(ToTransitionColour.r, ToTransitionColour.g, ToTransitionColour.b, alpha);

            if (alpha <= 0)
            {
                instance.State = TransitionState.Idle;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        DoState();
    }
}
