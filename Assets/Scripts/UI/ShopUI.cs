using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ShopUI : MonoBehaviour
{

    public VisualTreeAsset BuyingNewTowerAsset;

    public PanelRenderer Panel;

    public VisualTreeAsset SingleTowerBuyElement;
    public VisualTreeAsset ShopRowElement;

    bool ShopUIOpen = false;

    // Current Slot we are rendering
    Slot rendering;

    void HideUIElements()
    {
        Panel.gameObject.SetActive(false);
        ShopUIOpen = false;
    }
    void OpenShopUI(Slot s)
    {
        StartCoroutine(ShowUI(s.GetTower(), s));
    }

    // Callback for PanelRenderer; this is here as we can't(? I think?) get the VisualElement root otherwise
    void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        GenerateTowerBuyOptions(rendering, root);
    }    
    void Buy(Tower toBuy, Slot slot)
    {
        if (Player.CanPay(toBuy.cost))
        {
            Player.Pay(toBuy.cost);

            GameObject spawned = GameObject.Instantiate(toBuy.gameObject);
            slot.Assign(spawned.GetComponent<Tower>());
        }
    }

    void GenerateTowerBuyOptions(Slot s, VisualElement root)
    {
        //https://docs.unity3d.com/6000.2/Documentation/Manual/UIE-UQuery.html
        VisualElement shopParent = root.Query<VisualElement>("ShopParent");
        shopParent.Clear();

        // Outer loop: rows,
        // inner loop: columns
        for (int i = 0; i < (s.GetAvailableTowers().Length+1/2); i += 2)
        {
            VisualElement row = ShopRowElement.Instantiate();
            VisualElement rowStart = row.Query("row");
            rowStart.Clear();
            
            // 2 elements for each row
            for (int j = i; j < i + 2; j++)
            {
                // case for odd number of towers present
                if (j >= s.GetAvailableTowers().Length)
                    break;

                // Instantiate buy elements
                VisualElement columnSingleElement = SingleTowerBuyElement.Instantiate();

                columnSingleElement.style.flexGrow = 1;

                // get property selectors
                UnityEngine.UIElements.Image imElement = columnSingleElement.Query<UnityEngine.UIElements.Image>("image");
                UnityEngine.UIElements.Label nameElement = columnSingleElement.Query<UnityEngine.UIElements.Label>("name");
                UnityEngine.UIElements.Label costElement = columnSingleElement.Query<UnityEngine.UIElements.Label>("cost");
                UnityEngine.UIElements.Button button = columnSingleElement.Query<UnityEngine.UIElements.Button>("buy");

                GameObject toSpawn = s.GetAvailableTowers()[j];
                Tower tower = toSpawn.gameObject.GetComponent<Tower>();

                Sprite spr = tower.sprite;
                string name = tower.Name;
                int cost = tower.cost;

                imElement.sprite = spr;
                nameElement.text = name;
                costElement.text = cost.ToString();

                // button callback
                button.clicked += () => {
                    Buy(tower, s);
                    HideUIElements();
                };
                // odd number of towers available: set the last one to 50% size 
                if (j == s.GetAvailableTowers().Length - 1 && s.GetAvailableTowers().Length % 2 != 0)
                {
                    columnSingleElement.style.flexGrow = 0.5f;
                }

                rowStart.Add(columnSingleElement);
            }
            shopParent.Add(row);
        }

        // Close UI button callback
        UnityEngine.UIElements.Button closeButton = root.Query<UnityEngine.UIElements.Button>("closeui");
        closeButton.clicked += () =>
        {
            HideUIElements();
        };

    }

    IEnumerator ShowUI(Tower currentTower, Slot clickedOn)
    {
        HideUIElements();
        if (currentTower == null)
        {
            ShopUIOpen = true;

            // callback OnGuiReload is the only way to get into the VisualElement tree, so that's where the actual building of the UI happens
            rendering = clickedOn;
            Panel.visualTreeAsset = BuyingNewTowerAsset;
            
            // if the mouse is placed over a button as the UI loads, that button is immediately pressed
            // Might be possible to find a better solution to this?
            yield return new WaitForEndOfFrame();
            
            // okay this looks weird but:
            // https://docs.unity.com/en-us/engine/6000.5/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component
            // "If you assign or change the PanelSettings or VisualTreeAsset properties, the Panel Renderer marks itself as dirty and reloads the UI"
            // seems to be the only way to force a reload
            PanelSettings p = Panel.panelSettings;
            Panel.panelSettings = null;
            Panel.panelSettings = p;

            Panel.gameObject.SetActive(true);

        }
        yield return null;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HideUIElements();
        Panel.RegisterUIReloadCallback(OnUIReload);
    }

    // Update is called once per frame
    void Update()
    {
        if (ShopUIOpen == false)
        { 
            if (Input.GetMouseButtonDown(0))
            {
                foreach (Slot s in Player.slots)
                {
                    Bounds b = s.GetBounds();
                    Vector2 point = Camera.main.ScreenToWorldPoint(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
                    if (s.GetBounds().Contains(point))
                    {
                        OpenShopUI(s);
                    }
                }
            }
        }
    }
}
