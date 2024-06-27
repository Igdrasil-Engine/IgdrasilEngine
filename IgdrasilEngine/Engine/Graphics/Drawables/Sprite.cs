using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces;
using IgdrasilEngine.Engine.Graphics.Interfaces;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : IDrawable, ITransformable
{
    
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    [SerializableField] public string? MaterialName;
    [SerializableField] public string? TextureName;
    [SerializableField] public Vector4 Color = Vector4.One;

    [SerializableField] public float ZIndex;


    public void Create(IRenderContext context)
    {
        
    }

    public void Render(IRenderContext context)
    {
        
    }

    public void Dispose(IRenderContext context)
    {
        
    }
}