using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.ECS.Events;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.Physics.Components;

public class BoxCollider : RectBVH2DTransform<BoxCollider>, ITransformable
{
    private Entity? _entity;
    private Vector2 _center = Vector2.Zero;
    private Vector2 _size = Vector2.One;
    private float _rotation;

    public Event<Hit> OnCollision { get; } = new();
    
    public Entity? Entity
    {
        get => _entity;
        set
        {
            var transform = _entity?.GetFirstComponent<Transform>();
            if (transform != null) transform.Changed -= OnChange;

            _entity = value;
            
            transform = _entity?.GetFirstComponent<Transform>();
            if (transform is not null) transform.Changed += OnChange;
        }
    }

    public Vector2 Center
    {
        get => _center;
        set
        {
            _center = value;
            OnChange();
        }
    }

    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }

    public float Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            OnChange();
        }
    }

    private Matrix3x3 Transform
    {
        get
        {
            var transform = _entity?.GetFirstComponent<Transform>()?.ToMatrix() ?? Matrix3x3.Identity;
            ITransformable.Apply(this, ref transform);
            return transform;
        }
    }

    public BoxCollider(Entity entity)
    {
        Entity = entity;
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

    private readonly List<BoxCollider> _buffer = new();
    public void TestCollision()
    {
        FindNearest(0.1f, _buffer);
        foreach (var collider in _buffer)
        {
            
        }
        _buffer.Clear();
    }

    private void OnChange()
    {
        Location?.Relocate();
    }
}