using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

public class OptionsData
{
    float _MusicVolume;
    [CreateProperty]
    public float MusicVolume { 
        get { return _MusicVolume; }
        set { _MusicVolume = value; GameController.SetMusicVolumeImmediate(_MusicVolume); } }

}

public class Options : MonoBehaviour
{
    OptionsData Data = new OptionsData();

    Options instance;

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

    }
    
    void Start()
    {
        // we only need one instance of this, and its going to be kept running through DontDestroyOnLoad
        if (instance)
        {
            GameObject.Destroy(this.gameObject);
        }

        // Initial value
        Data.MusicVolume = 0.5f;

        panel.gameObject.SetActive(false);
        instance = this;
        DontDestroyOnLoad(this.gameObject);
        panel.RegisterUIReloadCallback(OnUIReload);
    }

    void ToggleMenu()
    {
        Displaying = !Displaying;
        panel.gameObject.SetActive(Displaying);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Data.MusicVolume);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

}
