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
        Igdrasil.InitializeWindow(WindowOptions.Default);
        SceneManager.Initialize();
        SceneManager.Add("scene", scene);
        SceneManager.Load("scene");
        Igdrasil.Start();
    }
    
}