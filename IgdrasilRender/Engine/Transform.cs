using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine;

/// <summary>
/// Компонент трансформации для 3D объектов
/// </summary>
[Serializable, LimitCount]
public class Transform : RectBVH3DTransform<Transform>, ITransformable3D
{
    /// <summary>
    /// Родительский трансформ
    /// </summary>
    private Transform? _parent;
    /// <summary>
    /// Локальная позиция
    /// </summary>
    private FVector3 _position = FVector3.Zero;
    /// <summary>
    /// Локальный масштаб
    /// </summary>
    private FVector3 _scale = FVector3.One;
    /// <summary>
    /// Локальное вращение
    /// </summary>
    private FQuaternion _rotation = FQuaternion.Identity;
    /// <summary>
    /// Дочерние трансформы
    /// </summary>
    private readonly List<Transform> _children = [];
    /// <summary>
    /// Родительский трансформ
    /// </summary>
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
    /// <summary>
    /// Сущность, к которой прикреплен этот компонент
    /// </summary>
    [SerializableField, ShowInInspector] public override Entity? Entity { get; protected set; }

    /// <summary>
    /// Позиция трансформа
    /// </summary>
    [SerializableField, ShowInInspector] public FVector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            OnChangeInvoker();
        }
    }
    /// <summary>
    /// Масштаб трансформа
    /// </summary>
    [SerializableField, ShowInInspector] public FVector3 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnChangeInvoker();
        }
    }
    /// <summary>
    /// Вращение трансформа
    /// </summary>
    [SerializableField, ShowInInspector] public FQuaternion Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation.Equals(value)) return;
            _rotation = value;
            OnChangeInvoker();
        }
    }
    /// <summary>
    /// Граничная коробка трансформа в локальных координатах
    /// </summary>
    private FBox3 _boundaryBox = new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);
    /// <summary>
    /// Граничная коробка трансформа в локальных координатах
    /// </summary>
    [SerializableField, ShowInInspector] public FBox3 BoundaryBox
    {
        get => _boundaryBox;
        set
        {
            _boundaryBox = value;
            OnChangeInvoker();
        }
    }
    /// <summary>
    /// Ограничивающая коробка трансформа в глобальных координатах
    /// </summary>
    public override FBox3 AABB
    {
        get
        {
            var transform = ToMatrix();
            var p1 = new FVector3(transform * new FVector4(BoundaryBox.Max.X, BoundaryBox.Max.Y, BoundaryBox.Max.Z, 1));
            var p2 = new FVector3(transform * new FVector4(BoundaryBox.Min.X, BoundaryBox.Max.Y, BoundaryBox.Max.Z, 1));
            var p3 = new FVector3(transform * new FVector4(BoundaryBox.Max.X, BoundaryBox.Min.Y, BoundaryBox.Max.Z, 1));
            var p4 = new FVector3(transform * new FVector4(BoundaryBox.Min.X, BoundaryBox.Min.Y, BoundaryBox.Max.Z, 1));
            var p5 = new FVector3(transform * new FVector4(BoundaryBox.Max.X, BoundaryBox.Max.Y, BoundaryBox.Min.Z, 1));
            var p6 = new FVector3(transform * new FVector4(BoundaryBox.Min.X, BoundaryBox.Max.Y, BoundaryBox.Min.Z, 1));
            var p7 = new FVector3(transform * new FVector4(BoundaryBox.Max.X, BoundaryBox.Min.Y, BoundaryBox.Min.Z, 1));
            var p8 = new FVector3(transform * new FVector4(BoundaryBox.Min.X, BoundaryBox.Min.Y, BoundaryBox.Min.Z, 1));

            return new FBox3(
                FVector3.ComponentMin(
                    FVector3.ComponentMin(
                        FVector3.ComponentMin(p1, p2),
                        FVector3.ComponentMin(p3, p4)
                    ),
                    FVector3.ComponentMin(
                        FVector3.ComponentMin(p5, p6),
                        FVector3.ComponentMin(p7, p8)
                    )
                ),
                FVector3.ComponentMax(
                    FVector3.ComponentMax(
                        FVector3.ComponentMax(p1, p2),
                        FVector3.ComponentMax(p3, p4)
                    ),
                    FVector3.ComponentMax(
                        FVector3.ComponentMax(p5, p6),
                        FVector3.ComponentMax(p7, p8)
                    )
                )
            );
        }
        protected set
        {
            // Do on demand
        }
    }
    /// <summary>
    /// Конструктор трансформа
    /// </summary>
    private Transform() { }
    /// <summary>
    /// Конструктор трансформа
    /// </summary>
    /// <param name="parent">Родительский трансформ</param>
    public Transform(Transform? parent = null) => Parent = parent;
    /// <summary>
    /// Количество дочерних трансформов
    /// </summary>
    /// <returns>Количество дочерних трансформов</returns>
    public int GetChildCount() => _children.Count;
    /// <summary>
    /// Получает дочерний трансформ по индексу
    /// </summary>
    /// <param name="index">Индекс дочернего трансформа</param>
    /// <returns>Дочерний трансформ</returns>
    public Transform GetChild(int index) => _children[index];

    // [ShowInInspector(false)] public FVector3 GlobalPosition
    // {
    //     get
    //     {
    //         if (_parent == null) return _position;
    //         return _parent.GlobalPosition + _position;
    //     }
    // }
    // [ShowInInspector(false)] public FVector3 GlobalScale
    // {
    //     get
    //     {
    //         if (_parent == null) return _scale;
    //         return _parent.GlobalScale + _scale;
    //     }
    // }
    // [ShowInInspector(false)] public FQuaternion GlobalRotation
    // {
    //     get
    //     {
    //         if (_parent == null) return _rotation;
    //         return _parent.GlobalRotation + _rotation;
    //     }
    // }

    /// <summary>
    /// Применяет трансформацию к матрице
    /// </summary>
    /// <param name="transform">Матрица трансформации</param>
    public void Apply(ref FMatrix4x4 transform)
    { 
        _parent?.Apply(ref transform);
        FMatrix4x4.Translate(ref transform, Position);
        FMatrix4x4.Rotate(ref transform, Rotation);
        FMatrix4x4.Scale(ref transform, Scale);
    }
    /// <summary>
    /// Преобразует трансформ в матрицу
    /// </summary>
    /// <returns>Матрица трансформации</returns>
    public FMatrix4x4 ToMatrix()
    {
        var matrix = FMatrix4x4.Identity;
        Apply(ref matrix);
        return matrix;
    }
    /// <summary>
    /// Вызывает событие изменения трансформа
    /// </summary>
    private void OnChangeInvoker()
    {
        Location?.Relocate();
        OnChange.Invoke(this);
    }
}