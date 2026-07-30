using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class InventoryUiManager : MonoBehaviour
{
    [SerializeField] private Transform itemsContainer;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private TMP_Text slotCountText;
    [SerializeField] private TMP_Text totalValueText;
    [SerializeField] private Button sellAllButton;
    [SerializeField] private GameObject InventoryPanel;


    public static InventoryUiManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (sellAllButton == null)
        {
            sellAllButton = GetComponent<Button>();
            if (sellAllButton == null) sellAllButton = gameObject.AddComponent<Button>();
            sellAllButton.targetGraphic = GetComponent<Graphic>();
        }
        sellAllButton.onClick.AddListener(OnSellAllClicked);
    }

    private void Start()
    {
        if (InventoryManager.instance != null)
            RefreshDisplay(InventoryManager.instance.GetItems(), InventoryManager.instance.GetMaxSlots());
    }

    private void OnDestroy()
    {
        if (sellAllButton != null) sellAllButton.onClick.RemoveListener(OnSellAllClicked);
    }

    public void RefreshDisplay(List<Item> items, int maxSlots)
    {
        if (slotCountText != null)
        {
            string summary = string.Join("  ", items.Select(item => $"{item.GetItemName()} x{item.quantity}"));
            slotCountText.text = string.IsNullOrEmpty(summary)
                ? $"0/{maxSlots}"
                : $"{items.Count}/{maxSlots}";
        }
        if (totalValueText != null)
        {
            Item firstItem = items.FirstOrDefault();
            int unitPrice = firstItem?.pricePerUnit ?? 0;
            totalValueText.text = $"{unitPrice}";
        }
        if (itemsContainer == null || itemPrefab == null) return;

        foreach (Transform child in itemsContainer) Destroy(child.gameObject);

        foreach (Item item in items)
        {
            GameObject card = Instantiate(itemPrefab, itemsContainer);
            card.GetComponent<InventoryItemUI>()?.Setup(item);
        }

        for (int i = items.Count; i < maxSlots; i++)
        {
            GameObject card = Instantiate(itemPrefab, itemsContainer);
            card.GetComponent<InventoryItemUI>()?.SetupEmpty();
        }
    }

    public void ToggleInventoryPanel()
    {
        if (InventoryPanel != null)
            InventoryPanel.SetActive(!InventoryPanel.activeSelf);
    }

    private void OnSellAllClicked() => InventoryManager.instance?.SellAllProducts();
}
