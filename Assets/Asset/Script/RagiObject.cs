using UnityEngine;
public class RagiObject : InteractIngredient
{
    public StateTypeRagi typeRagi ;
    public DataRagi currentDataRagi;


     public override void KlikInteract()
    {
        Debug.Log("diklik Ragi");
        // Set ingredient ke tangan pemain
        TanganPemain.instance.heldObjectIngredient = null;
        TanganPemain.instance.heldObjectRagi= this;
        
    }
    
}