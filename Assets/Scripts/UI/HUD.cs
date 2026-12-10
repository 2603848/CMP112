using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class HUDData
{
    [CreateProperty]
    public string money;

    [CreateProperty]
    public float waveProgress;
}


public class HUD : MonoBehaviour
{
    HUDData data = new HUDData();

    static HUD instance;

    public PanelRenderer HUDPanel;

    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        // https://docs.unity.com/en-us/engine/6000.6/manual/best-practice-guides/bpg-uiad-index/data-binding
        Label money = root.Query<Label>("money");
        DataBinding moneyBinding = new DataBinding
        {
            // dataSource points to the instance of the class
            dataSource = data,
            // and datasourcepath points to the name of the member in that class
            dataSourcePath = new PropertyPath("money"),
            bindingMode = BindingMode.ToTarget
        };
        money.SetBinding("text", moneyBinding);


        ProgressBar waveProgress = root.Query<ProgressBar>("waveprogress");
        DataBinding progressBinding = new DataBinding
        {
            dataSource = instance.data,
            dataSourcePath = new PropertyPath("waveProgress"),
            bindingMode = BindingMode.ToTarget
        };
        waveProgress.SetBinding("value", progressBinding);

    }

    public static void UpdateWaveProgress(float amt)
    {
        instance.data.waveProgress = Mathf.Clamp(amt * 100,0,100);
    }
    public static void UpdateMoney(int amt)
    {
        instance.data.money = amt.ToString();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance != null)
        {
            Debug.LogError("Multiple instances of HUD.");
        }
        instance = this;

        HUDPanel.RegisterUIReloadCallback(OnUIReload);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
