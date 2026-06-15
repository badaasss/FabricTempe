using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;

class NampanController : MonoBehaviour
{
    public static NampanController instance; // Singleton instance
    // public int sortingOrder = 3; // Sorting order untuk nampan agar berada di bawah mangkuk

    private void Awake()
    {
        // Singleton pattern to ensure only one instance of NampanController exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public int GetSortingOrder()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        int SortingOrder = spriteRenderer.sortingOrder;
        return SortingOrder;
    }


    // public void klikTransit()
    // {
    //     String StateTanganPemain = TanganPemain.instance.currentState.ToString();
    //     if (StateTanganPemain == "MemegangBowl") 
    //     {
    //         BowlController bowlController = station.instance.bowlBaru.GetComponent<BowlController>();
    //         bowlController.pindahBowl(TransitPoint.position);
    //     }
        
    // }

    
}