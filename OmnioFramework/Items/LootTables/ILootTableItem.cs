using Random = IgdrasilEngine.Engine.Utils.Random;

namespace OmnioFramework.Items.LootTables;

public interface ILootTableItem
{
    public (Item, uint)? Generate(Random random);
}