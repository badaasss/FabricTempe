using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDetailPanel : MonoBehaviour
{
    public static InventoryDetailPanel instance;

    [Header("Panel")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private Image itemImage;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text ownedQuantityText;
    [SerializeField] private TMP_Text sellQuantityText;
    [SerializeField] private TMP_Text totalPriceText;

    [Header("Buttons")]
    [SerializeField] private Button increaseButton;
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button sellButton;
    // [SerializeField] private Button cancelButton;
    [SerializeField] private Button closeButton;

    [Header("Item Data Assets")]
    [SerializeField] private ItemDatabase itemDatabase;

    private Item selectedItem;
    private int sellQuantity = 1;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        increaseButton?.onClick.AddListener(IncreaseQuantity);
        decreaseButton?.onClick.AddListener(DecreaseQuantity);
        sellButton?.onClick.AddListener(SellSelected);
        
        closeButton?.onClick.AddListener(Close);
        Close();
    }

    private void OnDestroy()
    {
        increaseButton?.onClick.RemoveListener(IncreaseQuantity);
        decreaseButton?.onClick.RemoveListener(DecreaseQuantity);
        sellButton?.onClick.RemoveListener(SellSelected);
        
        closeButton?.onClick.RemoveListener(Close);
    }

    public void Open(Item item)
    {
        if (item == null) return;
        selectedItem = item;
        sellQuantity = 1;
        if (panel != null) panel.SetActive(true);
        Refresh();
    }

    public void Close()
    {
        selectedItem = null;
        if (panel != null) panel.SetActive(false);
    }

    public void IncreaseQuantity()
    {
        if (selectedItem == null) return;
        sellQuantity = Mathf.Min(sellQuantity + 1, selectedItem.quantity);
        Refresh();
    }

    public void DecreaseQuantity()
    {
        sellQuantity = Mathf.Max(1, sellQuantity - 1);
        Refresh();
    }

    public void SellSelected()
    {
        if (selectedItem == null || !selectedItem.IsProduct) return;
        if (InventoryManager.instance != null &&
            InventoryManager.instance.SellItem(selectedItem.type, sellQuantity))
        {
            Close();
        }
    }

    private void Refresh()
    {
        if (selectedItem == null) return;
        ItemData itemData = itemDatabase != null ? itemDatabase.Get(selectedItem.type) : null;
        string displayName = itemData != null && !string.IsNullOrWhiteSpace(itemData.displayName)
            ? itemData.displayName
            : selectedItem.GetItemName();

        if (itemNameText != null) itemNameText.text = displayName;
        if (descriptionText != null)
            descriptionText.text = itemData != null ? itemData.description : string.Empty;
        if (itemImage != null)
        {
            itemImage.sprite = itemData != null ? itemData.icon : null;
            itemImage.enabled = itemImage.sprite != null;
        }
        if (ownedQuantityText != null) ownedQuantityText.text = $"{selectedItem.quantity}";
        if (sellQuantityText != null) sellQuantityText.text = sellQuantity.ToString();
        if (totalPriceText != null)
            totalPriceText.text = $"{selectedItem.pricePerUnit * sellQuantity}";

        if (increaseButton != null) increaseButton.interactable = sellQuantity < selectedItem.quantity;
        if (decreaseButton != null) decreaseButton.interactable = sellQuantity > 1;
        if (sellButton != null) sellButton.interactable = selectedItem.IsProduct;
    }
}
