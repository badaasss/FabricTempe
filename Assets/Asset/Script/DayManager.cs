using UnityEngine;

public class DayManager : MonoBehaviour
{
    public int currentDay = 1;

    public int targetOrder;
    public int currentOrder;

    public bool dayFinished;


    public void StartDay()
    {
        currentOrder = 0;
        targetOrder = GetTargetOrder();
        dayFinished = false;
    }


    public void CompleteOrder()
    {
        currentOrder++;

        if (currentOrder >= targetOrder)
        {
            FinishDay();
        }
    }


    public void FinishDay()
    {
        dayFinished = true;

        Debug.Log("Hari selesai!");
    }


    public void NextDay()
    {
        currentDay++;

        StartDay();
    }


    private int GetTargetOrder()
    {
        return 5 + currentDay * 2;
    }
}
