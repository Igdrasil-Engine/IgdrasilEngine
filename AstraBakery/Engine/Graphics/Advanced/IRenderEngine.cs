using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Advanced;

public interface IRenderEngine
{
    public Vector2I ImageSize { get; set; }
    public RawImage Render(RenderScene scene);
}