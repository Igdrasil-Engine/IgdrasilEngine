using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public class Viewport
{
    private IVector2 _viewRect = new(1280, 720);
    private FBox3 _view;
    private ICameraProjection? _projection;

    [ShowInInspector, SerializableField]
    public IVector2 ViewRect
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
            View = new FBox3(center - size, center + size);
        }
    }
    
    [SerializableField] 
    public FBox3 View 
    { 
        get => _view;
        set
        {
            _view = value;
            CalculateViewTransform();
        }
    }
    private FMatrix4x4? _transform;

    public FMatrix4x4? Transform
    {
        get => _transform;
        set
        {
            if (_transform == value) return;
            _transform = value;
            var tm = _transform ?? FMatrix4x4.Identity;
            WorldToViewMatrix = tm * _wtv;
        }
    }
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

    public Viewport(FBox3 view, CameraProjections projection)
    {
        View = view;
        Projection = projection;
    }

    public Viewport(CameraProjections projection, 
        IVector2 screenSize, float size, float minZ, float maxZ)
    {
        ViewRect = screenSize;
        size *= 0.5f;
        var maxSize = int.Max(screenSize.X, screenSize.Y);
        var width = size * screenSize.X / maxSize;
        var height = size * screenSize.Y / maxSize;
        View = new FBox3(-width, -height, minZ, width, height, maxZ);
        Projection = projection;
    }


    private FMatrix4x4 _wtv;

    public FMatrix4x4 WorldToViewMatrix { get; private set; }

    public FMatrix3x3 ScreenToViewMatrix =>
        new(
            2,  0, -1,
            0, -2,  1,
            0,  0,  1
        );
    public FMatrix3x3 ViewToScreenMatrix =>
        new(
            0.5f,  0,     0.5f,
            0,    -0.5f,  0.5f,
            0   ,  0,     1
        );
    
    public FVector3 WorldToView(FVector3 vec)
    {
        return new FVector3(WorldToViewMatrix * new FVector4(vec));
    }
    public FVector3 ViewToWorld(FVector3 vec)
    {
        return new FVector3(WorldToViewMatrix.Inverse * new FVector4(vec));
    }

    public FMatrix4x4 WorldToView(FMatrix4x4 mtx)
    {
        return WorldToViewMatrix * mtx;
    }

    public FMatrix4x4 ViewToWorld(FMatrix4x4 mtx)
    {
        return mtx * WorldToViewMatrix.Inverse;
    }
    public FVector2 ViewToScreen(FVector3 vec) =>
        new(
            (int)((vec.X + 1) * 0.5),
            (int)((1 - vec.Y) * 0.5)
        );

    public FVector3 ScreenToView(FVector2 vec) =>
        new(
            2f * vec.X - 1,
            1 - 2f * vec.Y,
            1
        );

    public FVector2 WorldToScreen(FVector3 vec)
    {
        return ViewToScreen(WorldToView(vec));
    }
    public FVector3 ScreenToWorld(FVector2 vec)
    {
        return ViewToWorld(ScreenToView(vec));
    }

    public void CalculateViewTransform()
    {
        if (_projection == null) return; 
        _wtv = _projection.ComputeTransform(View);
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
        if (AutoResize) ViewRect = new IVector2(rect.X, rect.Y);
    }
}