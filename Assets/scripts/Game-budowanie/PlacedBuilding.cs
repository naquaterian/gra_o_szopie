using UnityEngine;

/// <summary>Postawiona budowla: jaka, gdzie (lewy dolny rog) i jej obiekt na scenie.</summary>
public class PlacedBuilding
{
    public BuildingData Data { get; }
    public Vector2Int Origin { get; }
    public GameObject Instance { get; set; }

    public PlacedBuilding(BuildingData data, Vector2Int origin)
    {
        Data = data;
        Origin = origin;
    }
}
