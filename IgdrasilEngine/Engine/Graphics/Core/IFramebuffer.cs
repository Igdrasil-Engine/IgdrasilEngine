using IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IFramebuffer : IDisposable
{
    public static IFramebuffer? Screen => Igdrasil.Context?.CreateFramebuffer(0);
    
    public ITexture? Texture { get; }
    public void Bind();
}