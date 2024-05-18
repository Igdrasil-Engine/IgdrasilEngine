using System.Drawing;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Objects.Components;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.StateProcessors;

public class WindowRenderContext : RenderContext
{
    public readonly VertexAttributes Attributes;
    public readonly VertexBuffer<float> Vertices;
    public readonly VertexBuffer<uint> Triangles;
    
    public WindowRenderContext()
    {
        Attributes = new VertexAttributes();
        Vertices = new VertexBuffer<float>(BufferTarget.ArrayBuffer);
        Vertices.Load(new float[9 * 256], BufferUsageHint.DynamicDraw);
        Attributes.AddAttribute(0, 3, VertexAttribPointerType.Float, false, 9 * sizeof(float), 0);
        Attributes.AddAttribute(1, 4, VertexAttribPointerType.Float, false, 9 * sizeof(float), 3 * sizeof(float));
        Attributes.AddAttribute(2, 2, VertexAttribPointerType.Float, false, 9 * sizeof(float), 7 * sizeof(float));
        
        Triangles = new VertexBuffer<uint>(BufferTarget.ElementArrayBuffer);
        Triangles.Load(new uint[3 * 256], BufferUsageHint.DynamicDraw);
        
    }
    
    
    public override void Draw(IDrawable drawable, RenderState state)
    {
        Attributes.EnableAttribute(0);
        Attributes.EnableAttribute(1);
        Attributes.EnableAttribute(2);
        
        base.Draw(drawable, state);
    }

    public override void Dispose()
    {
        Vertices.Dispose();
        Triangles.Dispose();
    }
}