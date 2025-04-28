using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.Physics.Components;

[Serializable, LimitCount]
public abstract class AbstractBoxCollider3D : RectBVH3DTransform<AbstractBoxCollider3D>, ITransformable3D
{
    protected abstract Matrix4x4 BaseTransform { get; }
    protected abstract Entity? Source { get; }
    
    
    private Vector3 _center = Vector3.Zero;
    private Vector3 _scale = Vector3.One;
    private Vector3 _position = Vector3.Zero;
    private Quaternion _rotation = Quaternion.Identity;

    public GameEvent<Hit3D> OnCollision;

    
    public Vector3 Center
    {
        get => _center;
        set
        {
            _center = value;
            OnChangeInvoker();
        }
    }

    public Vector3 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnChangeInvoker();
        }
    }
    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            OnChangeInvoker();
        }
    }

    public Quaternion Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            OnChangeInvoker();
        }
    }

    public Matrix4x4 Transform
    {
        get
        {
            var transform = BaseTransform;
            ITransformable3D.Apply(this, ref transform);
            return transform;
        }
    }

    public override Box3 AABB
    {
        get
        {
            var transform = Transform;
            var p1 = new Vector3(transform * new Vector4(0.5f, 0.5f, 0.5f, 1));
            var p2 = new Vector3(transform * new Vector4(-0.5f, 0.5f, 0.5f, 1));
            var p3 = new Vector3(transform * new Vector4(0.5f, -0.5f, 0.5f, 1));
            var p4 = new Vector3(transform * new Vector4(-0.5f, -0.5f, 0.5f, 1));
            var p5 = new Vector3(transform * new Vector4(0.5f, 0.5f, -0.5f, 1));
            var p6 = new Vector3(transform * new Vector4(-0.5f, 0.5f, -0.5f, 1));
            var p7 = new Vector3(transform * new Vector4(0.5f, -0.5f, -0.5f, 1));
            var p8 = new Vector3(transform * new Vector4(-0.5f, -0.5f, -0.5f, 1));
            
            return new Box3(
                Vector3.ComponentMin(
                    Vector3.ComponentMin(
                        Vector3.ComponentMin(p1, p2),
                        Vector3.ComponentMin(p3, p4)
                    ),
                    Vector3.ComponentMin(
                        Vector3.ComponentMin(p5, p6),
                        Vector3.ComponentMin(p7, p8)
                    )
                ),
                Vector3.ComponentMax(
                    Vector3.ComponentMax(
                        Vector3.ComponentMax(p1, p2),
                        Vector3.ComponentMax(p3, p4)
                    ),
                    Vector3.ComponentMax(
                        Vector3.ComponentMax(p5, p6),
                        Vector3.ComponentMax(p7, p8)
                    )
                )
            );
        }
        protected set => throw new NotImplementedException();
    }

    private readonly List<AbstractBoxCollider3D> _buffer = new();
    public void TestCollision()
    {
        Collisions(_buffer);
        foreach (var collider in _buffer)
        {
            var point = MathUtils.BoxCollision(Vector3.One, Transform, Vector3.One, collider.Transform);
            if (!point.HasValue) return;
            
            var dir = new Vector3(collider.Transform.Inverted() * new Vector4(point.Value));
            var normal = MathF.Abs(dir.X) > MathF.Abs(dir.Y) && MathF.Abs(dir.X) > MathF.Abs(dir.Z) 
                ? new Vector3(MathF.Sign(dir.X), 0, 0) 
                : new Vector3(0, MathF.Sign(dir.Y), 0);

            OnCollision.Invoke(new Hit3D(Source, collider, point.Value, -normal));
            collider.OnCollision.Invoke(new Hit3D(collider.Source, this, point.Value, normal));
        }
        _buffer.Clear();
    }

    protected void OnChangeInvoker()
    {
        Location?.Relocate();
        OnChange.Invoke(this);
    }
}