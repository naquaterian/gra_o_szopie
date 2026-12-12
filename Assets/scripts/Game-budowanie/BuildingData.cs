using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Definicja budowli (asset): koszt w materialach, rozmiar na siatce, prefab.
/// Koszt uzywa tej samej struktury Ingredient co przepisy craftingu.
/// </summary>
[CreateAssetMenu(fileName = "NewBuilding", menuName = "Game/Building")]
public class BuildingData : ScriptableObject
{
    [Header("Info")]
    [SerializeField] private string buildingName = "Nowa budowla";

    [Header("Wyglad")]
    [SerializeField] private GameObject prefab;

    [Header("Siatka")]
    [Tooltip("Ile pol zajmuje budowla (szerokosc x wysokosc)")]
    [SerializeField] private Vector2Int size = Vector2Int.one;

    [Header("Koszt")]
    [SerializeField] private List<Ingredient> cost;

    [Header("Rozbiorka")]
    [Range(0, 100)]
    [SerializeField] private int refundPercent = 50;

    public string BuildingName => buildingName;
    public GameObject Prefab => prefab;
    public Vector2Int Size => new Vector2Int(Mathf.Max(1, size.x), Mathf.Max(1, size.y));
    public IReadOnlyList<Ingredient> Cost => cost;
    public int RefundPercent => refundPercent;
}
