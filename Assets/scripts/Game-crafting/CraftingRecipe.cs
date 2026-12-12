using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Ingredient
{
    [SerializeField] private ItemData item;
    [SerializeField] private int amount;

    public ItemData Item => item;
    public int Amount => amount;
}

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Game/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Header("Ingredients")]
    [SerializeField] private List<Ingredient> requiredItems;

    [Header("Crafted item")]
    [SerializeField] private ItemData resultItem;
    [SerializeField] private int result_amount = 1;


    public IReadOnlyList<Ingredient> RequiredItems => requiredItems;
    public ItemData ResultItem => resultItem;
    public int resultAmount => result_amount;
}