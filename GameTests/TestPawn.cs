using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using OmnioFramework.Pawns;

namespace GameTests;

public class TestPawn
{
    private Pawn _pawn;
    [SetUp]
    public void Setup()
    {
        _pawn = new Pawn
        {
            Strength = 8,
            Intelligence = 20,
            Wisdom = 11,
            Charisma = 14,
            Dexterity = 8,
            Constitution = 10
        };
    }

    [Test]
    public void TestSerialization()
    {
        var bundle = new AssetBundle();
        bundle.Serialize(_pawn);
        
        var serializer = new AssetBundleYamlSerializer();
        bundle = serializer.Deserialize(serializer.Serialize(bundle));
        Console.WriteLine(bundle.ToString(serializer));
        Assert.That(bundle.Deserialize(_pawn.GUID), Is.EqualTo(_pawn));
    }
}