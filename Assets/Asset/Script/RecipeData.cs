using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "RecipeBaru",
    menuName = "Game/Recipe"
)]
public class RecipeData: ScriptableObject
{
    public string namaRecipe;

    public List<IngredientType>bahanDibutuhkan;
}