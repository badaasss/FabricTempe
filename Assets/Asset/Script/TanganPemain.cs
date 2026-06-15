using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TanganPemain : MonoBehaviour
{
    public static TanganPemain instance; // Singleton instance

    public enum StateTangan
    {
        Kosong,
        MemegangBahan,
        MemegangBowl,
        MemegangKukusan,
    }
    public StateTangan currentState;

    public string heldIngredient; // Variable to store the name of the held ingredient
    public IngredientObject heldObjectIngredient; // Variable to store the held ingredient object
    public RagiObject heldObjectRagi; // Variable to store the held ingredient object
    public GameObject heldObjectBowl; // Variable to store the held bowl object

    public GameObject heldObject;

    private void Awake()
    {
        // Singleton pattern to ensure only one instance of TanganPemain exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AmbilObject(GameObject pegangObject)
    {
        // Clear non-object held references when grabbing a full object.
        heldObjectIngredient = null;
        heldObjectRagi = null;

        if (heldObject != null)
        {
            InteractableObjet scriptHeldObject = heldObject.GetComponent<InteractableObjet>();
            scriptHeldObject.Deselect();
        }
        heldObject = pegangObject;
        InteractableObjet newscriptHeldObject = heldObject.GetComponent<InteractableObjet>();
        newscriptHeldObject.Select();
    }
    public void LepasObject()
    {
        if (heldObject != null)
        {
            InteractableObjet scriptHeldObject = heldObject.GetComponent<InteractableObjet>();
            scriptHeldObject.Deselect();
        }
        heldObject = null;

    }
    public void LetakanObject(SectionMeja targetSection)
    {

        if (heldObject == null)
        {
            return;
        }
        InteractIngredient objectScript = heldObject.GetComponent<InteractIngredient>();
        objectScript.PindahSection(targetSection);

    }
    public T GetScriptHeldObject<T>() where T : Component
    {
        if (heldObject == null)
            return null;

        return heldObject.GetComponent<T>();
    }




}
