using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Windowing;

namespace EngineUnitTests;

[TestFixture]
public class WindowTest
{
    [Test]
    public void StartGameTest()
    {  
        var scene = new Scene();
        Igdrasil.Initialize(WindowOptions.Default, RenderEngine.OpenGL, 8);
        SceneManager.Add("scene", scene);
        Igdrasil.Start("scene");
    }
    
}