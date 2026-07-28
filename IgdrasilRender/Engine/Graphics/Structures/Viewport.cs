using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Представляет область просмотра камеры и связанные с ней преобразования.
/// </summary>
[Serializable]
public class Viewport
{
    /// <summary>
    /// Размер области просмотра в пикселях
    /// </summary>
    private IVector2 _viewRect = new(1280, 720);
    /// <summary>
    /// Область просмотра в мировых координатах
    /// </summary>
    private FBox3 _view;
    /// <summary>
    /// Проекция камеры
    /// </summary>
    private ICameraProjection? _projection;

    /// <summary>
    /// Размер области просмотра в пикселях
    /// </summary>
    [ShowInInspector, SerializableField]
    public IVector2 ViewRect
    {
        get => _viewRect;
        set
        {
            _viewRect = value;
            if (!RecomputeView) return;
            var size = View.HalfSize;
            var maxRect = int.Max(_viewRect.X, _viewRect.Y);
            var maxSize = float.Max(size.X, size.Y);
            size.X = maxSize * _viewRect.X / maxRect;
            size.Y = maxSize * _viewRect.Y / maxRect;
            var center = View.Center;
            View = new FBox3(center - size, center + size);
        }
    }
    
    /// <summary>
    /// Область просмотра в мировых координатах
    /// </summary>
    [SerializableField] 
    public FBox3 View 
    { 
        get => _view;
        set
        {
            _view = value;
            CalculateViewTransform();
        }
    }
    /// <summary>
    /// Преобразование камеры в мировых координатах
    /// </summary>
    private FMatrix4x4? _transform;

    /// <summary>
    /// Преобразование камеры в мировых координатах
    /// </summary>
    public FMatrix4x4? Transform
    {
        get => _transform;
        set
        {
            if (_transform == value) return;
            _transform = value;
            var tm = _transform ?? FMatrix4x4.Identity;
            WorldToViewMatrix = tm * _wtv;
        }
    }

    /// <summary>
    /// Проекция камеры
    /// </summary>
    [ShowInInspector, SerializableField] 
    public CameraProjections Projection
    {
        get
        {
            return _projection switch
            {
                OrthographicProjection => CameraProjections.Orthographic,
                PerspectiveProjection => CameraProjections.Perspective,
                InfinitePerspectiveProjection => CameraProjections.InfinitePerspective,
                _ => throw new IndexOutOfRangeException("Projection not supported!")
            };
        }
        set
        {
            _projection = value switch
            {
                CameraProjections.Orthographic => new OrthographicProjection(),
                CameraProjections.Perspective => new PerspectiveProjection(),
                CameraProjections.InfinitePerspective => new InfinitePerspectiveProjection(),
                _ => throw new IndexOutOfRangeException("Projection not supported!")
            };
            CalculateViewTransform();
        }
    }

    /// <summary>
    /// Автоматически изменять размер области просмотра при изменении размера окна
    /// </summary>
    [ShowInInspector, SerializableField] public bool AutoResize { get; set; } = true;
    /// <summary>
    /// Пересчитывать область просмотра при изменении размера окна
    /// </summary>
    [ShowInInspector, SerializableField] public bool RecomputeView { get; set; } = true;
    
    /// <summary>
    /// Создает новый экземпляр области просмотра с настройками по умолчанию.
    /// </summary>
    private Viewport() { }

    /// <summary>
    /// Создает новый экземпляр области просмотра с заданными параметрами.
    /// </summary>
    /// <param name="view">Область просмотра в мировых координатах</param>
    /// <param name="projection">Проекция камеры</param>
    public Viewport(FBox3 view, CameraProjections projection)
    {
        View = view;
        Projection = projection;
    }

    /// <summary>
    /// Создает новый экземпляр области просмотра с заданными параметрами.
    /// </summary>
    /// <param name="projection">Проекция камеры</param>
    /// <param name="screenSize">Размер экрана</param>
    /// <param name="size">Размер области просмотра</param>
    /// <param name="minZ">Минимальное значение по оси Z</param>
    /// <param name="maxZ">Максимальное значение по оси Z</param>
    public Viewport(CameraProjections projection, 
        IVector2 screenSize, float size, float minZ, float maxZ)
    {
        ViewRect = screenSize;
        size *= 0.5f;
        var maxSize = int.Max(screenSize.X, screenSize.Y);
        var width = size * screenSize.X / maxSize;
        var height = size * screenSize.Y / maxSize;
        View = new FBox3(-width, -height, minZ, width, height, maxZ);
        Projection = projection;
    }

    /// <summary>
    /// Матрица преобразования из мировых координат в координаты вида.
    /// </summary>
    private FMatrix4x4 _wtv;

    /// <summary>
    /// Матрица преобразования из мировых координат в координаты вида.
    /// </summary>
    public FMatrix4x4 WorldToViewMatrix { get; private set; }

    /// <summary>
    /// Матрица преобразования из координат вида в экранные координаты.
    /// </summary>
    public FMatrix3x3 ScreenToViewMatrix =>
        new(
            2,  0, -1,
            0, -2,  1,
            0,  0,  1
        );
    /// <summary>
    /// Матрица преобразования из экранных координат в координаты вида.
    /// </summary>
    public FMatrix3x3 ViewToScreenMatrix =>
        new(
            0.5f,  0,     0.5f,
            0,    -0.5f,  0.5f,
            0   ,  0,     1
        );

    /// <summary>
    /// Преобразует вектор из мировых координат в координаты вида.
    /// </summary>
    /// <param name="vec">Вектор в мировых координатах</param>
    /// <returns>Вектор в координатах вида</returns>
    public FVector3 WorldToView(FVector3 vec) => 
        new(WorldToViewMatrix * new FVector4(vec));
    /// <summary>
    /// Преобразует вектор из координат вида в мировые координаты.
    /// </summary>
    /// <param name="vec">Вектор в координатах вида</param>
    /// <returns>Вектор в мировых координатах</returns>
    public FVector3 ViewToWorld(FVector3 vec) => 
        new(WorldToViewMatrix.Inverse * new FVector4(vec));

    /// <summary>
    /// Преобразует матрицу из мировых координат в координаты вида.
    /// </summary>
    /// <param name="mtx">Матрица в мировых координатах</param>
    /// <returns>Матрица в координатах вида</returns>
    public FMatrix4x4 WorldToView(FMatrix4x4 mtx) => 
        WorldToViewMatrix * mtx;

    /// <summary>
    /// Преобразует матрицу из координат вида в мировые координаты.
    /// </summary>
    /// <param name="mtx">Матрица в координатах вида</param>
    /// <returns>Матрица в мировых координатах</returns>
    public FMatrix4x4 ViewToWorld(FMatrix4x4 mtx) => 
        mtx * WorldToViewMatrix.Inverse;

    /// <summary>
    /// Преобразует вектор из координат вида в экранные координаты.
    /// </summary>
    /// <param name="vec">Вектор в координатах вида</param>
    /// <returns>Вектор в экранных координатах</returns>
    public FVector2 ViewToScreen(FVector3 vec) =>
        new(
            (int)((vec.X + 1) * 0.5),
            (int)((1 - vec.Y) * 0.5)
        );
    /// <summary>
    /// Преобразует вектор из экранных координат в координаты вида.
    /// </summary>
    /// <param name="vec">Вектор в экранных координатах</param>
    /// <returns>Вектор в координатах вида</returns>
    public FVector3 ScreenToView(FVector2 vec) =>
        new(
            2f * vec.X - 1,
            1 - 2f * vec.Y,
            1
        );

    /// <summary>
    /// Преобразует вектор из мировых координат в экранные координаты.
    /// </summary>
    /// <param name="vec">Вектор в мировых координатах</param>
    /// <returns>Вектор в экранных координатах</returns>
    public FVector2 WorldToScreen(FVector3 vec) => 
        ViewToScreen(WorldToView(vec));
    /// <summary>
    /// Преобразует вектор из экранных координат в мировые координаты.
    /// </summary>
    /// <param name="vec">Вектор в экранных координатах</param>
    /// <returns>Вектор в мировых координатах</returns>
    public FVector3 ScreenToWorld(FVector2 vec) => 
        ViewToWorld(ScreenToView(vec));

    /// <summary>
    /// Вычисляет матрицу преобразования из мировых координат в координаты вида.
    /// </summary>
    public void CalculateViewTransform()
    {
        if (_projection == null) return; 
        _wtv = _projection.ComputeTransform(View);
    }

    /// <summary>
    /// Начинает использование области просмотра.
    /// </summary>
    public virtual void Start() => 
        Igdrasil.Window!.Window.Resize += Resize;

    /// <summary>
    /// Заканчивает использование области просмотра.
    /// </summary>
    public virtual void Stop() =>
        Igdrasil.Window!.Window.Resize -= Resize;

    /// <summary>
    /// Начинает рендеринг с использованием этой области просмотра.
    /// </summary>
    public virtual void StartRender()
    {
        if (Igdrasil.Context == null) return;
        Igdrasil.Context.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }
    /// <summary>
    /// Заканчивает рендеринг с использованием этой области просмотра.
    /// </summary>
    /// <param name="drawable">Объект для отрисовки</param>
    /// <param name="state">Состояние рендеринга</param>
    public virtual void Draw(IDrawable drawable, RenderState state)
    {
        if (Igdrasil.Context == null) return;
        drawable.Draw(this, state);
    }
    /// <summary>
    /// Изменяет размер области просмотра при изменении размера окна.
    /// </summary>
    /// <param name="rect">Новый размер окна</param>
    private void Resize(Vector2D<int> rect)
    {
        if (AutoResize) ViewRect = new IVector2(rect.X, rect.Y);
    }
}