using IgdrasilEngine.Engine.Graphics.Core.OpenGL;

namespace IgdrasilEngine.Engine.Graphics;

public static class OpenGL
{
    public static void Initialize() => 
        GameWindow.AddRenderEngine(
            "OpenGL", 
            tasks => new GLPipeline(tasks)
        );
}