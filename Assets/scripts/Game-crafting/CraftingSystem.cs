using UnityEngine;
using System.Collections.Generic;

public class CraftingSystem
{
    private readonly SimpleInventory _inventory;

    public CraftingSystem(SimpleInventory inventory)
    {
        _inventory = inventory;
    }

    public bool CanCraft(CraftingRecipe recipe)
    {
        if (recipe == null || recipe.RequiredItems == null || recipe.ResultItem == null) return false;
        if (!_inventory.CanAdd(recipe.ResultItem, recipe.resultAmount)) return false;

        List<ItemData> items = new List<ItemData>();
        List<int> amounts = new List<int>();

        foreach (var ingredient in recipe.RequiredItems)
        {
            bool found = false;
            for (int i = 0; i < items.Count; i++)
            {
                if (ingredient.Item == items[i])
                {
                    amounts[i]+=ingredient.Amount;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                items.Add(ingredient.Item);
                amounts.Add(ingredient.Amount);
            }
            
        }

        for(int i = 0; i < items.Count; i++)
        {
            if (!_inventory.HasItems(items[i], amounts[i]))
            {
                return false;
            }
        }
        return true;
    }

    public bool Craft(CraftingRecipe recipe)
    {
        if (!CanCraft(recipe))
        {
            Debug.LogWarning("Player doesnt have (enough) items to craft: " + (recipe?.ResultItem?.itemName ?? "Unknown Item"));
            return false;
        }

        foreach (var ingredient in recipe.RequiredItems)
        {
            _inventory.RemoveItems(ingredient.Item, ingredient.Amount);
        }

        _inventory.AddItem(recipe.ResultItem, recipe.resultAmount);

        Debug.Log("Crafted item: " + recipe.ResultItem.itemName);
        return true;
    }
}