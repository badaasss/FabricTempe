using System;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.Rendering;

public class SlotRagi : InteractIngredient
{
    public String DisplayNameRagi;
    public StateTypeRagi typeSlotRagi;
    
    public Transform RagiSpawn;

    public int CounterRagi;

    public override void KlikInteract()
    {
        SectionMeja ScriptSectionMeja = GetComponent<SectionMeja>();
        SpawnRagi(ScriptSectionMeja.sectionName);
    }

    public void SpawnRagi(StateLocation spawnLocation)
    {
         // Cek apakah ada slot kosong
        SectionMeja sectionMeja = SectionDictionary.instance.getSectionMejaByName(spawnLocation);
        int slotIndex = sectionMeja.GetAvailableSlotIndex();
        if (slotIndex == -1)
        {
            Debug.Log("Slot ingredient penuh! Ambil ingredient yang ada dulu sebelum spawn baru.");
            return;
        }

        Debug.Log($"Spawn ingredient di slot {slotIndex}");
        
        DataRagi dataRagi = IngredientManager.Instance.GetDataRagi(typeSlotRagi);
        // Spawn ingredient baru
        GameObject newRagi = Instantiate(dataRagi.RagiPrefab,sectionMeja.daftarSlotSection[slotIndex].slotPosition.position, sectionMeja.daftarSlotSection[slotIndex].slotPosition.rotation);

        // Setup parent dan transform
        newRagi.transform.SetParent(sectionMeja.daftarSlotSection[slotIndex].slotPosition);
        
        // Setup sorting layer
        SortingGroup sortingGroup = newRagi.GetComponent<SortingGroup>();
        if (sortingGroup != null && RagiSpawn.GetComponent<SpriteRenderer>() != null)
        {
            sortingGroup.sortingLayerName = RagiSpawn.GetComponent<SpriteRenderer>().sortingLayerName;
            sortingGroup.sortingOrder = RagiSpawn.GetComponent<SpriteRenderer>().sortingOrder + 1;
        }

        // Set nama ingredient
        newRagi.name = $"{DisplayNameRagi} {CounterRagi}";
        CounterRagi++;

        // Setup ingredient script
        RagiObject ragiScript = newRagi.GetComponent<RagiObject>();
        
        // ubah state ingredient jadi raw
        ragiScript.typeRagi = typeSlotRagi;
        // masukan data bahan ke bahan
        ragiScript.currentDataRagi = dataRagi;

        newRagi.GetComponent<SpriteRenderer>().sprite = ragiScript.currentDataRagi.RagiIcon;

        // Isi slot dengan ingredient baru
        DataSlotSection slotTersedia = sectionMeja.daftarSlotSection[slotIndex];
        InteractIngredient interactableObjet = newRagi.GetComponent<InteractIngredient>();
        slotTersedia.IsiSlot(interactableObjet);

        // Update reference di ingredient
        interactableObjet.currentScriptSection = sectionMeja;
        interactableObjet.currentSlotIndex = slotIndex;

    }


    

}