using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;


public class WrapperController : ContainerObject
{

    public StateWrapper curentStateWrapper;

    public Transform PositionIngredient;

    public GameObject visualWrapper;

    public Sprite spriteWrapperKosong;
    public Sprite spriteWrapperDaun;
    public Sprite spriteWrapperBahan;
    public Sprite spriteWrapperWrap;

    [Header("Product")]
    public GameObject productPrefab;
    [Tooltip("Opsional. Jika kosong, hasil default adalah Tempe.")]
    public RecipeData recipe;





    public override void KlikInteract()
    {
        Debug.Log("diklik wrapper");
        // Set ingredient ke tangan pemain
        TanganPemain.instance.heldObjectIngredient = null;

        // Cek kalau tangan pemain lagi pegang sesuatu
        if (TanganPemain.instance.heldObject != null)
        {
            // tangan pemain memegang Leaves dan klik cetakan
            if (TanganPemain.instance.GetScriptHeldObject<LeavesController>() != null)
            {
                if (curentStateWrapper != StateWrapper.kosong)
                {
                    Debug.Log("Cetakan sudah diberi daun");
                    TanganPemain.instance.heldObject = null;
                    return;
                }
                else
                {
                    curentStateWrapper = StateWrapper.berdaun;
                    visualWrapper.GetComponent<SpriteRenderer>().sprite = spriteWrapperDaun;
                    TanganPemain.instance.heldObject = null;
                }
            }
            // tangan pemain memegang bowl atau wadah lain dan klik cetakan
            else if (TanganPemain.instance.GetScriptHeldObject<BowlController>() != null)
            {
                BowlController sourceContainer = TanganPemain.instance.GetScriptHeldObject<BowlController>();
                if (curentStateWrapper == StateWrapper.wrap)
                {
                    Debug.Log("Sudah di bungkus");
                    TanganPemain.instance.heldObject = null;
                    return;
                }
                if (sourceContainer.DaftarBahan.Count != 0 && sourceContainer.GetAllIngredientStateSame(sourceContainer))
                {
                    if (sourceContainer.GetIngredientbyStateIngredient(StateIngredient.mixed) == null || curentStateWrapper != StateWrapper.berdaun)
                    {
                        Debug.Log("Bahan belum tercampur sempurna, tidak bisa dipindahkan ke cetakan");
                        TanganPemain.instance.heldObject = null;
                        return;
                    }

                    // Pindahkan semua bahan dari wadah yang dipegang pemain ke cetakan
                    foreach (var bahan in sourceContainer.DaftarBahan)
                    {

                        if (ingredientLookup.ContainsKey(bahan.type))
                        {

                            ingredientLookup[bahan.type].quantity += bahan.quantity;
                        }
                        else
                        {
                            DaftarBahan.Add(bahan);
                            ingredientLookup[bahan.type] = bahan;

                        }

                        bahan.currentVisualStateIngredient = StateVisualIngredient.cetakan;
                        foreach (var visual in bahan.visualObjects)
                        {
                            visual.transform.SetParent(visualWrapper.transform);
            
                            visual.transform.position = PositionIngredient.position;
                            visual.transform.localScale = Vector3.one;
                            visual.transform.rotation = Quaternion.identity;
                            UpdateVisualIngredient(bahan);
                        }

                    }
                    sourceContainer.ClearAllIngredients();
                    curentStateWrapper = StateWrapper.berisibahan;
                    TanganPemain.instance.LepasObject();
                }
                else
                {
                    Debug.Log("yang di pegang pemain tidak valid ke cetakan");
                }

                return;
            }
        }
        else
        {
            if (curentStateWrapper == StateWrapper.berisibahan)
            {
                curentStateWrapper = StateWrapper.wrap;
                visualWrapper.GetComponent<SpriteRenderer>().sprite = spriteWrapperKosong;
                // Generate product dan mulai fermentasi
                if (GenerateProduct())
                {
                    
                ClearVisualIngredient();
                ClearAllIngredients();

                curentStateWrapper = StateWrapper.kosong;

                }
            }
            else
            {
                Debug.Log("Tidak ada bahan di cetakan, tidak bisa dibungkus");
            }
        }


    

    }


public bool GenerateProduct()
{
    // Buat product baru dari prefab
    if (productPrefab == null)
    {
        Debug.LogError("Product prefab tidak di-assign di WrapperController!");
        return false;
    }

    GameObject newProductObject = Instantiate(productPrefab, transform.position, Quaternion.identity);
    ProductController productScript = newProductObject.GetComponent<ProductController>();

    if (productScript == null)
    {
        Debug.LogError("Product prefab tidak memiliki ProductController!");
        Destroy(newProductObject);
        return false;
    }

    // Setup product data
    if (productScript.DataProduct != null)
    {
        productScript.DataProduct.productType = recipe != null ? recipe.hasilProduct : ProductType.Tempe;
        productScript.sellPrice = recipe != null ? recipe.hargaJual : productScript.sellPrice;
    }
    else
    {
        Debug.LogError("ProductScript.DataProduct adalah null! Pastikan prefab sudah di-setup dengan benar");
        Destroy(newProductObject);
        return false;
    }

    if (ProductManager.instance != null)
    {
        ProductManager.instance.AddProduct(productScript);
    }
    else
    {
        Debug.LogError("ProductManager.instance adalah null!");
        Destroy(newProductObject);
        return false;
    }


    FermentationRack availableRack = GetAvailableRack();
    if (availableRack != null && availableRack.GetDataSlotEmpty() != null)
    {

        DataSlot EmptySlot = availableRack.GetDataSlotEmpty();

        EmptySlot.currentProduct = productScript;
        EmptySlot.currentstateSlotRak = StateSlotRak.Occupied;
        newProductObject.transform.position = EmptySlot.PosisiProduct.position;
        newProductObject.transform.SetParent(EmptySlot.PosisiProduct);

        Debug.Log("Product berhasil dibuat dan ditempatkan di rak");
        // newProductObject.GetComponent<SpriteRenderer>().sortingOrder += 1;

        productScript.DataProduct.lokasiProduct = ProductLocation.OnRack;
        productScript.UpdateSprite();
    }
    else
    {
        Debug.Log("rak penuh");
        // Tidak ada rak kosong, product tetap di wrapper tapi fermentasi tetap berjalan
        newProductObject.transform.SetParent(PositionIngredient);
        newProductObject.transform.position = PositionIngredient.position;
        productScript.DataProduct.lokasiProduct = ProductLocation.InWrapper;
        productScript.UpdateSprite();
    }
    // Coba tempatkan di rak




    productScript.StartFermentation();


    // if (availableRack != null)
    // {
    //     PlaceProductInRack(newProductObject, productScript, availableRack);
    //     ResetWrapper();

    // }
    // else
    // {
    //     // Tidak ada rak kosong, product tetap di wrapper tapi fermentasi tetap berjalan
    //     Debug.Log("Tidak ada slot rak tersedia, product tetap berada dalam state fermentasi tapi belum ditempatkan");
    //     newProductObject.transform.SetParent(transform);
    //     newProductObject.transform.localPosition = Vector3.zero;
    // }

    // Reset wrapper state
    return true;
}

private FermentationRack GetAvailableRack()
{
    // Gunakan RackManager singleton jika tersedia

    if (RackManager.instance != null)
    {

        return RackManager.instance.GetRackTersedia();
    }
    else
    {
        Debug.LogWarning("RackManager tidak ditemukan di scene");
        return null;
    }
}

private void PlaceProductInRack(GameObject productObject, ProductController productScript, FermentationRack rack)
{
    // Dapatkan slot kosong di rak
    DataSlot emptySlot = rack.GetDataSlotEmpty();

    if (emptySlot != null)
    {
        // Tempatkan product di slot
        productObject.transform.SetParent(emptySlot.PosisiProduct);
        productObject.transform.position = emptySlot.PosisiProduct.position;
        productObject.transform.rotation = emptySlot.PosisiProduct.rotation;

        // Update slot data
        emptySlot.currentProduct = productScript;
        emptySlot.currentstateSlotRak = StateSlotRak.Occupied;

        Debug.Log($"Product berhasil ditempatkan di rak slot");
    }
}

private void ResetWrapper()
{
    curentStateWrapper = StateWrapper.kosong;
    visualWrapper.GetComponent<SpriteRenderer>().sprite = spriteWrapperKosong;
    DaftarBahan.Clear();
    ingredientLookup.Clear();
    Debug.Log("Cetakan direset ke state kosong");
}

public Sprite GetSpriteWrapper(StateWrapper stateWrapper)
{
    switch (stateWrapper)
    {
        case StateWrapper.kosong:
            return spriteWrapperKosong;
        case StateWrapper.berdaun:
            return spriteWrapperDaun;
        case StateWrapper.berisibahan:
            return spriteWrapperBahan;
        default:
            return spriteWrapperKosong;
    }

}

}
