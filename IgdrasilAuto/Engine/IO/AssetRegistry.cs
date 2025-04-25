using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO;

public class AssetRegistry
{
    [SerializableField] private readonly List<Item> _items = new();
    [SerializableField] private readonly List<PackedAssembly> _assemblies = new();
    public IReadOnlyList<Item> Items => _items;
    public IReadOnlyList<PackedAssembly> Assemblies => _assemblies;
    
    public void AddItem(Item item) => 
        _items.Add(item);
    public void AddAssembly(PackedAssembly assembly) => 
        _assemblies.Add(assembly);
    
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