using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using SFML.System;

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

    [EditInInspector] public Vector2f Position;
    [EditInInspector] public Vector2f Scale = new(1, 1);
    
    [EditInInspector] public float Rotation;
    [EditInInspector] public Vector2f RotationCenter;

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

    public Vector2f GlobalPosition
    {
        get
        {
            if (_parent == null) return Position;
            return _parent.GlobalPosition + Position;
        }
    }
    public Vector2f GlobalScale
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

    public void Apply(ref SFML.Graphics.Transform transform)
    {
        _parent?.Apply(ref transform);
        transform.Translate(Position);
        transform.Scale(Scale);
        transform.Rotate(Rotation, RotationCenter);
    }
}
