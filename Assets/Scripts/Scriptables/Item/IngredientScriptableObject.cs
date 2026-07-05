using UnityEngine;

namespace Scriptables.Item
{
    [CreateAssetMenu(fileName = "NewIngredient", menuName = "Items/Ingredient")]
    public class IngredientScriptableObject : BaseItemScriptableObject
    {
        public IngredientType ingredientType;

        public override ItemCategory Category => ItemCategory.Ingredient;
    }
}
