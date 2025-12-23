using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Advanced;

public interface IRenderEngine
{
    public IVector2 ImageSize { get; set; }
    public RawImage Render(RenderScene scene);
}