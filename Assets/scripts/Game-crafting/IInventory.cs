//Jak bedzie robione inventory to bedzie trzeba dodac te funkcje
//zeby crafting dzialal
public interface IInventory
{
    bool HasItems(ItemData item, int amount);
    void RemoveItems(ItemData item, int amount);
    void AddItem(ItemData item, int amount);
    bool CanAdd(ItemData item, int amount);
}