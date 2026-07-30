using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "RecipeBaru",
    menuName = "Game/Recipe"
)]
public class RecipeData: ScriptableObject
{
    public string namaRecipe;
    public ProductType hasilProduct = ProductType.Tempe;
    [Min(1)] public int hargaJual = 25;
    public List<IngredientType>bahanDibutuhkan;
}
