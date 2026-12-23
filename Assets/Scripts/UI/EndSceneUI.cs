using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class EndSceneUI : MonoBehaviour
{

    public PanelRenderer panel;

    public string MainMenu;

    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Button b = root.Query<Button>("restartbutton");

        // Transitions back to the main menu
        b.clicked += () =>
        {
            BackgroundFader.TransitionInOut(MainMenu, 0.5f);

        };
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // TImescale is potentially different; this object will only ever be created in an endscene, so we can set it to 1.0 safely
        Time.timeScale = 1.0f;
        panel.RegisterUIReloadCallback(OnUIReload); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
