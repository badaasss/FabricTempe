using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;


[System.Serializable]

public class ProductData
{
    public ProductType productType;

    public StateProduct kondisiProduct;
    public ProductLocation lokasiProduct;

    public float currentFermentTime;
    public int FermentationDurasi;

    
    [Header("Sprite Cetakan")]
    public Sprite wrapSprite;
    public Sprite wrapReady;
    public Sprite wrapBusuk;

    [Header("Sprite Rak")]
     public Sprite busuk;
     public Sprite segar;
     public Sprite ready;


}

public class ProductController : InteractableObjet
{
    public ProductData DataProduct;
    public SpriteRenderer ProductSprite;
    [Header("Inventory")]
    [Min(0)] public int sellPrice = 25;

    private void Update()
    {
        // Jika sedang fermentasi, kurangi timer
        if (DataProduct.kondisiProduct == StateProduct.fermenting)
        {
            DataProduct.currentFermentTime += Time.deltaTime;

            // Debug waktu
            if (DataProduct.currentFermentTime % 10f < Time.deltaTime)
            {
                Debug.Log($"Fermentasi berjalan: {Mathf.Ceil(DataProduct.currentFermentTime)} / {DataProduct.FermentationDurasi} detik");
            }

            // Cek apakah fermentasi selesai
            if (DataProduct.currentFermentTime >= DataProduct.FermentationDurasi)
            {
                FinishFermentation();
            }
        }
    }


    public override void KlikInteract()
    {

        Debug.Log("Product di klik"+ DataProduct.productType);

        if (DataProduct.kondisiProduct == StateProduct.complete)
        {
            CollectToInventory();
            return;
        }

        if (DataProduct.lokasiProduct == ProductLocation.InWrapper && RackManager.instance != null && RackManager.instance.GetRackTersedia() != null)
        {
            FermentationRack RackTersedia = RackManager.instance.GetRackTersedia();
            if (RackTersedia.GetDataSlotEmpty()!= null)
            {
                
            DataSlot SlotKosong = RackTersedia.GetDataSlotEmpty();

            DataProduct.lokasiProduct = ProductLocation.OnRack;
            SlotKosong.currentProduct = this;
            transform.position = SlotKosong.PosisiProduct.position;
            transform.SetParent(SlotKosong.PosisiProduct);

            UpdateSprite();
            SlotKosong.currentstateSlotRak = StateSlotRak.Occupied;

            // pindah product ke slot rak yang kosong
            
            }
            else
            {
                Debug.LogWarning("Rak tersedia namun semua slot kosong");
            }
        }

        
    }

public void UpdateSprite()
{
    if (DataProduct.lokasiProduct == ProductLocation.InWrapper)
    {
        switch (DataProduct.kondisiProduct)
        {
            case StateProduct.fermenting:
                ProductSprite.sprite = DataProduct.wrapSprite;
                break;

            case StateProduct.complete:
               ProductSprite.sprite = DataProduct.wrapReady;
                break;

            case StateProduct.busuk:
                ProductSprite.sprite = DataProduct.wrapBusuk;
                break;
        }
    }
    else if (DataProduct.lokasiProduct == ProductLocation.OnRack)
    {
        switch (DataProduct.kondisiProduct)
        {
            case StateProduct.fermenting:
                ProductSprite.sprite = DataProduct.segar;
                break;

            case StateProduct.complete:
                ProductSprite.sprite = DataProduct.ready;
                break;

            case StateProduct.busuk:
                ProductSprite.sprite = DataProduct.busuk;
                break;
        }
    }
}


    public void StartFermentation()
    {
        DataProduct.currentFermentTime = 0;
        DataProduct.kondisiProduct = StateProduct.fermenting;
        UpdateSprite();
 }

    public void FinishFermentation()
    {
        DataProduct.kondisiProduct = StateProduct.complete;
        UpdateSprite();
        Debug.Log($"Fermentasi selesai untuk {DataProduct.productType}!");
    }

    public bool CollectToInventory()
    {
        if (DataProduct.kondisiProduct != StateProduct.complete || InventoryManager.instance == null)
            return false;

        ItemType itemType = DataProduct.productType == ProductType.Tape ? ItemType.Tape : ItemType.Tempe;
        if (!InventoryManager.instance.AddItem(itemType, 1, sellPrice)) return false;

        if (RackManager.instance != null) RackManager.instance.ReleaseProductSlot(this);
        ProductManager.instance?.RemoveProduct(this);
        DataProduct.lokasiProduct = ProductLocation.InInventory;
        Destroy(gameObject);
        return true;
    }
}
