using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Transformables;
using Silk.NET.OpenGL;

#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics.Drawables;

/// <summary>
/// Отрисовка линии по набору точек
/// </summary>
public class LineDrawable : GameObject, IDrawable, IFTransformable3D
{
    /// <summary>
    /// Масштаб, позиция и вращение линии
    /// </summary>
    public FVector3 Scale { get; set; } = FVector3.One;
    /// <summary>
    /// Позиция линии
    /// </summary>
    public FVector3 Position { get; set; }
    /// <summary>
    /// Вращение линии
    /// </summary>
    public FQuaternion Rotation { get; set; } = FQuaternion.Identity;
    /// <summary>
    /// Набор точек линии
    /// </summary>
    private FVector2[]? _line;

    /// <summary>
    /// Набор точек линии
    /// </summary>
    [SerializableField]
    public FVector2[]? Line
    {
        get => _line;
        set
        {
            _line = value;
            if (_line == null || _task == null) return;
            _task.Quality = _line.Length;
            _task.Unload();
            _task.Load();
        }
    }

    /// <summary>
    /// Толщина линии
    /// </summary>
    [SerializableField] public float Thickness = 0.01f;

    /// <summary>
    /// Временные данные для отрисовки линии
    /// </summary>
    private readonly uint[] _triangles = new uint[6];
    /// <summary>
    /// Временные данные для отрисовки линии
    /// </summary>
    private readonly float[] _data = new float[4];
    /// <summary>
    /// Задача загрузки кривой
    /// </summary>
    private CurveLoadingTask _task;
    /// <summary>
    /// Создает задачу загрузки линии
    /// </summary>
    public void Create()
    {
        _task = new CurveLoadingTask();
        if (_line != null)
            _task.Quality = _line.Length;
        Igdrasil.AddLoadingTask(_task);
    }
    /// <summary>
    /// Отрисовывает линию
    /// </summary>
    /// <param name="viewport">Видовая область для отрисовки</param>
    /// <param name="state">Состояние рендеринга</param>
    /// <exception cref="RenderContextException">Если контекст рендеринга не инициализирован</exception>
    public void Draw(Viewport viewport, RenderState state)
    {
        if (Igdrasil.Context == null)
            throw new RenderContextException();
        var material = state.Materials[0];
        if (material == null || !material.IsShaderExists()) return;
        if (Line == null) return;
        
        var posAttr = material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        _task.Attributes.EnableAttribute(posAttr.Value);
        
        _task.Vertices.ResetIndex();
        _task.Triangles.ResetIndex();
        uint count = 0;
        uint index = 0;
        var prev = Line[0];
        var curr = Line[1];
        var normal = new FVector2(
            curr.Y - prev.Y,
            prev.X - curr.X
        ).Normalized * Thickness;
        _data[0] = prev.X + normal.X;
        _data[1] = prev.Y + normal.Y;
        _data[2] = prev.X - normal.X;
        _data[3] = prev.Y - normal.Y;
        _task.Vertices.Update(_data);
        for (var i = 1; i < Line.Length; i++)
        {
            index += 2;
            curr = Line[i];
            normal = new FVector2(
                curr.Y - prev.Y,
                prev.X - curr.X
            ).Normalized * Thickness;
            
            _data[0] = curr.X + normal.X;
            _data[1] = curr.Y + normal.Y;
            _data[2] = curr.X - normal.X;
            _data[3] = curr.Y - normal.Y;
            _task.Vertices.Update(_data);
            
            
            _triangles[0] = index - 2;
            _triangles[1] = index - 1;
            _triangles[2] = index + 1;
            _triangles[3] = index - 2;
            _triangles[4] = index + 1;
            _triangles[5] = index;
            _task.Triangles.Update(_triangles);
            count += 6;
            prev = curr;
        }
        
        var transform = new FMatrix4x4(state.Transform);
        IFTransformable3D.Apply(this, ref transform);
        // material.SetSystemProperties(Color, viewport.WorldToView(transform).Transpose);
        if (!material.Apply()) return;
        if (!material.ApplyBaseProperties(viewport, transform)) return;
        
        _task.Attributes.Bind();
        Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0, count, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
    }
    /// <summary>
    /// Освобождает ресурсы задачи загрузки линии
    /// </summary>
    public void Dispose()
    {
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }
    /// <summary>
    /// Получает габариты линии
    /// </summary>
    /// <returns>Габариты линии</returns>
    public FBox3 GetBounds() => new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);
    /// <summary>
    /// Задача загрузки кривой
    /// </summary>
    private class CurveLoadingTask : GraphicsLoadingTask
    {
        /// <summary>
        /// Качество кривой (количество точек)
        /// </summary>
        public IVertexBuffer<float> Vertices;
        /// <summary>
        /// Треугольники кривой
        /// </summary>
        public IVertexBuffer<uint> Triangles;
        /// <summary>
        /// Атрибуты вершины кривой
        /// </summary>
        public IVertexAttributes Attributes;
        /// <summary>
        /// Качество кривой (количество точек)
        /// </summary>
        public int Quality;

        /// <summary>
        /// Загружает ресурсы задачи
        /// </summary>
        protected override void OnLoad()
        {
            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new float[Quality * 4], BufferUsageARB.StaticDraw);
        
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(new uint[Quality * 6], BufferUsageARB.StaticDraw);
        }
        /// <summary>
        /// Освобождает ресурсы задачи
        /// </summary>
        protected override void OnUnload()
        {
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
        /// <summary>
        /// Возвращает строковое представление задачи
        /// </summary>
        /// <returns>Строковое представление задачи</returns>
        public override string ToString() => "CurveLoadingTask";
    }
}