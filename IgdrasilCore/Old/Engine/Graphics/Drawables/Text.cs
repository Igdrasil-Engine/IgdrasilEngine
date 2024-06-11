using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Font;
using IgdrasilEngine.Engine.Graphics.Structures.Shading;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Text : GameObject, ITransformable, IDrawable
{
    public string Content = "";
    public float FontSize = 1;
    public IFont? Font;

    
    public void Draw(RenderContext context, RenderState state)
    {
        Font?.Draw(this, context, state);
    }

    public virtual void ApplyTextEffects(ref Matrix4 transform, Shader shader)
    {
        
    }

    public Box2 GetBounds()
    {
        if (Font == null) return new Box2(0, 0, 0, 0);
        var bounds = Font.GetBounds(Content);
        return new Box2(
            bounds.Min * FontSize,
            bounds.Max * FontSize
        );
    }

    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }
}