using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Objects.Components;

public class Transform : BVH2DTransform<Transform>, ITransformable
{
    private Transform? _parent;
    private readonly List<Transform> _children = new();

    [SerializableField] [EditInInspector] public Transform? Parent
    {
        get => _parent;
        set
        {
            _parent?._children.Remove(this);
            _parent = value;
            _parent?._children.Add(this);
        }
    }
    [SerializableField] public Entity Entity { get; private set; }

    [SerializableField] [EditInInspector] public Vector2 Position
    {
        get => _position;
        set
        {
            if (_position == value) return;
            _position = value;
            Location?.Relocate();
        }
    }
    [SerializableField] [EditInInspector] public Vector2 Scale
    {
        get => _scale;
        set
        {
            if (_scale == value) return;
            _scale = value;
            Location?.Relocate();
        }
    }
    [SerializableField] [EditInInspector] public float Rotation
    {
        get => _rotation;
        set
        {
            if (System.Math.Abs(_rotation - value) < float.Epsilon) return;
            _rotation = value;
            Location?.Relocate();
        }
    }
    [SerializableField] [EditInInspector] public Vector2 Center
    {
        get => _center;
        set
        {
            if (_center == value) return;
            _center = value;
            Location?.Relocate();
        }
    }

    private Vector2 _position;
    private Vector2 _scale = new(1, 1);
    
    private float _rotation;
    private Vector2 _center;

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

    public override Content Serialize(Container container)
    {
        var content = new Content(GetType(), GUID);
        if (Parent != null)
            content.Links.Add("Parent", container.AddContent(Parent));
        content.Links.Add("Entity", container.AddContent(Entity));
        content.Links.Add("Position", container.AddContent(Position));
        content.Links.Add("Scale", container.AddContent(Scale));
        content.Links.Add("Rotation", container.AddContent(Rotation));
        content.Links.Add("Center", container.AddContent(Center));
        
        return content;
    }

    public override object Deserialize(Content data, Container container)
    {
        Transform? parent = null;
        if (data.Links.TryGetValue("Parent", out var link) && link.HasValue)
            parent = container.GetObjectByGUID(link.Value) as Transform;
        
        if (!data.Links.TryGetValue("Entity", out var entityGuid) || !entityGuid.HasValue)
            throw new IOException("Transform parsing error! Entity value is incorrect!");
        if (container.GetObjectByGUID(entityGuid.Value) is not Entity entity)
            throw new IOException("Transform parsing error! Entity value is incorrect!");
        var transform = new Transform(entity, parent);
        
        if (!data.Links.TryGetValue("Position", out var positionGuid) || !positionGuid.HasValue)
            throw new IOException("Transform parsing error! Position value is incorrect!");
        if (container.GetObjectByGUID(positionGuid.Value) is not Vector2 position)
            throw new IOException("Transform parsing error! Position value is incorrect!");
        transform.Position = position;
        
        if (!data.Links.TryGetValue("Scale", out var scaleGuid) || !scaleGuid.HasValue)
            throw new IOException("Transform parsing error! Scale value is incorrect!");
        if (container.GetObjectByGUID(scaleGuid.Value) is not Vector2 scale)
            throw new IOException("Transform parsing error! Scale value is incorrect!");
        transform.Scale = scale;
        
        if (!data.Links.TryGetValue("Rotation", out var rotationGuid) || !rotationGuid.HasValue)
            throw new IOException("Transform parsing error! Rotation value is incorrect!");
        if (container.GetObjectByGUID(rotationGuid.Value) is not float rotation)
            throw new IOException("Transform parsing error! Rotation value is incorrect!");
        transform.Rotation = rotation;
        
        if (!data.Links.TryGetValue("Center", out var centerGuid) || !centerGuid.HasValue)
            throw new IOException("Transform parsing error! Center value is incorrect!");
        if (container.GetObjectByGUID(centerGuid.Value) is not Vector2 center)
            throw new IOException("Transform parsing error! Center value is incorrect!");
        transform.Center = center;
        
        return transform;
    }
}
