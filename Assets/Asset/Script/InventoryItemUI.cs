using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Image icon;
    [SerializeField] private GameObject emptyVisual;
    [SerializeField] private Button selectButton;
    private Item currentItem;

    private void Awake()
    {
        if (selectButton == null) selectButton = GetComponent<Button>();
        if (selectButton != null) selectButton.onClick.AddListener(OpenDetail);
    }

    private void OnDestroy()
    {
        if (selectButton != null) selectButton.onClick.RemoveListener(OpenDetail);
    }

    public void Setup(Item item)
    {
        if (item == null) return;

        currentItem = item;
        if (emptyVisual != null) emptyVisual.SetActive(false);
        if (quantityText != null) quantityText.text = $"x{item.quantity}";
        if (priceText != null) priceText.text = $"x{item.pricePerUnit}";
        if (icon != null)
        {
            icon.sprite = item.GetIcon();
            icon.enabled = icon.sprite != null;
        }
        if (selectButton != null) selectButton.interactable = true;
    }

    public void SetupEmpty()
    {
        currentItem = null;
        if (emptyVisual != null) emptyVisual.SetActive(true);
        if (quantityText != null) quantityText.text = string.Empty;
        if (priceText != null) priceText.text = string.Empty;
        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }
        if (selectButton != null) selectButton.interactable = false;
    }

    public void OpenDetail()
    {
        Debug.Log($"Opening detail for item: {currentItem?.GetItemName() ?? "None"}");
        if (currentItem != null) InventoryDetailPanel.instance?.Open(currentItem);
    }
}
