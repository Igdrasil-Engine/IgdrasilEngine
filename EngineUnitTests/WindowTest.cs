using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.SceneManagement;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace EngineUnitTests;

[TestFixture]
public class WindowTest
{
    [Test]
    public void StartGameTest()
    {  
        var scene = new Scene();
        Igdrasil.InitializeWindow(WindowOptions.Default, 8);
        SceneManager.Initialize();
        SceneManager.Add("scene", scene);
        SceneManager.Load("scene");
        Igdrasil.Start();
    }
    
}