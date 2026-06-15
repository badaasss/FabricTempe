using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using Unity.Android.Gradle.Manifest;


[System.Serializable]

public class DataSlot
{
    public StateSlotRak currentstateSlotRak;

    public Transform PosisiProduct;

    public ProductController currentProduct;
}

public class FermentationRack : MonoBehaviour
{
    public Sprite LockedSprite;
    public Sprite EmptySprite;
    public StateRack currentStateRack;
    public int UnlockedSlot;
    public List<DataSlot> SlotProduct;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        OpenSlotLocked(UnlockedSlot);

    }



    // Update is called once per frame
    void Update()
    {

    }

    public DataSlot GetDataSlotEmpty()
    {
        // Mencari slot pertama yang state-nya Empty
        DataSlot slotKosong = SlotProduct.Find(slot => slot.currentstateSlotRak == StateSlotRak.Empty);

        if (slotKosong != null)
        {
            Debug.Log("Ketemu slot kosong! Posisi transform-nya: " + slotKosong.PosisiProduct.name);

            // Kamu bisa langsung pakai slotKosong ini, misal:
            // slotKosong.currentProduct = produkBaru;
            // slotKosong.currentstateSlotRak = StateSlotRak.Filled;
            return slotKosong;
        }
        else
        {
            Debug.Log("Semua rak penuh!");
            return null;
        }
    }
    public List<DataSlot> GetAllDataSlotEmpty()
    {
        // Mencari slot pertama yang state-nya Empty
        List<DataSlot> slotKosong = SlotProduct.FindAll(slot => slot.currentstateSlotRak == StateSlotRak.Empty);

        if (slotKosong != null)
        {
            // Kamu bisa langsung pakai slotKosong ini, misal:
            // slotKosong.currentProduct = produkBaru;
            // slotKosong.currentstateSlotRak = StateSlotRak.Filled;
            return slotKosong;
        }
        else
        {
            Debug.Log("Semua rak penuh!");
            return null;
        }
    }
    public DataSlot GetDataSlotLocked()
    {
        // Mencari slot pertama yang state-nya Empty
        DataSlot slotLocked = SlotProduct.Find(slot => slot.currentstateSlotRak == StateSlotRak.Locked);

        if (slotLocked != null)
        {
            return slotLocked;
        }
        else
        {
            return null;
        }
    }
    public List<DataSlot> GetAllDataSlotLocked()
    {
        // Mencari slot pertama yang state-nya Empty
        List<DataSlot> slotLocked = SlotProduct.FindAll(slot => slot.currentstateSlotRak == StateSlotRak.Locked);

        if (slotLocked != null)
        {
            return slotLocked;
        }
        else
        {
            Debug.Log("Semua rak penuh!");
            return null;
        }
    }

    public void OpenSlotLocked(int jumlahOpenSlot)
    {
        List<DataSlot> slotLocked = GetAllDataSlotLocked();
        if (slotLocked.Count < jumlahOpenSlot)
        {
            Debug.Log("slot locked kurang dari jumlah yang mau di buka");
            return;
        }

        for (int i = 0; i < jumlahOpenSlot; i++)
        {
            slotLocked[i].currentstateSlotRak = StateSlotRak.Empty;
        }
    }



}
