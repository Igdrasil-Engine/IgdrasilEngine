using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace OmnioFramework.Items.LootTables;

public class LootTable : GameObject
{
    [SerializableField("Items")] private readonly LootTableItem[] _items;

    public LootTable(params LootTableItem[] items)
    {
        _items = items;
    }
    public void Generate(Random random, List<(Item, uint)?> result)
    {
        result.AddRange(_items.Select(item => item.Generate(random)));
    }
    public List<(Item, uint)?> Generate(Random random)
    {
        var result = new List<(Item, uint)?>();
        Generate(random, result);
        return result;
    }
}