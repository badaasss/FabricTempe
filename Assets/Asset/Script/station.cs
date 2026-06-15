using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Xml.Serialization;
using UnityEngine.Rendering;
using System.ComponentModel;

public class station : MonoBehaviour
{

    public List<GameObject> BowlStation = new List<GameObject>(); // List untuk menyimpan mangkuk yang ada di station
    public GameObject bowlPrefab; // Reference to the bowl prefab
    public GameObject bowlBaru; // Reference to the bowl prefab
    public Transform bowlPosition; // Reference to the bowl position
     
    public GameObject NampanTransit; // Reference to the transit point for the serving tray
    public GameObject ObjectNampan; // Reference to the transit point for the serving tray

    public static station instance; // Singleton instance
    private void Awake()
    {
        // Singleton pattern to ensure only one instance of station exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

   public void AktifTransit()
    {
        ObjectNampan.SetActive(true);
    }

     public void NonaktifTransit()
    {
        ObjectNampan.SetActive(false);
    }
    public void SpawnBowl()
    {
            SectionMeja sectionMeja = SectionDictionary.instance.getSectionMejaByName(StateLocation.Prepare);
            int slotIndex = sectionMeja.GetAvailableSlotIndex();
            if (slotIndex == -1)
            {
                Debug.Log("Bowl penuh rek!");
                return;
            }
  
            // indexBSowl = BowlStation.Count; // Get the current count of bowls in the station
            bowlBaru = Instantiate(bowlPrefab, sectionMeja.daftarSlotSection[slotIndex].slotPosition.position, sectionMeja.daftarSlotSection[slotIndex].slotPosition.rotation);
            
            BowlController bowlController = bowlBaru.GetComponent<BowlController>();
            
            bowlBaru.transform.SetParent(sectionMeja.daftarSlotSection[slotIndex].slotPosition); // Set the parent of the instantiated bowl
            bowlController.indexBowlBefore = slotIndex;
            
            foreach (GameObject bowl in BowlStation)
            {
                Debug.Log("Bowl di station: " + bowl.name);
            }
            bowlBaru.name = getnameBowlStation(); // Set the name of the instantiated bowl

            BowlStation.Add(bowlBaru); // Add the instantiated bowl to the list

            bowlController.currentStateBowl = StateBowl.Kosong; // Set the initial state of the bowl
            bowlController.currentScriptSection = sectionMeja; // Set the current section of the bowl
            // ButtonFunction buttonBowl = bowlBaru.GetComponent<ButtonFunction>();

            bowlBaru.GetComponent<SortingGroup>().sortingLayerName = sectionMeja.daftarSlotSection[slotIndex].slotPosition.GetComponent<SpriteRenderer>().sortingLayerName;
            bowlBaru.GetComponent<SortingGroup>().sortingOrder = sectionMeja.daftarSlotSection[slotIndex].slotPosition.GetComponent<SpriteRenderer>().sortingOrder + 1; // Set the sorting order of the bowl

                DataSlotSection slotTersedia = sectionMeja.daftarSlotSection[slotIndex];
                InteractIngredient interactableObjet = bowlBaru.GetComponent<InteractIngredient>();
                slotTersedia.IsiSlot(interactableObjet);
        }

    public void SpawnBowlOnClick()
    {
        SpawnBowl();
    }

    public void AktifNampan()
    {
        if (NampanTransit.activeSelf)
        {
            NampanTransit.SetActive(false);
        }
        else
        {
            NampanTransit.SetActive(true);
        }
        
        
    }

    public string getnameBowlStation()
    {
        for (int i = 0; i < BowlStation.Count; i++)
        {
             return "Bowl" + (i + 1); // Return the name of the bowl at index i
        }
        return "Bowl";
    }
    }
  
