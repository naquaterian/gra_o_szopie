using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Laczy logike (BuildingSystem) ze scena. Powieś na pustym obiekcie.
/// Sterowanie testowe: klawisze 1-9 = wybor budowli, LPM = buduj, PPM = burz.
/// Gra 2D (os X/Y). Dla gry 3D zmien ScreenToGrid / GridToWorld (os X/Z).
/// </summary>
public class BuildingManager : MonoBehaviour
{
    [Header("Ekwipunek (komponent implementujacy IInventory, np. SimpleInventory)")]
    [SerializeField] private MonoBehaviour inventorySource;

    [Header("Siatka")]
    [SerializeField] private int gridWidth = 20;
    [SerializeField] private int gridHeight = 20;
    [SerializeField] private float cellSize = 1f;
    [Tooltip("Pozycja swiata lewego dolnego rogu pola (0, 0)")]
    [SerializeField] private Vector2 gridOrigin = Vector2.zero;

    [Header("Dostepne budowle")]
    [SerializeField] private List<BuildingData> availableBuildings = new List<BuildingData>();
    [SerializeField] private int selectedIndex = 0;

    private BuildingSystem _system;
    private readonly Dictionary<PlacedBuilding, GameObject> _spawned = new Dictionary<PlacedBuilding, GameObject>();

    bool building_on;
    public BuildingSystem System => _system;

    private void Awake()
    {
        if (!(inventorySource is IInventory inventory))
        {
            Debug.LogError("BuildingManager: 'Inventory Source' musi implementowac IInventory!", this);
            enabled = false;
            return;
        }

        _system = new BuildingSystem(inventory, new BuildingGrid(gridWidth, gridHeight));
        _system.OnBuilt += SpawnBuilding;
        _system.OnDemolished += DespawnBuilding;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.B))
        {
            switch(building_on)
            {
                case true:
                    building_on = false;
                    break;
                case false:
                    building_on = true;
                    break;
            }
        }
        if (building_on)
        {
            for (int i = 0; i < Mathf.Min(9, availableBuildings.Count); i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) selectedIndex = i;
            }

            if (Input.GetMouseButtonDown(0))
            {
                Vector2Int cell = MouseToCell();
                TryBuildSelectedAt(cell.x, cell.y);
            }
            else if (Input.GetMouseButtonDown(1))
            {
                Vector2Int cell = MouseToCell();
                _system.Demolish(cell.x, cell.y);
            }
        }
    }

    /// <summary>Do uzycia tez z UI / z innych skryptow: postaw wybrana budowle na (x, y).</summary>
    public BuildResult TryBuildSelectedAt(int x, int y)
    {
        if (selectedIndex < 0 || selectedIndex >= availableBuildings.Count) return BuildResult.NoBuilding;
        return _system.Build(availableBuildings[selectedIndex], x, y);
    }

    public BuildResult TryBuildAt(BuildingData building, int x, int y)
    {
        return _system.Build(building, x, y);
    }

    public void SelectBuilding(int index)
    {
        selectedIndex = Mathf.Clamp(index, 0, Mathf.Max(0, availableBuildings.Count - 1));
    }

    // --- sceny / wizualizacja ---

    private void SpawnBuilding(PlacedBuilding placed)
    {
        if (placed.Data.Prefab == null) return;

        GameObject go = Instantiate(placed.Data.Prefab, BuildingCenterWorld(placed), Quaternion.identity, transform);
        placed.Instance = go;
        _spawned[placed] = go;
    }

    private void DespawnBuilding(PlacedBuilding placed)
    {
        if (_spawned.TryGetValue(placed, out GameObject go))
        {
            Destroy(go);
            _spawned.Remove(placed);
        }
    }

    //wylicza pozycję gdzie postawi obieky
    private Vector3 BuildingCenterWorld(PlacedBuilding placed)
    {
        Vector2Int size = placed.Data.Size;
        float x = gridOrigin.x + (placed.Origin.x + size.x) * cellSize;
        float y = gridOrigin.y + (placed.Origin.y + size.y) * cellSize;
        return new Vector3(x, y, 0f);
    }

    //wykrywa na którą komórkę wskazuje 
    private Vector2Int MouseToCell()
    {
        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        int x = Mathf.FloorToInt((world.x - gridOrigin.x) / cellSize);
        int y = Mathf.FloorToInt((world.y + Mathf.Abs(world.z) * Mathf.Tan((53 * Mathf.PI)/180) - gridOrigin.y) / cellSize) +1;
        Debug.Log(x + " " + y);
        return new Vector2Int(x, y);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
        for (int x = 0; x <= gridWidth; x++)
        {
            Vector3 a = new Vector3(gridOrigin.x + x * cellSize, gridOrigin.y, 0);
            Vector3 b = new Vector3(gridOrigin.x + x * cellSize, gridOrigin.y + gridHeight * cellSize, 0);
            Gizmos.DrawLine(a, b);
        }
        for (int y = 0; y <= gridHeight; y++)
        {
            Vector3 a = new Vector3(gridOrigin.x, gridOrigin.y + y * cellSize, 0);
            Vector3 b = new Vector3(gridOrigin.x + gridWidth * cellSize, gridOrigin.y + y * cellSize, 0);
            Gizmos.DrawLine(a, b);
        }
    }
}
