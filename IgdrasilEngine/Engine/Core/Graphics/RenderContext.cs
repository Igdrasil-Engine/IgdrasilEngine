using System.Drawing;
using IgdrasilEngine.Editor.Attributes;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics;

public class RenderContext
{
    public Color ClearColor = Color.Black;

    public void Clear()
    {
        GL.ClearColor(ClearColor);
        GL.Clear(ClearBufferMask.ColorBufferBit);
        
        GL.MatrixMode(MatrixMode.Projection);
        GL.LoadIdentity();
        GL.Ortho(-1.0, 1.0, -1.0, 1.0, 0.0, 4.0);

    }

    public void Draw(Drawable drawable)
    {
        drawable.Draw(this);
    }
    
    public virtual void Update() {}
}