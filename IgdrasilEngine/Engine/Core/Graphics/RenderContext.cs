using System.Drawing;
using IgdrasilEngine.Editor.Attributes;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics;

public class RenderContext
{
    public Color ClearColor = Color.Black;
    public float zNear = 0f;
    public float zFar = 1000f;

    public void Clear()
    {
        GL.ClearColor(ClearColor);
        GL.Clear(ClearBufferMask.ColorBufferBit);
        
        GL.MatrixMode(MatrixMode.Projection);
        GL.LoadIdentity();
        GL.Ortho(-1.0, 1.0, -1.0, 1.0, zNear, zFar);
    }

    public void Draw(IDrawable drawable, RenderState state)
    {
        drawable.Draw(this, state);
    }
    
    public virtual void Display() {}
}