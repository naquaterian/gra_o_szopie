using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Prosta implementacja IInventory do testow - do podmiany na docelowy ekwipunek kolegi.
/// Sloty: kazdy typ przedmiotu zajmuje ceil(ilosc / maxStackSize) slotow.
/// </summary>
public class SimpleInventory : MonoBehaviour, IInventory
{
    [Serializable]
    private struct StartingItem
    {
        public ItemData item;
        public int amount;
    }

    [SerializeField] private int maxSlots = 20;
    [SerializeField] private int maxStackSize = 99;
    [Tooltip("Przedmioty na start (do testow)")]
    [SerializeField] private List<StartingItem> startingItems = new List<StartingItem>();

    private readonly Dictionary<ItemData, int> _items = new Dictionary<ItemData, int>();

    public event Action OnChanged;

    private void Awake()
    {
        foreach (var s in startingItems)
        {
            if (s.item != null && s.amount > 0) AddItem(s.item, s.amount);
        }
    }

    public int GetAmount(ItemData item)
    {
        return item != null && _items.TryGetValue(item, out int a) ? a : 0;
    }

    public bool HasItems(ItemData item, int amount)
    {
        return item != null && GetAmount(item) >= amount;
    }

    public void RemoveItems(ItemData item, int amount)
    {
        if (!HasItems(item, amount)) return;

        int left = _items[item] - amount;
        if (left <= 0) _items.Remove(item);
        else _items[item] = left;

        OnChanged?.Invoke();
    }

    public void AddItem(ItemData item, int amount)
    {
        if (!CanAdd(item, amount)) return;

        _items[item] = GetAmount(item) + amount;
        OnChanged?.Invoke();
    }

    public bool CanAdd(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return false;

        int current = GetAmount(item);
        int slotsAfter = UsedSlots() - SlotsFor(current) + SlotsFor(current + amount);
        return slotsAfter <= maxSlots;
    }

    private int UsedSlots()
    {
        int sum = 0;
        foreach (var kv in _items) sum += SlotsFor(kv.Value);
        return sum;
    }

    private int SlotsFor(int amount)
    {
        return amount <= 0 ? 0 : (amount + maxStackSize - 1) / maxStackSize;
    }

    [ContextMenu("Print inventory")]
    private void Print()
    {
        foreach (var kv in _items) Debug.Log(kv.Key.itemName + " x" + kv.Value);
    }
}
