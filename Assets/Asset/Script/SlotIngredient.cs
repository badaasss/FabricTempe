using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

public class SlotIngredient : InteractableObjet
{
    public string ingredientName; // Nama bahan yang ada di slot ini

    public GameObject ingredientObject;

    public IngredientType SlotType;
    public Transform spawnPoint; // Titik spawn bahan (bisa diatur di Inspector)
  

    public int counterIngredient = 1;

    public DataBahan   currentBahan;

    void Start()
    {
        foreach (DataBahan bahan in IngredientManager.Instance.daftarSemuaBahan)
        {
            if (bahan.namaBahan == SlotType)
            {
                currentBahan = bahan;
                ingredientObject = bahan.prefabBahan;
                
                break;
            }
        }

        if (spawnPoint == null) spawnPoint = transform;

    }
    public override void KlikInteract()
    {
        SectionMeja ScriptSectionMeja = GetComponent<SectionMeja>();
        SpawnIngredient(ScriptSectionMeja.sectionName);
    }

    public void SpawnIngredient( StateLocation spawnLocation)
    {
        // Cek apakah ada slot kosong
        SectionMeja sectionMeja = SectionDictionary.instance.getSectionMejaByName(spawnLocation);
        if (sectionMeja == null || ingredientObject == null)
        {
            Debug.LogWarning($"Slot {name} belum memiliki section atau prefab ingredient yang valid.");
            return;
        }
        int slotIndex = sectionMeja.GetAvailableSlotIndex();
        if (slotIndex == -1)
        {
            Debug.Log("Slot ingredient penuh! Ambil ingredient yang ada dulu sebelum spawn baru.");
            return;
        }

        Debug.Log($"Spawn ingredient di slot {slotIndex}");
        
        // Spawn ingredient baru
        GameObject newIngredient = Instantiate(ingredientObject, sectionMeja.daftarSlotSection[slotIndex].slotPosition.position, sectionMeja.daftarSlotSection[slotIndex].slotPosition.rotation);

        // Setup parent dan transform
        newIngredient.transform.SetParent(sectionMeja.daftarSlotSection[slotIndex].slotPosition);
        
        // Setup sorting layer
        SortingGroup sortingGroup = newIngredient.GetComponent<SortingGroup>();
        SpriteRenderer spawnRenderer = spawnPoint != null ? spawnPoint.GetComponent<SpriteRenderer>() : null;
        if (sortingGroup != null && spawnRenderer != null)
        {
            sortingGroup.sortingLayerName = spawnRenderer.sortingLayerName;
            sortingGroup.sortingOrder = spawnRenderer.sortingOrder + 1;
        }

        // Set nama ingredient
        newIngredient.name = $"{ingredientName} {counterIngredient}";
        counterIngredient++;

        // Setup ingredient script
        IngredientObject ingredientScript = newIngredient.GetComponent<IngredientObject>();
        ingredientScript.currenLocationIngredient = spawnLocation;

        // ubah state ingredient jadi raw
        ingredientScript.currentStateIngredient = StateIngredient.raw;
        ingredientScript.currentVisualStateIngredient = StateVisualIngredient.rawBowl;
        ingredientScript.ingredientType = SlotType;
        // masukan data bahan ke bahan
        ingredientScript.dataBahan = currentBahan;

        newIngredient.GetComponent<SpriteRenderer>().sprite = ingredientScript.dataBahan.rawSprite;

        // Isi slot dengan ingredient baru
        DataSlotSection slotTersedia = sectionMeja.daftarSlotSection[slotIndex];
        InteractIngredient interactableObjet = newIngredient.GetComponent<InteractIngredient>();
        slotTersedia.IsiSlot(interactableObjet);

        // Update reference di ingredient
        interactableObjet.currentScriptSection = sectionMeja;
        interactableObjet.currentSlotIndex = slotIndex;

        Debug.Log($"Ingredient {ingredientName} berhasil di-spawn di slot {slotIndex}");
        }
        }

