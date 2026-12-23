using DG.Tweening;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class GameController : MonoBehaviour
{
    public enum State
    { 
        Setup,
        Wave,
        Loss
    }



    public WaveSpawner waveSpawner;
    public Spawner starSpawner;

    static GameController instance;

    public PanelRenderer SetupPhaseUI;

    float Timescale = 1.0f;

    float musicVolumeLocal = 0.0f;
    float musicVolumeGlobal = 1.0f;

    int currentWave = 0;

    public string LossScreen;
    public string WinScreen;


    State state;

    public AudioSource music;

    public Cat cat;

    public static State GameState
    {
        get
        {
            return instance.state;
        }
        private set
        {
            SetState(value);
        }
    }
    public static int GetWaveNumber()
    {
        return instance.currentWave;
    }
    public static void SetTimescale(float timescale)
    {
        DOTween.defaultTimeScaleIndependent = true;
        DOTween.To(() => instance.Timescale,
             x => instance.Timescale = x, timescale, 0.5f).SetEase(Ease.InOutCubic);
    }

    public static void StartWave()
    {
        SetState(State.Wave);
        instance.waveSpawner.StartWave();
    }

    public static void EndWave()
    {
        instance.currentWave++;
        if (instance.currentWave >= instance.waveSpawner.GetNumWaves())
        {
            GoToWinScreen();
        }
        SetState(State.Setup);
    }
    public static void GoToWinScreen()
    {
        DOTween.KillAll();
        Time.timeScale = 1.0f;
        instance.Timescale = 1.0f;

        BackgroundFader.TransitionInOut(instance.WinScreen,0.5f);
    }
    public static void Lose()
    {
        SetState(GameController.State.Loss);
    }
    void GoToLossScreen()
    {
        DOTween.KillAll();
        Time.timeScale = 1.0f;
        instance.Timescale = 1.0f;

        BackgroundFader.TransitionInOut(instance.LossScreen, 0.5f);
    }
    // Sets the music volume immediately, no tweening
    public static void SetMusicVolumeImmediate(float toVolume)
    {
        if (instance)
        {
            instance.musicVolumeGlobal = toVolume;
            instance.musicVolumeLocal = toVolume;
        }
    }
    // Sets the music volume as a tweened property over 0.5s
    static void SetMusicVolume(float toVolume)
    {
        // Set the total volume scaled by the global music volume
        toVolume *= instance.musicVolumeGlobal;

        DOTween.defaultTimeScaleIndependent = true;

        // Tween music from the current level to toVolume
        DOTween.To(() => instance.musicVolumeLocal,
        x => instance.musicVolumeLocal = x, toVolume, 0.5f).SetEase(Ease.InOutCubic);
    }

    static void SetState(State _state)
    {
        instance.state = _state;

        if (GameState == State.Setup)
        {
            // show UI for the start wave button
            instance.SetupPhaseUI.gameObject.SetActive(true);
            // Toggle the snowflakes to stop spawning
            instance.starSpawner.ToggleSpawning(false);

            // Clear all enemy objects by doing their total health in damage
            foreach (GameObject g in GameObject.FindGameObjectsWithTag("TeamEnemy"))
            {
                IHasHealth healthComponent = g.GetComponent<IHasHealth>();
                if (healthComponent != null)
                    healthComponent.Damage(healthComponent.GetHealth());
            }
            // Fade music out; pause game
            SetMusicVolume(0.0f);
            SetTimescale(0);
        }
        if (GameState == State.Wave)
        {
            // hide UI for the start wave button
            instance.SetupPhaseUI.gameObject.SetActive(false);
            // Toggle the snowflakes to start spawning again
            instance.starSpawner.ToggleSpawning(true);
            
            if (instance.music.isPlaying == false)
                instance.music.Play();

            // Fade music in, unpause game
            SetMusicVolume(1.0f);
            SetTimescale(1.0f);

            // trigger cat move in
            instance.cat.TriggerWalkIn();
        }
        if (GameState == State.Loss)
        {
            instance.Invoke(nameof(GoToLossScreen), 0.5f);
        }
    }
    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        UnityEngine.UIElements.Button button = root.Query<UnityEngine.UIElements.Button>("startround");
        
        // register callback to start wave and disable this UI for now
        button.clicked += () => {
            StartWave();
            SetupPhaseUI.gameObject.SetActive(false);
        };
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        // Initialise the WaveSpawner with a seed
        instance.waveSpawner.GenerateWave(12345);

        GameState = State.Setup;

        SetupPhaseUI.RegisterUIReloadCallback(OnUIReload);

    }

    // Update is called once per frame
    void Update()
    {
        Time.timeScale = Timescale;

        music.volume = instance.musicVolumeLocal;
    }
}
