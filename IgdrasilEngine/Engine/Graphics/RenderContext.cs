using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.SceneManagement;
using Veldrid;
using Veldrid.StartupUtilities;

namespace IgdrasilEngine.Engine.Graphics;

public class RenderContext
{
    public Framebuffer? Framebuffer;

    public void Create(ResourceFactory factory)
    {
        if (SceneManager.Current == null) return;
        
    }
    public void Render(CommandList commandList)
    {
        if (Framebuffer == null || SceneManager.Current == null) return;
        commandList.SetFramebuffer(Framebuffer);
        
    }
    public void Dispose()
    {
        
    }
}