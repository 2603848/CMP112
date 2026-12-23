using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    public PanelRenderer panel;

    public string Game;

    public SpriteRenderer FullscreenHideTransition;
    public AnimationCurve FullscreenHideTransitionCurve;

    void MoveToGame()
    {
        SceneManager.LoadScene(Game, LoadSceneMode.Single);
    }
    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Button startGame = root.Query<Button>("startgame");
        Button options = root.Query<Button>("options");
        Button exit = root.Query<Button>("exit");


        startGame.clicked += () =>
        {
            /*DOTween.To(() => FullscreenHideTransition.color,
                x => FullscreenHideTransition.color = x, 
                new Color(FullscreenHideTransition.color.r, FullscreenHideTransition.color.g, FullscreenHideTransition.color.b, 1.0f), 
                0.8f).SetEase(FullscreenHideTransitionCurve);
            */
            DOTween.To(() => 0,
                x => root.style.translate = new Vector3(-800 * x, 0, 0), 1.0f, 0.5f).SetEase(FullscreenHideTransitionCurve);

            BackgroundFader.TransitionInOut(Game, 0.5f);

            Invoke(nameof(MoveToGame), 1); 
        };

        options.clicked += () =>
        {
            Options.ToggleMenu();
        };

        exit.clicked += () =>
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif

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
