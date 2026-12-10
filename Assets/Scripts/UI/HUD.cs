using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class HUDData
{
    [CreateProperty]
    public string money;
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
        DataBinding binding = new DataBinding
        {
            dataSource = data.money,
            bindingMode = BindingMode.ToTarget
        };

        money.SetBinding("text", binding);
    }


    public static void UpdateMoney(int amt)
    {
        instance.data.money = amt.ToString();

        PanelSettings p = instance.HUDPanel.panelSettings;
        instance.HUDPanel.panelSettings = null;
        instance.HUDPanel.panelSettings = p;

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
