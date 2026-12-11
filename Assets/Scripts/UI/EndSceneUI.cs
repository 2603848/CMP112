using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class EndSceneUI : MonoBehaviour
{

    public PanelRenderer panel;

    public SceneAsset MainMenu;

    public SpriteRenderer FullscreenHideTransition;
    public AnimationCurve FullscreenHideTransitionCurve;


    void MoveToMainMenu()
    {
        SceneManager.LoadScene(MainMenu.name, LoadSceneMode.Single);
    }

    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Button b = root.Query<Button>("restartbutton");

        b.clicked += () =>
        {

            DOTween.To(() => FullscreenHideTransition.color,
                x => FullscreenHideTransition.color = x,
                new Color(FullscreenHideTransition.color.r, FullscreenHideTransition.color.g, FullscreenHideTransition.color.b, 1.0f),
                0.8f).SetEase(FullscreenHideTransitionCurve);

            DOTween.To(() => 0,
                x => root.style.translate = new Vector3(1200 * x, 0, 0), 1.0f, 0.5f).SetEase(FullscreenHideTransitionCurve);

            Invoke(nameof(MoveToMainMenu), 1);
        };
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panel.RegisterUIReloadCallback(OnUIReload);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
