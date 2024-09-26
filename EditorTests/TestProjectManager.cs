using IgdrasilEngineEditor.Tools.Building;

namespace EditorTests;

public class TestProjectManager
{
    private const string Path = @"D:\Projects\C#Projects\Auximun\EditorTests\Data\Test";
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestCreation()
    {
        ProjectManager.Init();
        ProjectManager.Create(Path, "Test", "0.5.0");
        ProjectManager.Update(_ => 0);
        ProjectManager.Unload();
        Assert.Pass();
    }

    [Test]
    public void TestLoading()
    {
        ProjectManager.Init();
        ProjectManager.Load(Path);
        File.Move(@$"{Path}\Assets\2D Pixel Dungeon Asset Pack\character and tileset\Dungeon_Tileset.png",
            @$"{Path}\Assets\2D Pixel Dungeon Asset Pack\Dungeon_Tileset.png");
        ProjectManager.Update(_ => 0);
        ProjectManager.Unload();
        File.Move(@$"{Path}\Assets\2D Pixel Dungeon Asset Pack\Dungeon_Tileset.png",
            @$"{Path}\Assets\2D Pixel Dungeon Asset Pack\character and tileset\Dungeon_Tileset.png");
        Assert.Pass();
    }
}