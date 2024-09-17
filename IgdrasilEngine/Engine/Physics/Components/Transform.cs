using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.BVH.Point;

namespace IgdrasilEngine.Engine.Physics.Components;

[Serializable]
public class Transform : PointBVH2DTransform<Transform>, ITransformable
{
    private Transform? _parent;
    private Vector2 _position = Vector2.Zero;
    private Vector2 _scale = Vector2.One;
    
    private float _rotation;
    private Vector2 _center = Vector2.Zero;
    
    private readonly List<Transform> _children = new();
    
    [SerializableField] [EditInInspector] public Transform? Parent
    {
        get => _parent;
        set
        {
            if (_parent != null)
            {
                _parent._children.Remove(this);
                _parent.Changed -= OnChange;
            }
            
            _parent = value;
            
            if (_parent != null)
            {
                _parent._children.Add(this);
                _parent.Changed += OnChange;
            }
        }
    }
    [SerializableField] public Entity Entity { get; private set; }

    [EditInInspector] public Vector2 Position
    {
        get => _position;
        set
        {
            _position = value;
            OnChange();
        }
    }
    [EditInInspector] public Vector2 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnChange();
        }
    }
    [SerializableField] [EditInInspector] public float Rotation
    {
        get => _rotation;
        set
        {
            if (MathF.Abs(_rotation - value) < float.Epsilon) return;
            _rotation = value;
            OnChange();
        }
    }
    [SerializableField] [EditInInspector] public Vector2 Center
    {
        get => _center;
        set
        {
            _center = value;
            OnChange();
        }
    }

    public override Vector2 TreePosition
    {
        get => new( ToMatrix() * new Vector3(0, 0, 1));
        protected set => throw new NotImplementedException();
    }

    public Transform(Entity entity, Transform? parent = null)
    {
        Entity = entity;
        Parent = parent;
    }

    public int GetChildCount() => _children.Count;
    public Transform GetChild(int index)
    {
        return _children[index];
    }

    public Vector2 GlobalPosition
    {
        get
        {
            if (_parent == null) return _position;
            return _parent.GlobalPosition + _position;
        }
    }
    public Vector2 GlobalScale
    {
        get
        {
            if (_parent == null) return _scale;
            return _parent.GlobalScale + _scale;
        }
    }
    public float GlobalRotation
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

    public event Action? Changed;
    

    private void OnChange()
    {
        Location?.Relocate();
        Changed?.Invoke();
    }
}