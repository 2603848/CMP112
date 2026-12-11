using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    public PanelRenderer panel;

    public SceneAsset Game;

    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Button startGame = root.Query<Button>("startgame");
        Button options = root.Query<Button>("options");
        Button exit = root.Query<Button>("exit");

        startGame.clicked += () =>
        {
            SceneManager.LoadScene(Game.name, LoadSceneMode.Single);
        };

        options.clicked += () =>
        {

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
        panel.RegisterUIReloadCallback(OnUIReload);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
