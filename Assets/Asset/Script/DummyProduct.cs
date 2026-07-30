using UnityEngine;

public class DummyProduct : MonoBehaviour
{
    private InventoryManager inventoryManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryManager = InventoryManager.instance;
        
    }

    // Update is called once per frame
   public void showProducts()
    {
        Debug.Log("Showing products in inventory:");
        ItemData product=inventoryManager.GetItemData(ItemType.Tempe);
        Debug.Log("Tempe: " + product.defaultSellPrice);
    }
}
