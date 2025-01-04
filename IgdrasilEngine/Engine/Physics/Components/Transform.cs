using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.BVH.Point;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.Physics.Components;

[Serializable, LimitCount]
public class Transform : RectBVH2DTransform<Transform>, ITransformable
{
    private Transform? _parent;
    private Vector2 _position = Vector2.Zero;
    private Vector2 _scale = Vector2.One;
    
    private float _rotation;
    private Vector2 _center = Vector2.Zero;
    
    private readonly List<Transform> _children = new();
    
    [SerializableField, ShowInInspector] public Transform? Parent
    {
        get => _parent;
        set
        {
            if (_parent != null)
            {
                _parent._children.Remove(this);
                _parent.OnChange.Remove(OnChangeInvoker);
            }
            
            _parent = value;
            
            if (_parent != null)
            {
                _parent._children.Add(this);
                _parent.OnChange.Add(OnChangeInvoker);
            }
        }
    }
    [SerializableField, ShowInInspector] public override Entity? Entity { get; internal set; }

    [SerializableField, ShowInInspector] public Vector2 Position
    {
        get => _position;
        set
        {
            _position = value;
            OnChangeInvoker();
        }
    }
    [SerializableField, ShowInInspector] public Vector2 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnChangeInvoker();
        }
    }
    [SerializableField, ShowInInspector] public float Rotation
    {
        get => _rotation;
        set
        {
            if (MathF.Abs(_rotation - value) < float.Epsilon) return;
            _rotation = value;
            OnChangeInvoker();
        }
    }
    [SerializableField, ShowInInspector] public Vector2 Center
    {
        get => _center;
        set
        {
            _center = value;
            OnChangeInvoker();
        }
    }

    private Box2 _boundaryBox = new(-0.5f, -0.5f, 0.5f, 0.5f);
    [SerializableField, ShowInInspector] public Box2 BoundaryBox
    {
        get => _boundaryBox;
        set
        {
            _boundaryBox = value;
            OnChangeInvoker();
        }
    }
    public override Box2 AABB
    {
        get
        {
            var transform = ToMatrix();
            
            var p1 = new Vector2(transform * new Vector3(BoundaryBox.Max.X, BoundaryBox.Max.Y, 1));
            var p2 = new Vector2(transform * new Vector3(BoundaryBox.Min.X, BoundaryBox.Max.Y, 1));
            var p3 = new Vector2(transform * new Vector3(BoundaryBox.Max.X, BoundaryBox.Min.Y, 1));
            var p4 = new Vector2(transform * new Vector3(BoundaryBox.Min.X, BoundaryBox.Min.Y, 1));
            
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

    private Transform() { }

    public Transform(Transform? parent = null)
    {
        Parent = parent;
    }

    public int GetChildCount() => _children.Count;
    public Transform GetChild(int index)
    {
        return _children[index];
    }

    [ShowInInspector(false)] public Vector2 GlobalPosition
    {
        get
        {
            if (_parent == null) return _position;
            return _parent.GlobalPosition + _position;
        }
    }
    [ShowInInspector(false)] public Vector2 GlobalScale
    {
        get
        {
            if (_parent == null) return _scale;
            return _parent.GlobalScale + _scale;
        }
    }
    [ShowInInspector(false)] public float GlobalRotation
    {
        get
        {
            if (_parent == null) return _rotation;
            return _parent.GlobalRotation + _rotation;
        }
    }

    public void Apply(ref Matrix3x3 transform)
    { 
        _parent?.Apply(ref transform);
        Matrix3x3.Translate(ref transform, Position);
        Matrix3x3.Rotate(ref transform, Rotation, Center);
        Matrix3x3.Scale(ref transform, Scale, Center);
    }

    public Matrix3x3 ToMatrix()
    {
        var matrix = Matrix3x3.Identity;
        Apply(ref matrix);
        return matrix;
    }
    

    private void OnChangeInvoker()
    {
        Location?.Relocate();
        OnChange.Invoke(this);
    }
}