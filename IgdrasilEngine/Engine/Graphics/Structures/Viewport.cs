using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public class Viewport
{
    private Box3 _view;
    private ICameraProjection? _projection;
    
    [SerializableField] public Vector2I ViewRect = new(1280, 720);
    [SerializableField] public Box3 View 
    { 
        get => _view;
        set
        {
            _view = value;
            CalculateViewTransform();
        }
    }
    [SerializableField] public Transform Transform { get; set; }
    [SerializableField] public CameraProjections? Projection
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

    public Viewport() { }

    public Viewport(Transform transform, Box3 view, CameraProjections projection)
    {
        Transform = transform;
        View = view;
        Projection = projection;
    }

    public Viewport(Transform transform, CameraProjections projection, 
        Vector2I screenSize, float width, float minZ, float maxZ)
    {
        Transform = transform;
        ViewRect = screenSize;
        var height = width * screenSize.Y / screenSize.X;
        View = new Box3(-width, -height, minZ, width, height, maxZ);
        Projection = projection;
    }


    private Matrix4x4 _wtv;
    private Matrix4x4 _vtw;
    
    // TODO: WTF With this functions???
    public Vector3 WorldToView(Vector3 vec)
    {
        var tm = Matrix3x3.Expand(Transform.ToMatrix());
        return new Vector3(_wtv * tm * new Vector4(vec));
    }
    public Vector3 ViewToWorld(Vector3 vec)
    {
        var tm = Matrix3x3.Expand(Transform.ToMatrix());
        return new Vector3(tm.Inverted() * _vtw * new Vector4(vec));
    }

    public Matrix4x4 WorldToView(Matrix4x4 mtx)
    {
        var tm = Matrix3x3.Expand(Transform.ToMatrix());
        return (_wtv * tm * mtx).Transpose;
    }

    public Matrix4x4 ViewToWorld(Matrix4x4 mtx)
    {
        var tm = Matrix3x3.Expand(Transform.ToMatrix());
        return tm.Inverted() * _vtw * mtx.Transpose;
    }
    public Vector2I ViewToScreen(Vector3 vec)
    {
        return new Vector2I(
            (int)((vec.X - View.Min.X) * ViewRect.X / (View.Max.X - View.Min.X)),
            (int)((View.Max.Y - vec.Y) * ViewRect.Y / (View.Max.Y - View.Min.Y))
        );
    }
    public Vector3 ScreenToView(Vector2I vec)
    {
        return new Vector3(
            (View.Max.X - View.Min.X) * vec.X / ViewRect.X + View.Min.X,
            View.Max.Y - (View.Max.Y - View.Min.Y) * vec.Y / ViewRect.Y,
            0
        );
    }
    public Vector2I WorldToScreen(Vector3 vec)
    {
        return ViewToScreen(WorldToView(vec));
    }
    public Vector3 ScreenToWorld(Vector2I vec)
    {
        return ViewToWorld(ScreenToView(vec));
    }

    public void CalculateViewTransform()
    {
        if (_projection == null) return; 
        _wtv = _projection.ComputeTransform(View);
        _vtw = _projection.ComputeTransformInverse(View);
    }

    public virtual void Start()
    {
        if (IgdrasilEngine.Context == null) return;
        IgdrasilEngine.Context.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }
    public virtual void Draw(IDrawable drawable, RenderState state)
    {
        if (IgdrasilEngine.Context == null) return;
        drawable.Draw(this, state);
    }
}