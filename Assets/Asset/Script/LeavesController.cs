using UnityEngine;

public class LeavesController : InteractableObjet
{
    
    public override void KlikInteract()
    {
        Debug.Log("diklik daun");
        // Set ingredient ke tangan pemain
        TanganPemain.instance.heldObjectIngredient = null;
        TanganPemain.instance.AmbilObject(gameObject);
    }

   
}
