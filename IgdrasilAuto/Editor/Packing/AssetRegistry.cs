using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilAuto.Editor.Packing;

internal class AssetRegistry
{
    [SerializableField] private readonly List<Item> _items = new();
    public IReadOnlyList<Item> Items => _items;
    
    public void AddItem(Item item) => 
        _items.Add(item);
    
    public class Item
    {
        [SerializableField] public Guid Guid { get; }
        [SerializableField] public string Path { get; }
        [SerializableField] public string Name { get; }

        public Item(Guid guid, string path, string name)
        {
            Guid = guid;
            Name = name;
            Path = path;
        }
    }
}