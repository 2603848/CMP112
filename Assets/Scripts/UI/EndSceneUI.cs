using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class EndSceneUI : MonoBehaviour
{

    public PanelRenderer panel;

    public SceneAsset MainMenu;

    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Button b = root.Query<Button>("restartbutton");

        b.clicked += () =>
        {
            BackgroundFader.TransitionInOut(MainMenu, 0.5f);

        };
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1.0f;
        panel.RegisterUIReloadCallback(OnUIReload); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
