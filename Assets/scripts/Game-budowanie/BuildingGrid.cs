using System.Collections.Generic;
using UnityEngine;

/// <summary>Logiczna siatka zajetosci pol (bez zadnych obiektow Unity - latwa do testow).</summary>
public class BuildingGrid
{
    public int Width { get; }
    public int Height { get; }

    private readonly Dictionary<Vector2Int, PlacedBuilding> _cells = new Dictionary<Vector2Int, PlacedBuilding>();

    public BuildingGrid(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Width && y < Height;
    }

    /// <summary>Czy caly prostokat (origin + size) miesci sie w mapie.</summary>
    public bool IsAreaInside(Vector2Int origin, Vector2Int size)
    {
        return IsInside(origin.x, origin.y) &&
               IsInside(origin.x + size.x - 1, origin.y + size.y - 1);
    }

    public bool IsAreaFree(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
                if (_cells.ContainsKey(new Vector2Int(origin.x + x, origin.y + y)))
                    return false;
        return true;
    }

    public void Place(PlacedBuilding building)
    {
        Vector2Int size = building.Data.Size;
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
                _cells[new Vector2Int(building.Origin.x + x, building.Origin.y + y)] = building;
    }

    public void Remove(PlacedBuilding building)
    {
        Vector2Int size = building.Data.Size;
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
                _cells.Remove(new Vector2Int(building.Origin.x + x, building.Origin.y + y));
    }

    //chyba sprawdza czy w danych koordynatach znajduje siê dany building
    public bool TryGetAt(int x, int y, out PlacedBuilding building)
    {
        return _cells.TryGetValue(new Vector2Int(x, y), out building);
    }
}
