using System.Globalization;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Localization;
using OmnioFramework.Items;
using OmnioFramework.Items.LootTables;

namespace GameTests;

[TestFixture]
public class TestItem
{
    [Test]
    public void TestLootTableSerialization()
    {
        var slimeStr = new LocalizedString
        {
            ["en"] = "Slime"
        };
        var slimeItem = new Item(slimeStr, slimeStr, 1, "");
        var table = new LootTable(
            new LootTableItem(
                slimeItem,
                new LootTableItem.NumberProbability(0, 1),
                new LootTableItem.NumberProbability(1, 8),
                new LootTableItem.NumberProbability(2, 1)
            )
        );
        
        var bundle = new AssetBundle();
        bundle.Serialize(table);

        var serializer = new AssetBundleYamlSerializer();
        bundle = serializer.Deserialize(serializer.Serialize(bundle));
        Console.WriteLine(bundle.ToString(serializer));
        Assert.That(bundle.Deserialize(table.GUID), Is.EqualTo(table));
    }
}