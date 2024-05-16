using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Sprite : IDrawable, ITransformable
{
    private readonly uint[] _triangles = {
        0, 1, 3,   // first triangle
        1, 2, 3    // second triangle
    };
    private readonly float[] _data = new float[36];

    public readonly Texture Texture;
    public Color4 Color = Color4.White;

    public Sprite(Texture texture)
    {
        Texture = texture;
    }

    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    public void Draw(RenderContext context, RenderState state)
    {
        if (context is not WindowRenderContext ctx) return;
        var outside = true;
        for (var i = 0; i < 4; i++)
        {
            var b = (i & 2) == 2;
            float b1 = b ? 0 : 1;
            float b0 = (i & 1) == 1 ^ b ? 0 : 1;
            var p = state.Transform * new Vector3(b1 - 0.5f, b0 - 0.5f, 1);
            p.Z = state.ZIndex;
            p = context.WorldToView(p);
            if (outside 
                && context.View.Min.X - 1 <= p.X 
                && p.X <= context.View.Max.X + 1 
                && context.View.Min.Y - 1  <= p.Y  
                && p.Y <= context.View.Max.Y + 1) outside = false;
            var shift = i * 9;
            _data[shift] = p.X;
            _data[shift + 1] = p.Y;
            _data[shift + 2] = p.Z;
            
            _data[shift + 3] = Color.R;
            _data[shift + 4] = Color.G;
            _data[shift + 5] = Color.B;
            _data[shift + 6] = Color.A;
            
            _data[shift + 7] = b1;
            _data[shift + 8] = b0;
        }
        if (outside) return;
        // var p11 = state.Transform * new Vector3(0.5f, 0.5f, 1);
        // var p10 = state.Transform * new Vector3(0.5f, -0.5f, 1);
        // var p01 = state.Transform * new Vector3(-0.5f, -0.5f, 1);
        // var p00 = state.Transform * new Vector3(-0.5f, 0.5f, 1);
        // ctx.Vertices.Update(new float[]
        // {
        //     p11.X, p11.Y, state.ZIndex, Color.R, Color.G, Color.B, Color.A, 1.0f, 1.0f, // top right
        //     p10.X, p10.Y, state.ZIndex, Color.R, Color.G, Color.B, Color.A, 1.0f, 0.0f, // bottom right
        //     p01.X, p01.Y, state.ZIndex, Color.R, Color.G, Color.B, Color.A, 0.0f, 0.0f, // bottom left
        //     p00.X, p00.Y, state.ZIndex, Color.R, Color.G, Color.B, Color.A, 0.0f, 1.0f, // top left
        // });
        
        ctx.Vertices.ResetIndex();
        ctx.Triangles.ResetIndex();
        ctx.Vertices.Update(_data);
        ctx.Triangles.Update(_triangles);
        
        GL.BlendFunc(state.BaseBlend, state.DrawableBlend);
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, Texture.Handle);
        if (state.Material?.Shader == null)
            GL.UseProgram(0);
        else
        {
            state.Material.Shader.Apply();
            state.Material.SetProperties(context);
        }
        ctx.Vertices.BindVAO();
        GL.DrawElements(BeginMode.Triangles, 6, DrawElementsType.UnsignedInt, 0);
    }

    public Box2 GetBounds()
    {
        return new Box2(-0.5f, -0.5f, 0.5f, 0.5f);
    }
}