using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class Item
{
    public string id;
    public ItemType type;
    public int quantity;
    public int pricePerUnit;

    public Item(ItemType type, int qty = 1, int price = 0)
    {
        id = Guid.NewGuid().ToString();
        this.type = type;
        quantity = qty;
        pricePerUnit = price;
    }

    public bool IsProduct => InventoryManager.ProductTypes.Contains(type);
    public bool IsIngredient => !IsProduct;
    public int GetTotalValue() => quantity * pricePerUnit;
    public string GetItemName() => type.ToString();
    public Sprite GetIcon() => InventoryManager.instance?.GetItemData(type)?.icon;
}

public class InventoryManager : MonoBehaviour
{
    public static readonly List<ItemType> ProductTypes = new List<ItemType>
    {
        ItemType.Tempe,
        ItemType.Tape
    };

    [SerializeField, Min(1)] private int maxSlots = 12;
    [SerializeField] private List<Item> items = new List<Item>();
    [SerializeField] private ItemDatabase itemDatabase;

    public static InventoryManager instance;
    public event Action InventoryChanged;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start() => UpdateUI();

    public bool AddItem(ItemType type, int quantity = 1, int price = 0)
    {
        if (quantity <= 0) return false;
        if (price <= 0 && itemDatabase != null)
        {
            ItemData itemData = itemDatabase.Get(type);
            if (itemData != null) price = itemData.defaultSellPrice;
        }
        Item existing = items.FirstOrDefault(i => i.type == type);

        if (existing != null)
        {
            existing.quantity += quantity;
            if (price > 0) existing.pricePerUnit = price;
        }
        else
        {
            if (items.Count >= maxSlots) return false;
            items.Add(new Item(type, quantity, price));
        }

        UpdateUI();
        return true;
    }

    public bool RemoveItem(ItemType type, int quantity = 1)
    {
        if (quantity <= 0) return false;
        Item item = items.FirstOrDefault(i => i.type == type);
        if (item == null || item.quantity < quantity) return false;

        item.quantity -= quantity;
        if (item.quantity == 0) items.Remove(item);
        UpdateUI();
        return true;
    }

    public int GetItemCount(ItemType type) => items.FirstOrDefault(i => i.type == type)?.quantity ?? 0;
    public bool HasEnoughIngredient(ItemType type, int amount) => amount >= 0 && GetItemCount(type) >= amount;
    public int GetTotalValue() => items.Sum(i => i.GetTotalValue());
    public List<Item> GetIngredients() => items.Where(i => !ProductTypes.Contains(i.type)).ToList();
    public List<Item> GetProducts() => items.Where(i => ProductTypes.Contains(i.type)).ToList();

    public void SellAllProducts()
    {
        List<Item> products = GetProducts();
        int soldQuantity = products.Sum(p => p.quantity);
        int totalCoins = products.Sum(p => p.GetTotalValue());
        if (soldQuantity == 0) return;

        items.RemoveAll(i => ProductTypes.Contains(i.type));
        PlayerManager.instance?.AddCoins(totalCoins);
        DayManager.instance?.CompleteOrders(soldQuantity);
        UpdateUI();
    }

    public bool SellItem(ItemType type, int quantity)
    {
        if (!ProductTypes.Contains(type) || quantity <= 0) return false;

        Item item = items.FirstOrDefault(i => i.type == type);
        if (item == null || item.quantity < quantity) return false;

        int totalCoins = item.pricePerUnit * quantity;
        item.quantity -= quantity;
        if (item.quantity == 0) items.Remove(item);

        PlayerManager.instance?.AddCoins(totalCoins);
        DayManager.instance?.CompleteOrders(quantity);
        UpdateUI();
        return true;
    }

    public List<Item> GetItems() => items;
    public int GetUsedSlots() => items.Count;
    public int GetMaxSlots() => maxSlots;
    public int GetEmptySlots() => maxSlots - items.Count;

    public void UpgradeSlots(int amount)
    {
        if (amount <= 0) return;
        maxSlots += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        InventoryChanged?.Invoke();
        InventoryUiManager.instance?.RefreshDisplay(items, maxSlots);
    }

    public ItemData GetItemData(ItemType type) => itemDatabase?.Get(type);
}
