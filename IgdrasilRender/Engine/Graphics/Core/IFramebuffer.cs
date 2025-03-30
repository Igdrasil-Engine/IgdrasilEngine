using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IFramebuffer : IDisposable, IPointable<uint>
{
    public static IFramebuffer? Screen
    {
        get
        {
            return Igdrasil.Context?.CreateFramebuffer(0, () => 
                new Vector2I(Igdrasil.Window.Window.Size.X, Igdrasil.Window.Window.Size.Y));
        }
    }

    public ITexture? Texture { get; }
    public void Bind();
}