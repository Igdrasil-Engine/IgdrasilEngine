using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Objects.Components;

public class Transform : BVH2DTransform<Transform>, ITransformable, Component
{
    [EditInInspector] private Transform? _parent;
    private readonly List<Transform> _children = new();

    public Transform? Parent
    {
        get => _parent;
        set
        {
            _parent?._children.Remove(this);
            _parent = value;
            _parent?._children.Add(this);
        }
    }
    public Entity Entity { get; private set; }

    public Vector2 Position
    {
        get => _position;
        set
        {
            if (_position == value) return;
            _position = value;
            Location?.Relocate();
        }
    }
    public Vector2 Scale
    {
        get => _scale;
        set
        {
            if (_scale == value) return;
            _scale = value;
            Location?.Relocate();
        }
    }
    public float Rotation
    {
        get => _rotation;
        set
        {
            if (System.Math.Abs(_rotation - value) < float.Epsilon) return;
            _rotation = value;
            Location?.Relocate();
        }
    }
    public Vector2 Center
    {
        get => _center;
        set
        {
            if (_center == value) return;
            _center = value;
            Location?.Relocate();
        }
    }

    [EditInInspector] private Vector2 _position;
    [EditInInspector] private Vector2 _scale = new(1, 1);
    
    [EditInInspector] private float _rotation;
    [EditInInspector] private Vector2 _center;

    public Transform(Entity entity, Transform? parent = null)
    {
        Entity = entity;
        _parent = parent;
        _parent?._children.Add(this);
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

    public void Apply(ref Matrix3 transform)
    { 
        _parent?.Apply(ref transform);
        TransformMath.Translate(ref transform, Position);
        TransformMath.Rotate(ref transform, Rotation, Center);
        TransformMath.Scale(ref transform, Scale, Center);
    }

    public Matrix3 ToMatrix()
    {
        var matrix = Matrix3.Identity;
        Apply(ref matrix);
        return matrix;
    }

    protected internal override Vector2 TreePosition
    {
        get => GlobalPosition;
        set {}
    }
}
