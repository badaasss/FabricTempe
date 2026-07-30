using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class PlayerManager : MonoBehaviour
{
    [Min(0)] public int coin;
    [Min(0)] public int metal;
    
    public static PlayerManager instance;
    
    public TMP_Text coinText;
    public TMP_Text metalText;
    public event Action<int> CoinsChanged;


    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(gameObject);
    }

     private void Start(){
        UpdateCoinUI(coinText: coinText, metalText: metalText);}
    public void AddCoins(int totalCoins)
    {
        if (totalCoins <= 0) return;
        coin += totalCoins;
        UpdateCoinUI(coinText: coinText);
        CoinsChanged?.Invoke(coin);
    }
    
    public void AddMetal(int totalMetal)
    {
        if (totalMetal <= 0) return;
        UpdateCoinUI(metalText: metalText);
        metal += totalMetal;
    }

    public bool SpendCoins(int amount)
    {
        if (amount < 0 || coin < amount) return false;
        coin -= amount;
        UpdateCoinUI(coinText: coinText);
        CoinsChanged?.Invoke(coin);
        return true;
    }
    public bool SpendMetal(int amount)
    {
        if (amount < 0 || metal < amount) return false;
        
        metal -= amount;
        UpdateCoinUI(metalText: metalText);
        return true;
    }

    public void SetCoins(int value)
    {
        coin = Mathf.Max(0, value);
        CoinsChanged?.Invoke(coin);
    }

    //UI

    public void UpdateCoinUI(TMP_Text coinText = null , TMP_Text metalText = null)
    {
        if (coinText != null)
        {
            coinText.text = $"{coin}";
        }
        if (metalText != null)
        {
            metalText.text = $"{metal}";
        }   
    }
}
