using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Windowing;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace EngineUnitTests;

[TestFixture]
public class WindowTest
{
    [Test]
    public void StartGameTest()
    {  
        var scene = new Scene();
        Igdrasil.Initialize(WindowOptions.Default, 8);
        SceneManager.Add("scene", scene);
        Igdrasil.Start("scene");
    }
    
}