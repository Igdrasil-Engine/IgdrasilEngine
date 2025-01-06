using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Editor;

public class AssetRegistry
{
    [SerializableField] private readonly List<Item> _items = new();
    public IReadOnlyList<Item> Items => _items;
    
    public void AddItem(Item item) => 
        _items.Add(item);
    
    public class Item
    {
        [SerializableField] public Guid Guid { get; private set; }
        [SerializableField] public string Path { get; private set; }
        [SerializableField] public string Name { get; private set; }

        public Item(Guid guid, string path, string name)
        {
            Guid = guid;
            Name = name;
            Path = path;
        }
    }
}