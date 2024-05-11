using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Objects.Components;

public class Transform : Component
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

    [EditInInspector] public Vector2 Position;
    [EditInInspector] public Vector2 Scale = new(1, 1);
    
    [EditInInspector] public float Rotation;
    [EditInInspector] public Vector2 Center;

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
            if (_parent == null) return Position;
            return _parent.GlobalPosition + Position;
        }
    }
    public Vector2 GlobalScale
    {
        get
        {
            if (_parent == null) return Scale;
            return _parent.GlobalScale + Scale;
        }
    }
    public float GlobalRotation
    {
        get
        {
            if (_parent == null) return Rotation;
            return _parent.GlobalRotation + Rotation;
        }
    }

    public void Apply(ref Matrix3 transform)
    {
        _parent?.Apply(ref transform);
        
       TransformMath.Translate(ref transform, Position);
       TransformMath.Scale(ref transform, Scale, Center);
       TransformMath.Rotate(ref transform, Rotation, Center);
    }

    public Matrix3 ToMatrix()
    {
        var matrix = Matrix3.Identity;
        Apply(ref matrix);
        return matrix;
    }
}
