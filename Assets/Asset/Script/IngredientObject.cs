using UnityEngine;

public class IngredientObject : InteractIngredient
{
    public IngredientType ingredientType;

    public StateIngredient currentStateIngredient;
    public StateVisualIngredient currentVisualStateIngredient;

    public StateLocation currenLocationIngredient;


    public DataBahan dataBahan;

    public override void KlikInteract()
    {
        Debug.Log("diklik ingredient");
        // Set ingredient ke tangan pemain
        TanganPemain.instance.heldObjectIngredient = this;
        TanganPemain.instance.heldObject = null;
    }
}
