using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class DataSlotSection
{
    // public string namaSlot; // Nama slot bowl
    public bool Terpakai; // Apakah section ini sedang digunakan untuk menampung mangkuk}
    public Transform slotPosition; // Apakah section ini sedang digunakan untuk menampung mangkuk}
    public InteractIngredient bowlScripStation; // Apakah section ini sedang digunakan untuk menampung mangkuk}
    public void IsiSlot(InteractIngredient objectScript)
    {
        Terpakai = true;
        bowlScripStation = objectScript;
    }

    public void KosongkanSlot()
    {
      
        Terpakai = false;
        bowlScripStation = null;
    }
}

public class SectionMeja : InteractIngredient
{
    public StateLocation sectionName; // Nama section meja ini
    
    [Header("Database Semua Bahan")]
    // Ini akan memunculkan Array/List di Inspector
    public DataSlotSection[] daftarSlotSection;

    public static SectionMeja instance; // Singleton instance
    private void Awake()
    {
        // Singleton pattern to ensure only one instance of SectionMeja exists
        instance = this;

    }
    public int GetAvailableSlotIndex()
    {
        for (int i = 0;i < daftarSlotSection.Length;
         i++)
        {
            if (!daftarSlotSection[i].Terpakai)
            {
                return i;
            }
        }

        return -1;
    }

    public override void KlikInteract()
    {
        TanganPemain.instance.LetakanObject(this);
    }

}