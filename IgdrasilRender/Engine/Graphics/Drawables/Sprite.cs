using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Transformables;
using Silk.NET.OpenGL;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

namespace IgdrasilEngine.Engine.Graphics.Drawables;

/// <summary>
/// 2D спрайт для рендеринга текстурированных прямоугольников
/// </summary>
public class Sprite : GameObject, IDrawable, IFTransformable3D
{
    /// <summary>
    /// UV координаты спрайта
    /// </summary>
    private FBox2 _uv = new(0, 0, 1, 1);
    /// <summary>
    /// Масштаб спрайта
    /// </summary>
    public FVector3 Scale { get; set; } = FVector3.One;
    /// <summary>
    /// Позиция спрайта
    /// </summary>
    public FVector3 Position { get; set; }
    /// <summary>
    /// Вращение спрайта
    /// </summary>
    public FQuaternion Rotation { get; set; } = FQuaternion.Identity;

    /// <summary>
    /// Имя текстуры спрайта
    /// </summary>
    [SerializableField, ShowInInspector] public string? TextureName;
    /// <summary>
    /// UV координаты спрайта
    /// </summary>
    [SerializableField, ShowInInspector] public FBox2 UV
    {
        get => _uv;
        set
        {
            _task?.Unload();
            _uv = value;
            if (_task == null) return;
            _task.UV = _uv;
            _task.Load();
        }
    }
    
    /// <summary>
    /// Цвет исходного материала
    /// </summary>
    [SerializableField, ShowInInspector] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    /// <summary>
    /// Цвет целевого материала
    /// </summary>
    [SerializableField, ShowInInspector] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;
    /// <summary>
    /// Задача загрузки спрайта
    /// </summary>
    private SpriteLoadingTask _task;
    /// <summary>
    /// Создает задачу загрузки спрайта
    /// </summary>
    public void Create()
    {
        _task = new SpriteLoadingTask
        {
            UV = _uv
        };
        Igdrasil.AddLoadingTask(_task);
    }
    /// <summary>
    /// Рисует спрайт
    /// </summary>
    /// <param name="viewport">Видовой порт для рендеринга</param>
    /// <param name="state">Состояние рендеринга</param>
    /// <exception cref="RenderContextException">Если контекст рендеринга не инициализирован</exception>
    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (Igdrasil.Context == null)
            throw new RenderContextException();
        var material = state.Materials[0];
        if (material == null || !material.IsShaderExists()) return;
        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        if (TextureName == null || !textureBuffer.Contains(TextureName)) return;
        
        var posAttr = material.GetAttributeLocation("Position");
        if (!posAttr.HasValue) return;
        var uvAttr = material.GetAttributeLocation("UV");
        if (!uvAttr.HasValue) return;
        _task.Vertices.Bind();
        _task.Attributes.AddAttribute(posAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);
        _task.Attributes.AddAttribute(uvAttr.Value, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));
        
        _task.Attributes.EnableAttribute(posAttr.Value);
        _task.Attributes.EnableAttribute(uvAttr.Value);
        
        Igdrasil.Context.SetActiveTexture(TextureUnit.Texture0);
        textureBuffer[TextureName].Bind();

        Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
        var transform = new FMatrix4x4(state.Transform);
        IFTransformable3D.Apply(this, ref transform);
        // material.SetSystemProperties(Color, viewport.WorldToView(transform).Transpose);
        if (!material.Apply()) return;
        if (!material.ApplyBaseProperties(viewport, transform)) return;
        
        _task.Attributes.Bind();
        Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,6, DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }
    /// <summary>
    /// Освобождает ресурсы задачи загрузки спрайта
    /// </summary>
    public void Dispose()
    {
        if (_task == null) return;
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }
    /// <summary>
    /// Получает габариты спрайта
    /// </summary>
    /// <returns>Габариты спрайта</returns>
    public FBox3 GetBounds() => new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);
    /// <summary>
    /// Задача загрузки спрайта
    /// </summary>
    private class SpriteLoadingTask : GraphicsLoadingTask
    {
        /// <summary>
        /// Вершины спрайта
        /// </summary>
        public IVertexBuffer<float> Vertices;
        /// <summary>
        /// Треугольники спрайта
        /// </summary>
        public IVertexBuffer<uint> Triangles;
        /// <summary>
        /// Атрибуты вершины спрайта
        /// </summary>
        public IVertexAttributes Attributes;
        /// <summary>
        /// UV координаты спрайта
        /// </summary>
        public FBox2 UV;

        /// <summary>
        /// Загружает ресурсы задачи
        /// </summary>
        protected override void OnLoad()
        {
            if (Igdrasil.Context == null) return;
            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            Vertices.Load(new[]
            {
                0.5f,  0.5f, UV.Min.X, UV.Min.Y,  // top right
                0.5f, -0.5f, UV.Min.X, UV.Max.Y,  // bottom right
                -0.5f, -0.5f, UV.Max.X, UV.Max.Y,  // bottom left
                -0.5f,  0.5f, UV.Max.X, UV.Min.Y // top left
            }, BufferUsageARB.StaticDraw);
        
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load([
                0, 1, 3,   // first triangle
                1, 2, 3    // second triangle
            ], BufferUsageARB.StaticDraw);
        }
        /// <summary>
        /// Освобождает ресурсы задачи
        /// </summary>
        protected override void OnUnload()
        {
            if (Igdrasil.Context == null) return;
            Vertices.Dispose();
            Triangles.Dispose();
            Attributes.Dispose();
        }
        /// <summary>
        /// Возвращает строковое представление задачи
        /// </summary>
        /// <returns>Строковое представление задачи</returns>
        public override string ToString() => "SpriteLoadingTask";
    }
}