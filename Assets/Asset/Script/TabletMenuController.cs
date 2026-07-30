using UnityEngine;
using UnityEngine.UI;


public class TabletMenuController : MonoBehaviour
{
    [Header("Menu Buttons")]
    [SerializeField] private Button questButton;
    [SerializeField] private Button tabletButton;
    [SerializeField] private Button inventoryButton;
    [SerializeField] private Button storeButton;
    [SerializeField] private Button settingButton;

    [Header("Menu Panels")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private GameObject tabletPanel;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject storePanel;
    [SerializeField] private GameObject settingPanel;

    [Header("Initial Menu")]
    [SerializeField] private bool openInventoryOnStart = true;

    private void Awake()
    {
        questButton?.onClick.AddListener(OpenQuest);
        inventoryButton?.onClick.AddListener(OpenInventory);
        tabletButton?.onClick.AddListener(OpenTablet);
        storeButton?.onClick.AddListener(OpenStore);
        settingButton?.onClick.AddListener(OpenSetting);
    }

    private void Start()
    {
        if (openInventoryOnStart) 
            OpenMenu(inventoryPanel, "Inventory", true);
    }

    private void OnDestroy()
    {
        questButton?.onClick.RemoveListener(OpenQuest);
        inventoryButton?.onClick.RemoveListener(OpenInventory);
        tabletButton?.onClick.RemoveListener(OpenTablet);
        storeButton?.onClick.RemoveListener(OpenStore);
        settingButton?.onClick.RemoveListener(OpenSetting);
    }

    public void OpenQuest() => OpenMenu(questPanel, "Quest");
    public void OpenInventory() => OpenMenu(inventoryPanel, "Inventory");
    public void OpenTablet() => OpenMenu(tabletPanel, "Tablet");
    public void OpenStore() => OpenMenu(storePanel, "Store");
    public void OpenSetting() => OpenMenu(settingPanel, "Setting");

    private void OpenMenu(
        GameObject targetPanel,
        string menuName,
        bool forceOpen = false)
    {
        if (targetPanel == null)
        {
            Debug.LogWarning($"TabletMenuController: panel {menuName} belum dihubungkan.");
            return;
        }

        bool shouldOpen = forceOpen || !targetPanel.activeSelf;

        SetPanelActive(questPanel, targetPanel, shouldOpen);
        SetPanelActive(tabletPanel, targetPanel, shouldOpen);
        SetPanelActive(inventoryPanel, targetPanel, shouldOpen);
        SetPanelActive(storePanel, targetPanel, shouldOpen);
        SetPanelActive(settingPanel, targetPanel, shouldOpen);
    }

    private static void SetPanelActive(
        GameObject panel,
        GameObject targetPanel,
        bool shouldOpen)
    {
        if (panel != null)
            panel.SetActive(panel == targetPanel && shouldOpen);
    }
}
