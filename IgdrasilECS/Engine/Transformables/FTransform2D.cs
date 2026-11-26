using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Utils.BVH;

namespace IgdrasilEngine.Engine.Transformables;

/// <summary>
/// Компонент трансформации для 3D объектов
/// </summary>
[Serializable, LimitCount]
public class FTransform2D : FBVH2DTransform<FTransform2D>, IFTransformable2D
{
    /// <summary>
    /// Родительский трансформ
    /// </summary>
    private FTransform2D? _parent;
    /// <summary>
    /// Локальная позиция
    /// </summary>
    private FVector2 _position = FVector2.Zero;
    /// <summary>
    /// Локальный масштаб
    /// </summary>
    private FVector2 _scale = FVector2.One;
    /// <summary>
    /// Локальное вращение
    /// </summary>
    private float _rotation = 0;
    /// <summary>
    /// Дочерние трансформы
    /// </summary>
    private readonly List<FTransform2D> _children = [];
    /// <summary>
    /// Родительский трансформ
    /// </summary>
    [SerializableField, ShowInInspector] public FTransform2D? Parent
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
    [SerializableField, ShowInInspector] public override Entity? Entity { get; protected internal set; }

    /// <summary>
    /// Позиция трансформа
    /// </summary>
    [SerializableField, ShowInInspector] public FVector2 Position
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
    [SerializableField, ShowInInspector] public FVector2 Scale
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
    [SerializableField, ShowInInspector] public float Rotation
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
    private FBox2 _boundaryBox = new(-0.5f, -0.5f, 0.5f, 0.5f);
    /// <summary>
    /// Граничная коробка трансформа в локальных координатах
    /// </summary>
    [SerializableField, ShowInInspector] public FBox2 BoundaryBox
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
    public override FBox2 AABB
    {
        get
        {
            var transform = ToMatrix();
            var p1 = new FVector2(transform * new FVector3(BoundaryBox.Max.X, BoundaryBox.Max.Y, 1));
            var p2 = new FVector2(transform * new FVector3(BoundaryBox.Min.X, BoundaryBox.Max.Y, 1));
            var p3 = new FVector2(transform * new FVector3(BoundaryBox.Max.X, BoundaryBox.Min.Y, 1));
            var p4 = new FVector2(transform * new FVector3(BoundaryBox.Min.X, BoundaryBox.Min.Y, 1));

            return new FBox2(
                FVector2.ComponentMin(
                    FVector2.ComponentMin(p1, p2),
                    FVector2.ComponentMin(p3, p4)
                ),
                FVector2.ComponentMax(
                    FVector2.ComponentMax(p1, p2),
                    FVector2.ComponentMax(p3, p4)
                )
            );
        }
    }
    /// <summary>
    /// Конструктор трансформа
    /// </summary>
    private FTransform2D() { }
    /// <summary>
    /// Конструктор трансформа
    /// </summary>
    /// <param name="parent">Родительский трансформ</param>
    public FTransform2D(FTransform2D? parent = null) => Parent = parent;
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
    public FTransform2D GetChild(int index) => _children[index];

    // [ShowInInspector(false)] public FVector2 GlobalPosition
    // {
    //     get
    //     {
    //         if (_parent == null) return _position;
    //         return _parent.GlobalPosition + _position;
    //     }
    // }
    // [ShowInInspector(false)] public FVector2 GlobalScale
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
    public void Apply(ref FMatrix3x3 transform)
    { 
        _parent?.Apply(ref transform);
        FMatrix3x3.Translate(ref transform, Position);
        FMatrix3x3.Rotate(ref transform, Rotation);
        FMatrix3x3.Scale(ref transform, Scale);
    }
    /// <summary>
    /// Преобразует трансформ в матрицу
    /// </summary>
    /// <returns>Матрица трансформации</returns>
    public FMatrix3x3 ToMatrix()
    {
        var matrix = FMatrix3x3.Identity;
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
