using System;
using UnityEngine;

// 1. Kita buat "Cetakan Data" dulu. 
// [System.Serializable] ini wajib agar cetakan ini bisa dilihat dan diisi di Inspector Unity!
[System.Serializable]
public struct DataBahan
{
    public IngredientType namaBahan;       // Contoh: "Kedelai", "Ragi", "Daun"

    public float CoolingDown;          // Waktu yang dibutuhkan untuk bahan ini siap diproses lagi setelah digunakan
    public GameObject prefabBahan; // Objek fisik 2D yang akan dimunculkan ke meja
    public int UrutanLayerObject; // Urutan layer untuk objek 2D yang akan dimunculkan ke meja
    public Sprite rawSprite;
    public Sprite bowlSprite;
    public Sprite steamerSprite;
    public Sprite cookedSprite;
    public Sprite CookedBowlSprite;
    public Sprite RagiMixedSprite;
    public Sprite CetakanSprite;
    public Sprite CoolingDownSprite;
    public Sprite GetSprite(StateVisualIngredient state)
    {
        switch (state)
        {
            case StateVisualIngredient.raw:
                return rawSprite;

            case StateVisualIngredient.rawBowl:
                return bowlSprite;

            case StateVisualIngredient.steamer:
                return steamerSprite;

            case StateVisualIngredient.cookedSteamer:
                return cookedSprite;

            case StateVisualIngredient.cookedBowl:
                return CookedBowlSprite;
            
            case StateVisualIngredient.coolingdown:
                return CoolingDownSprite;

            case StateVisualIngredient.mixed:
                return RagiMixedSprite;

            case StateVisualIngredient.cetakan:
                return CetakanSprite;

            default:
                return rawSprite;
        }
    }
}
[System.Serializable]
public struct DataRagi
{
    public StateTypeRagi typeRagi;
    public Sprite RagiIcon;
    public GameObject RagiPrefab;

}



public class IngredientManager : MonoBehaviour
{
    // Singleton: Biar script ini bisa dipanggil dari mana saja tanpa repot nge-link
    public static IngredientManager Instance;

    [Header("Database Semua Bahan")]
    // Ini akan memunculkan Array/List di Inspector
    public DataBahan[] daftarSemuaBahan;
    public DataRagi[] daftarSemuaRagi;

    private void Awake()
    {
        Instance = this;
    }

    // Fungsi untuk dapetin DataBahan berdasarkan IngredientType
    public DataBahan GetDataBahan(IngredientType jenis)
    {
        foreach (var data in daftarSemuaBahan)
        {
            if (data.namaBahan == jenis)
                return data;
        }
        Debug.LogError($"DataBahan untuk {jenis} tidak ditemukan!");
        return default; // Kembalikan nilai default kalau gak ketemu
    }

    public DataRagi GetDataRagi(StateTypeRagi jenisRagi)
    {
        foreach (var ragi in daftarSemuaRagi)
        {
            if(ragi.typeRagi == jenisRagi)
            {
                return ragi;
            }
        }
        return default;
    }



}