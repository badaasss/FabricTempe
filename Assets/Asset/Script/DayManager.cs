using System;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public static DayManager instance;
    [Min(1)] public int currentDay = 1;
    public int targetOrder;
    public int currentOrder;
    public bool dayFinished;
    public event Action DayDataChanged;

    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(gameObject);
    }

    private void Start() => StartDay();

    public void StartDay()
    {
        currentOrder = 0;
        targetOrder = GetTargetOrder();
        dayFinished = false;
        DayDataChanged?.Invoke();
    }

    public void CompleteOrder() => CompleteOrders(1);

    public void CompleteOrders(int amount)
    {
        if (dayFinished || amount <= 0) return;
        currentOrder = Mathf.Min(targetOrder, currentOrder + amount);
        DayDataChanged?.Invoke();
        if (currentOrder >= targetOrder) FinishDay();
    }

    public void FinishDay()
    {
        if (dayFinished) return;
        dayFinished = true;
        GameManager.instance?.SetState(GameState.DayComplete);
        DayDataChanged?.Invoke();
        Debug.Log("Hari selesai!");
    }

    public void NextDay()
    {
        currentDay++;
        GameManager.instance?.SetState(GameState.Playing);
        StartDay();
    }

    private int GetTargetOrder() => 5 + currentDay * 2;
}
