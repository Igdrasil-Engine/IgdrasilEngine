using IgdrasilEngine.Editor.Attributes;
using OmnioFramework.Items;

namespace OmnioFramework.Pawns;

public class Inventory
{
    [SerializableField("Items")] private readonly Dictionary<Item, int> _items = new();
    
    public int this[Item item]
    {
        get => _items[item];
        set
        {
            if (value <= 0) _items.Remove(item);
            else _items[item] = value;
        }
    }

    public bool Contains(Item item) => _items.ContainsKey(item);
    public void Remove(Item item) => _items.Remove(item);
    public float Mass(Item item) => item.Mass * _items[item];
    public float Mass() => _items.Select(pair => pair.Key.Mass * pair.Value).Sum();
    public IReadOnlyCollection<Item> Items => _items.Keys;
}