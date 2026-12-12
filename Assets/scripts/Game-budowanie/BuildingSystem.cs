using System;
using System.Collections.Generic;
using UnityEngine;

public enum BuildResult
{
    Success,
    NoBuilding,
    OutOfBounds,
    AreaOccupied,
    NotEnoughMaterials
}

/// <summary>
/// Logika budowania: "mam materialy -> moge postawic budowle na polu (x, y)".
/// Analogicznie do CraftingSystem korzysta tylko z IInventory, wiec dziala z kazdym ekwipunkiem.
/// Nie tworzy obiektow na scenie - tym zajmuje sie BuildingManager (zdarzenia OnBuilt / OnDemolished).
/// </summary>
public class BuildingSystem
{
    private readonly IInventory _inventory;
    private readonly BuildingGrid _grid;

    public event Action<PlacedBuilding> OnBuilt;
    public event Action<PlacedBuilding> OnDemolished;

    public BuildingGrid Grid => _grid;

    public BuildingSystem(IInventory inventory, BuildingGrid grid)
    {
        _inventory = inventory;
        _grid = grid;
    }

    /// <summary>Sprawdza wszystko po kolei i zwraca powod, jesli nie mozna budowac.</summary>
    public BuildResult CanBuild(BuildingData building, int x, int y)
    {
        if (building == null || building.Cost == null) return BuildResult.NoBuilding;

        var origin = new Vector2Int(x, y);
        if (!_grid.IsAreaInside(origin, building.Size)) return BuildResult.OutOfBounds;
        if (!_grid.IsAreaFree(origin, building.Size)) return BuildResult.AreaOccupied;
        if (!HasMaterials(building)) return BuildResult.NotEnoughMaterials;

        return BuildResult.Success;
    }

    public BuildResult Build(BuildingData building, int x, int y)
    {
        BuildResult check = CanBuild(building, x, y);
        if (check != BuildResult.Success)
        {
            Debug.LogWarning("Nie mozna zbudowac " + (building != null ? building.BuildingName : "?") +
                             " na (" + x + ", " + y + "): " + check);
            return check;
        }

        foreach (var ingredient in building.Cost)
        {
            _inventory.RemoveItems(ingredient.Item, ingredient.Amount);
        }

        var placed = new PlacedBuilding(building, new Vector2Int(x, y));
        _grid.Place(placed);
        OnBuilt?.Invoke(placed);

        return BuildResult.Success;
    }

    /// <summary>Burzy budowle stojaca na polu (x, y) i zwraca czesc materialow.</summary>
    public bool Demolish(int x, int y)
    {
        if (!_grid.TryGetAt(x, y, out PlacedBuilding placed)) return false;

        _grid.Remove(placed);
        Refund(placed.Data);
        OnDemolished?.Invoke(placed);
        return true;
    }

    // Sumuje powtarzajace sie materialy (np. 2x "Drewno" w dwoch wpisach), tak jak w CraftingSystem.
    private bool HasMaterials(BuildingData building)
    {
        var totals = new Dictionary<ItemData, int>();
        foreach (var ingredient in building.Cost)
        {
            if (ingredient.Item == null) continue;
            totals.TryGetValue(ingredient.Item, out int current);
            totals[ingredient.Item] = current + ingredient.Amount;
        }

        foreach (var kv in totals)
        {
            if (!_inventory.HasItems(kv.Key, kv.Value)) return false;
        }
        return true;
    }

    private void Refund(BuildingData building)
    {
        foreach (var ingredient in building.Cost)
        {
            int amount = ingredient.Amount * building.RefundPercent / 100;
            if (amount > 0 && _inventory.CanAdd(ingredient.Item, amount))
            {
                _inventory.AddItem(ingredient.Item, amount);
            }
        }
    }
}
