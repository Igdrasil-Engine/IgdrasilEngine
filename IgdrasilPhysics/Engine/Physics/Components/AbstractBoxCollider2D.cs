using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.Physics.Components;

[Serializable, LimitCount]
public abstract class AbstractBoxCollider2D : RectBVH2DTransform<AbstractBoxCollider2D>, ITransformable2D
{
    protected abstract Matrix3x3 BaseTransform { get; }
    protected abstract Entity? Source { get; }
    
    
    private Vector2 _center = Vector2.Zero;
    private Vector2 _scale = Vector2.One;
    private Vector2 _position = Vector2.Zero;
    private float _rotation;

    public GameEvent<Hit2D> OnCollision;

    
    public Vector2 Center
    {
        get => _center;
        set
        {
            _center = value;
            OnChangeInvoker();
        }
    }

    public Vector2 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnChangeInvoker();
        }
    }
    public Vector2 Position
    {
        get => _position;
        set
        {
            _position = value;
            OnChangeInvoker();
        }
    }

    public float Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            OnChangeInvoker();
        }
    }

    public Matrix3x3 Transform
    {
        get
        {
            var transform = BaseTransform;
            ITransformable2D.Apply(this, ref transform);
            return transform;
        }
    }

    public override Box2 AABB
    {
        get
        {
            var transform = Transform;
            var p1 = new Vector2(transform * new Vector3(0.5f, 0.5f, 1));
            var p2 = new Vector2(transform * new Vector3(-0.5f, 0.5f, 1));
            var p3 = new Vector2(transform * new Vector3(0.5f, -0.5f, 1));
            var p4 = new Vector2(transform * new Vector3(-0.5f, -0.5f, 1));
            
            return new Box2(
                Vector2.ComponentMin(
                    Vector2.ComponentMin(p1, p2),
                    Vector2.ComponentMin(p3, p4)
                ),
                Vector2.ComponentMax(
                    Vector2.ComponentMax(p1, p2), 
                    Vector2.ComponentMax(p3, p4)
                )
            );
        }
        protected set => throw new NotImplementedException();
    }

    private readonly List<AbstractBoxCollider2D> _buffer = new();
    public void TestCollision()
    {
        Collisions(_buffer);
        foreach (var collider in _buffer)
        {
            var point = MathUtils.BoxCollision(Vector2.One, Transform, Vector2.One, collider.Transform);
            if (!point.HasValue) return;
            
            var dir = new Vector2(collider.Transform.Inverted() * new Vector3(point.Value));
            var normal = MathF.Abs(dir.X) > MathF.Abs(dir.Y) 
                ? new Vector2(MathF.Sign(dir.X), 0) 
                : new Vector2(0, MathF.Sign(dir.Y));

            OnCollision.Invoke(new Hit2D(Source, collider, point.Value,-normal));
            collider.OnCollision.Invoke(new Hit2D(collider.Source, this, point.Value, normal));
        }
        _buffer.Clear();
    }

    protected void OnChangeInvoker()
    {
        Location?.Relocate();
        OnChange.Invoke(this);
    }
}