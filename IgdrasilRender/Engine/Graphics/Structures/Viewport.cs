using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public class Viewport
{
    private Vector2I _viewRect = new(1280, 720);
    private Box3 _view;
    private ICameraProjection? _projection;

    [ShowInInspector, SerializableField]
    public Vector2I ViewRect
    {
        get => _viewRect;
        set
        {
            _viewRect = value;
            if (!RecomputeView) return;
            var size = View.HalfSize;
            var maxRect = int.Max(_viewRect.X, _viewRect.Y);
            var maxSize = float.Max(size.X, size.Y);
            size.X = maxSize * _viewRect.X / maxRect;
            size.Y = maxSize * _viewRect.Y / maxRect;
            var center = View.Center;
            View = new Box3(center - size, center + size);
        }
    }
    
    [SerializableField] 
    public Box3 View 
    { 
        get => _view;
        set
        {
            _view = value;
            CalculateViewTransform();
        }
    }
    public Transform? Transform { get; set; }
    [ShowInInspector, SerializableField] 
    public CameraProjections Projection
    {
        get
        {
            return _projection switch
            {
                OrthographicProjection => CameraProjections.Orthographic,
                PerspectiveProjection => CameraProjections.Perspective,
                InfinitePerspectiveProjection => CameraProjections.InfinitePerspective,
                _ => throw new IndexOutOfRangeException("Projection not supported!")
            };
        }
        set
        {
            _projection = value switch
            {
                CameraProjections.Orthographic => new OrthographicProjection(),
                CameraProjections.Perspective => new PerspectiveProjection(),
                CameraProjections.InfinitePerspective => new InfinitePerspectiveProjection(),
                _ => throw new IndexOutOfRangeException("Projection not supported!")
            };
            CalculateViewTransform();
        }
    }

    [ShowInInspector, SerializableField] public bool AutoResize { get; set; } = true;
    [ShowInInspector, SerializableField] public bool RecomputeView { get; set; } = true;
    
    private Viewport() { }

    public Viewport(Box3 view, CameraProjections projection)
    {
        View = view;
        Projection = projection;
    }

    public Viewport(CameraProjections projection, 
        Vector2I screenSize, float size, float minZ, float maxZ)
    {
        ViewRect = screenSize;
        size *= 0.5f;
        var maxSize = int.Max(screenSize.X, screenSize.Y);
        var width = size * screenSize.X / maxSize;
        var height = size * screenSize.Y / maxSize;
        View = new Box3(-width, -height, minZ, width, height, maxZ);
        Projection = projection;
    }


    private Matrix4x4 _wtv;
    
    public Vector3 WorldToView(Vector3 vec)
    {
        var tm = Transform?.ToMatrix() ?? Matrix4x4.Identity;
        return new Vector3((tm * _wtv) * new Vector4(vec));
    }
    public Vector3 ViewToWorld(Vector3 vec)
    {
        var tm = Transform?.ToMatrix() ?? Matrix4x4.Identity;
        return new Vector3((tm * _wtv).Inverted() * new Vector4(vec));
    }

    public Matrix4x4 WorldToView(Matrix4x4 mtx)
    {
        var tm = Transform?.ToMatrix() ?? Matrix4x4.Identity;
        return tm * _wtv * mtx;
    }

    public Matrix4x4 ViewToWorld(Matrix4x4 mtx)
    {
        var tm = Transform?.ToMatrix() ?? Matrix4x4.Identity;
        return mtx * (tm * _wtv).Inverted();
    }
    public Vector2 ViewToScreen(Vector3 vec) =>
        new(
            (int)((vec.X + 1) * 0.5),
            (int)((1 - vec.Y) * 0.5)
        );

    public Vector3 ScreenToView(Vector2 vec) =>
        new(
            2f * vec.X - 1,
            1 - 2f * vec.Y,
            1
        );

    public static Matrix3x3 ScreenToViewMatrix() =>
        new(
            2,  0, -1,
            0, -2,  1,
            0,  0,  1
        );
    public static Matrix3x3 ViewToScreenMatrix() =>
        new(
            0.5f,  0,     0.5f,
            0,    -0.5f,  0.5f,
            0   ,  0,     1
        );

    public Vector2 WorldToScreen(Vector3 vec)
    {
        return ViewToScreen(WorldToView(vec));
    }
    public Vector3 ScreenToWorld(Vector2 vec)
    {
        return ViewToWorld(ScreenToView(vec));
    }

    public void CalculateViewTransform()
    {
        if (_projection == null) return; 
        _wtv = _projection.ComputeTransform(View) * new Matrix4x4(
            1,  0,  0,  0,
            0,  -1, 0,  0,
            0,  0,  1,  0,
            0,  0,  0,  1
        );
    }

    public virtual void Start()
    {
        Igdrasil.Window!.Window.Resize += Resize;
    }

    public virtual void Stop()
    {
        Igdrasil.Window!.Window.Resize -= Resize;
    }

    public virtual void StartRender()
    {
        if (Igdrasil.Context == null) return;
        Igdrasil.Context.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }
    public virtual void Draw(IDrawable drawable, RenderState state)
    {
        if (Igdrasil.Context == null) return;
        drawable.Draw(this, state);
    }

    private void Resize(Vector2D<int> rect)
    {
        if (AutoResize) ViewRect = new Vector2I(rect.X, rect.Y);
    }
}