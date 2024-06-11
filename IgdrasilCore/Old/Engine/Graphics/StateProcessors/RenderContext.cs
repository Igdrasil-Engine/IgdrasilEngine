using System.Drawing;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.StateProcessors;

public class RenderContext : IDisposable
{
    public Color4<Rgba> ClearColor = Color4.Black;
    public Vector2i Viewport = new(1280, 720);
    public Box3 View = new(
        -1, -1, -1000, 
        1, 1, 1000);
    public Transform Transform { get; set; }

    private Matrix4 _wtv;
    private Matrix4 _vtw;
    public Vector3 WorldToView(Vector3 vec)
    {
        var (x, y, z, w) = _wtv * new Vector4(vec.X, vec.Y, vec.Z, 1);
        return new Vector3(x / w, y / w, z / w);
    }

    public Matrix4 WorldToView(Matrix4 mtx)
    {
        return _wtv * mtx;
    }
    public Vector3 ViewToWorld(Vector3 vec)
    {
        var (x, y, z, w) = _vtw * new Vector4(vec.X, vec.Y, vec.Z, 1);
        return new Vector3(x / w, y / w, z / w);
    }

    public Matrix4 ViewToWorld(Matrix4 mtx)
    {
        return _vtw * mtx;
    }
    public Vector2i ViewToScreen(Vector3 vec)
    {
        return new Vector2i(
            (int)((vec.X - View.Min.X) * Viewport.X / (View.Max.X - View.Min.X)),
            (int)(( View.Max.Y - vec.Y) * Viewport.Y / (View.Max.Y - View.Min.Y))
        );
    }
    public Vector3 ScreenToView(Vector2i vec)
    {
        return new Vector3(
            (View.Max.X - View.Min.X) * vec.X / Viewport.X + View.Min.X,
            View.Max.Y - (View.Max.Y - View.Min.Y) * vec.Y / Viewport.Y,
            0
        );
    }
    public Vector2i WorldToScreen(Vector3 vec)
    {
        return ViewToScreen(WorldToView(vec));
    }
    public Vector3 ScreenToWorld(Vector2i vec)
    {
        return ViewToWorld(ScreenToView(vec));
    }

    public void CalculateViewTransform()
    {
        _wtv = Matrix4.CreateOrthographicOffCenter(
            View.Min.X, View.Max.X,
            View.Min.Y, View.Max.Y,
            View.Min.Z, View.Max.Z
        );
        var mtx = Transform.ToMatrix();
        TransformMath.Scale(ref mtx, 0.1f);
        _wtv *= TransformMath.Expand(mtx);
        _vtw = _wtv.Inverted();
    }

    public virtual void Start()
    {
        CalculateViewTransform();
    }
    public void Clear()
    {
        GL.ClearColor(ClearColor);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(0);
    }
    public virtual void Draw(IDrawable drawable, RenderState state)
    {
        drawable.Draw(this, state);
    }
    public virtual void Display() { }

    public virtual void Dispose() { }
}