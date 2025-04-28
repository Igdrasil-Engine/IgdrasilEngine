using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine;

[Serializable, LimitCount]
public class Transform : RectBVH3DTransform<Transform>, ITransformable3D
{
    private Transform? _parent;
    private Vector3 _position = Vector3.Zero;
    private Vector3 _scale = Vector3.One;
    
    private Quaternion _rotation = Quaternion.Identity;
    private Vector3 _center = Vector3.Zero;
    
    private readonly List<Transform> _children = [];
    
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
    [SerializableField, ShowInInspector] public override Entity? Entity { get; protected set; }

    [SerializableField, ShowInInspector] public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            OnChangeInvoker();
        }
    }
    [SerializableField, ShowInInspector] public Vector3 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnChangeInvoker();
        }
    }
    [SerializableField, ShowInInspector] public Quaternion Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation.Equals(value)) return;
            _rotation = value;
            OnChangeInvoker();
        }
    }
    [SerializableField, ShowInInspector] public Vector3 Center
    {
        get => _center;
        set
        {
            _center = value;
            OnChangeInvoker();
        }
    }

    private Box3 _boundaryBox = new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);
    [SerializableField, ShowInInspector] public Box3 BoundaryBox
    {
        get => _boundaryBox;
        set
        {
            _boundaryBox = value;
            OnChangeInvoker();
        }
    }
    public override Box3 AABB
    {
        get
        {
            var transform = ToMatrix();
            var p1 = new Vector3(transform * new Vector4(BoundaryBox.Max.X, BoundaryBox.Max.Y, BoundaryBox.Max.Z, 1));
            var p2 = new Vector3(transform * new Vector4(BoundaryBox.Min.X, BoundaryBox.Max.Y, BoundaryBox.Max.Z, 1));
            var p3 = new Vector3(transform * new Vector4(BoundaryBox.Max.X, BoundaryBox.Min.Y, BoundaryBox.Max.Z, 1));
            var p4 = new Vector3(transform * new Vector4(BoundaryBox.Min.X, BoundaryBox.Min.Y, BoundaryBox.Max.Z, 1));
            var p5 = new Vector3(transform * new Vector4(BoundaryBox.Max.X, BoundaryBox.Max.Y, BoundaryBox.Min.Z, 1));
            var p6 = new Vector3(transform * new Vector4(BoundaryBox.Min.X, BoundaryBox.Max.Y, BoundaryBox.Min.Z, 1));
            var p7 = new Vector3(transform * new Vector4(BoundaryBox.Max.X, BoundaryBox.Min.Y, BoundaryBox.Min.Z, 1));
            var p8 = new Vector3(transform * new Vector4(BoundaryBox.Min.X, BoundaryBox.Min.Y, BoundaryBox.Min.Z, 1));
            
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

    // [ShowInInspector(false)] public Vector3 GlobalPosition
    // {
    //     get
    //     {
    //         if (_parent == null) return _position;
    //         return _parent.GlobalPosition + _position;
    //     }
    // }
    // [ShowInInspector(false)] public Vector3 GlobalScale
    // {
    //     get
    //     {
    //         if (_parent == null) return _scale;
    //         return _parent.GlobalScale + _scale;
    //     }
    // }
    // [ShowInInspector(false)] public Quaternion GlobalRotation
    // {
    //     get
    //     {
    //         if (_parent == null) return _rotation;
    //         return _parent.GlobalRotation + _rotation;
    //     }
    // }

    public void Apply(ref Matrix4x4 transform)
    { 
        _parent?.Apply(ref transform);
        Matrix4x4.Translate(ref transform, Position);
        Matrix4x4.Rotate(ref transform, Rotation, Center);
        Matrix4x4.Scale(ref transform, Scale, Center);
    }

    public Matrix4x4 ToMatrix()
    {
        var matrix = Matrix4x4.Identity;
        Apply(ref matrix);
        return matrix;
    }
    

    private void OnChangeInvoker()
    {
        Location?.Relocate();
        OnChange.Invoke(this);
    }
}