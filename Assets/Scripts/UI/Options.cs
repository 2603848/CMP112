using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

public class OptionsData
{
    float _MusicVolume;
    float _MasterVolume;
    [CreateProperty]
    public float MusicVolume
    {
        get { return _MusicVolume; }
        set { _MusicVolume = value; GameController.SetMusicVolumeImmediate(_MusicVolume); }
    }
    [CreateProperty]
    public float MasterVolume { 
        get { return _MasterVolume; }
        set { _MasterVolume = value; AudioListener.volume = _MasterVolume; }
    }
}

public class Options : MonoBehaviour
{
    OptionsData Data = new OptionsData();

    public static Options instance { get; private set; }

    public PanelRenderer panel;
    bool Displaying = false;

    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        Slider musicVolume = root.Query<Slider>("musicvolume");
        DataBinding musicBinding = new DataBinding
        {
            dataSource = Data,
            dataSourcePath = new PropertyPath("MusicVolume"),
            bindingMode = BindingMode.TwoWay
        };
        musicVolume.SetBinding("value", musicBinding);

        Slider masterVolume = root.Query<Slider>("mastervolume");
        DataBinding masterVolumeBinding = new DataBinding
        {
            dataSource = Data,
            dataSourcePath = new PropertyPath("MasterVolume"),
            bindingMode = BindingMode.TwoWay
        };
        masterVolume.SetBinding("value", masterVolumeBinding);

        Button closeButton = root.Query<Button>("close");
        closeButton.clicked += () => { ToggleMenu(); };

    }

    void Start()
    {
        // we only need one instance of this, and its going to be kept running through DontDestroyOnLoad
        if (instance)
        {
            GameObject.Destroy(this.gameObject);
            return;
        }

        // Initial values
        Data.MusicVolume = 0.5f;
        Data.MasterVolume = 1.0f;

        panel.gameObject.SetActive(false);

        instance = this;

        DontDestroyOnLoad(this.gameObject);

        panel.RegisterUIReloadCallback(OnUIReload);
    }

    public static void ToggleMenu()
    {
        instance.Displaying = !instance.Displaying;
        instance.panel.gameObject.SetActive(instance.Displaying);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

}
