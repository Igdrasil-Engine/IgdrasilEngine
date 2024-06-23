using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Veldrid;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : IDrawable, ITransformable
{
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    [SerializableField] public string? TextureName;

    public void Create(RenderContext context, ResourceFactory factory)
    {
        
    }

    public void Render(RenderContext context, CommandList commandList)
    {
        
    }

    public void Dispose(RenderContext context)
    {
        
    }
}