using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class IngredientData
{
    public IngredientType type;
    public int quantity;
    public StateIngredient currentStateIngredient;

    public StateVisualIngredient currentVisualStateIngredient;
    public List<GameObject> visualObjects; // List visual placeholder sprites

    public IngredientData(IngredientType type, int quantity = 1)
    {
        this.type = type;
        this.quantity = quantity;
        this.currentStateIngredient = StateIngredient.raw;
        this.currentVisualStateIngredient = StateVisualIngredient.raw;
        this.visualObjects = new List<GameObject>();
    }
}

public class ContainerObject : InteractIngredient
{
    public List<IngredientData> DaftarBahan = new List<IngredientData>();

    // Dictionary untuk quick lookup
    public Dictionary<IngredientType, IngredientData> ingredientLookup = new Dictionary<IngredientType, IngredientData>();

    [Header("Visual Settings")]
    public Vector3 offsetRange = new Vector3(0.20f, 0.20f, 0.20f); // Range random offset untuk visual
    public int sortingOrderOffset = 1; // Offset sorting order dari container

    public int maxIngredients;

    private void Awake()
    {

        // Initialize lookup dictionary
        foreach (var data in DaftarBahan)
        {
            if (!ingredientLookup.ContainsKey(data.type))
            {
                ingredientLookup[data.type] = data;
            }
        }
    }
    /// Menambahkan ingredient ke dalam container ini (Bowl, Kukusan, dll)
    public void MoveVisualIngredient(IngredientObject ingredient = null)
    { 
        StateIngredient firstState = DaftarBahan[0].currentStateIngredient;
        for (int i = 0; i < DaftarBahan.Count; i++)
        {
            if (DaftarBahan[i].visualObjects == null)
                continue;
            foreach (DataBahan bahan in IngredientManager.Instance.daftarSemuaBahan)
            {

                if (bahan.namaBahan == DaftarBahan[i].type)
                {
                    if (DaftarBahan[i].currentStateIngredient != firstState)
                    {
                        Debug.LogWarning("State ingredient tidak sama, visual tidak diubah");
                        break;
                    }
                      
                    foreach (GameObject visual in DaftarBahan[i].visualObjects)
                    {
                        SpriteRenderer spriteVisual = visual.GetComponent<SpriteRenderer>();
                        //ubah sprite bahan jadi kukus
                        visual.transform.SetParent(transform);
                        visual.transform.position = transform.position + offsetRange;
                        visual.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-20f, 20f));
                        Debug.Log($"Visual {DaftarBahan[i].type} diubah ke sprite kukus");
                    }
                    }

                    break;
                }

        }
        }
    
    public bool CanAddRagi()
    {
        foreach (var ingredientData in DaftarBahan)
        {
            if (ingredientData.currentStateIngredient != StateIngredient.coolingdown)
            {
                Debug.Log("Semua bahan harus didinginin terlebih dahulu!");
                return false;
            }
        }
        if (DaftarBahan.Count == 0)
        {
            Debug.Log("Tidak ada bahan untuk ditambahkan ragi!");
            return false;
        }
        Debug.Log("Semua bahan sudah direndam, bisa ditambahkan ragi");
        return true;
    }

    public virtual bool TambahIngredient(IngredientObject ingredient)
    {

        if (ingredient == null)
        {
            Debug.LogWarning("Ingredient null, tidak bisa ditambahkan");
            return false;
        }

        if (ingredient.currentStateIngredient != StateIngredient.raw)
        {
            Debug.LogWarning("Ingredient sudah tidak raw");
            return false;
        }

        int jumlahIngredientdiBowl = GetIngredientCount(ingredient.ingredientType);

        if (jumlahIngredientdiBowl >= maxIngredients)
        {
            Debug.LogWarning($"Container {gameObject.name} penuh!");
            return false;
        }

        IngredientType type = ingredient.ingredientType;

        // Kosongkan slot asal ingredient jika ada
        if (ingredient.currentScriptSection != null)
        {
            ingredient.currentScriptSection.daftarSlotSection[ingredient.currentSlotIndex].KosongkanSlot();
            Debug.Log($"Slot {ingredient.currentSlotIndex} di section {ingredient.currentScriptSection.sectionName} dikosongkan");
        }


        // Spawn visual placeholder sebelum destroy ingredient asli
        GameObject visual = SpawnVisualPlaceholder(ingredient);

        // Cek apakah ingredient type sudah ada di list
        if (ingredientLookup.ContainsKey(type))
        {
            // Tambah jumlahnya
            ingredientLookup[type].quantity++;
            ingredientLookup[type].visualObjects.Add(visual);
            Debug.Log($"{type} sudah ada di {gameObject.name}. Jumlah sekarang: {ingredientLookup[type].quantity}");
        }
        else
        {
            // Buat entry baru
            IngredientData newData = new IngredientData(type, 1);
            newData.visualObjects.Add(visual);
            DaftarBahan.Add(newData);
            ingredientLookup[type] = newData;
            Debug.Log($"{type} ditambahkan ke {gameObject.name}. Jumlah: 1");
        }

        // Destroy GameObject ingredient asli
        Destroy(ingredient.gameObject);

        return true;
    }


    /// Spawn visual placeholder dengan random offset
    private GameObject SpawnVisualPlaceholder(IngredientObject ingredient)
    {
        // Create new GameObject untuk visual
        GameObject visual = new GameObject($"Visual_{ingredient.ingredientType}");

        visual.transform.SetParent(transform);

        // Random offset position
        float randomX = Random.Range(-offsetRange.x, offsetRange.x);
        float randomY = Random.Range(-offsetRange.y, offsetRange.y);
        visual.transform.position = transform.position + new Vector3(randomX, randomY, 0);

        // Copy sprite dari ingredient asli
        // SpriteRenderer ingredientSprite = ingredient.GetComponent<SpriteRenderer>();
        if (ingredient != null)
        {
            // Ganti Sprite Ingredient = Sprite bowl
            SpriteRenderer visualSprite = visual.AddComponent<SpriteRenderer>();
            visualSprite.sprite = ingredient.dataBahan.bowlSprite;
            // Set sorting layer dan order
            SpriteRenderer containerSprite = GetComponent<SpriteRenderer>();
            if (containerSprite != null)
            {
                visualSprite.sortingLayerName = containerSprite.sortingLayerName;
                visualSprite.sortingOrder = containerSprite.sortingOrder + sortingOrderOffset;
            }
        }

        // Set scale 
        visual.transform.localScale = Vector3.one;

        return visual;
    }


    /// Mengurangi jumlah ingredient berdasarkan tipe

    public bool RemoveIngredient(IngredientType type, int amount = 1)
    {
        if (!ingredientLookup.ContainsKey(type))
        {
            Debug.LogWarning($"{type} tidak ada di container");
            return false;
        }

        IngredientData data = ingredientLookup[type];

        if (data.quantity < amount)
        {
            Debug.LogWarning($"Jumlah {type} tidak cukup. Ada: {data.quantity}, butuh: {amount}");
            return false;
        }

        // Destroy visual objects sejumlah amount
        for (int i = 0; i < amount; i++)
        {
            if (data.visualObjects.Count > 0)
            {
                GameObject toDestroy = data.visualObjects[data.visualObjects.Count - 1];
                data.visualObjects.RemoveAt(data.visualObjects.Count - 1);
                Destroy(toDestroy);
            }
        }

        data.quantity -= amount;
        Debug.Log($"{type} dikurangi {amount}. Sisa: {data.quantity}");

        // Hapus dari list jika jumlah = 0
        if (data.quantity <= 0)
        {
            DaftarBahan.Remove(data);
            ingredientLookup.Remove(type);
            Debug.Log($"{type} habis, dihapus dari container");
        }

        return true;
    }

    public IngredientData GetIngredientDatanotIncluded(IngredientType type)
    {
        foreach (var data in DaftarBahan)
        {
            if (data.type == type)
            {
                continue;
            }
            return data;
        }

        return null;
    }

    public Sprite GetAllIngredientSpriteContainerwithout(IngredientType type)
    {
        foreach (var allbahan in GetIngredientDatanotIncluded(type).visualObjects)
        {
            SpriteRenderer visualSprite = allbahan.GetComponent<SpriteRenderer>();
            return visualSprite.sprite;
        }
        return null;
    }

    public bool GetAllIngredientStateSame(ContainerObject scriptContainer, IngredientObject ingredient = null)
    {
        if (ingredient != null)
        {
            if (DaftarBahan.Count == 0)
            {
                Debug.Log("Container kosong, tidak perlu cek state ingredient");
                return true;
            }
            foreach (var ingredientData in DaftarBahan)
            {
                if (ingredientData.currentStateIngredient != ingredient.currentStateIngredient)
                {
                    Debug.LogWarning("State ingredient tidak sama, tidak bisa dipindahkan ke wadah");
                    TanganPemain.instance.heldObjectIngredient = null; // Lepas bahan dari tangan pemain
                    return false;
                }
            }
        }
        else
        {
            for (int i = 0; i < DaftarBahan.Count; i++)
            {
                if (DaftarBahan[i].currentStateIngredient != scriptContainer.DaftarBahan[0].currentStateIngredient)
                {
                    Debug.LogWarning("State ingredient tidak sama, tidak bisa dipindahkan ke wadah");
                    return false;
                }
            }
        }

        return true;
    }

    /// Menghitung jumlah ingredient berdasarkan tipe
    public int GetIngredientCount(IngredientType type)
    {
        if (ingredientLookup.ContainsKey(type))
        {
            return ingredientLookup[type].quantity;
        }
        return 0;
    }

    public IngredientData GetIngredientbyType(IngredientType type)
    {
        foreach (var bahan in DaftarBahan)
        {
            if (bahan.type == type)
                return bahan;
        }

        return null;
    }
    public void UpdateVisualIngredient(IngredientData bahan = null, IngredientObject ingredient = null)
    {
        if (bahan != null)
        {
        DataBahan data =IngredientManager.Instance.GetDataBahan(bahan.type);

        Sprite targetSprite = data.GetSprite(bahan.currentVisualStateIngredient);

        foreach (var visual in bahan.visualObjects)
        {
            visual.GetComponent<SpriteRenderer>().sprite =
                targetSprite;
        }
          return;  
        } else if (ingredient != null)
        {
            ingredient.GetComponent<SpriteRenderer>().sprite = ingredient.dataBahan.GetSprite(ingredient.currentVisualStateIngredient);
        }
    }

    public IngredientData GetIngredientbyStateIngredient(StateIngredient state)
    {
        foreach (var bahan in DaftarBahan)
        {
            if (bahan.currentStateIngredient == state)
                return bahan;
        }

        return null;
    }




    /// Mengecek apakah sudah ada ingredient dengan tipe tertentu

    public bool HasIngredient(IngredientType type)
    {
        return ingredientLookup.ContainsKey(type) && ingredientLookup[type].quantity > 0;
    }


    /// Mengecek apakah jumlah ingredient mencukupi

    public bool HasEnoughIngredient(IngredientType type, int requiredAmount)
    {
        return GetIngredientCount(type) >= requiredAmount;
    }


    /// Mendapatkan total jumlah semua ingredient
    public int GetTotalIngredientCount()
    {
        return DaftarBahan.Sum(data => data.quantity);
    }


    public void ClearVisualIngredient()
    {
        foreach (var data in DaftarBahan)
        {
            if (data.visualObjects == null)
                continue;

            for (int i = data.visualObjects.Count - 1; i >= 0; i--)
            {
                if (data.visualObjects[i] != null)
                {
                    Destroy(data.visualObjects[i]);
                }
            }

            data.visualObjects.Clear();
        }
    }
    /// Clear semua ingredient dan visual objects
    
    public void ClearAllIngredients()
    {
        DaftarBahan.Clear();
        ingredientLookup.Clear();
        Debug.Log($"Semua ingredient di {gameObject.name} dihapus");
    }


}
