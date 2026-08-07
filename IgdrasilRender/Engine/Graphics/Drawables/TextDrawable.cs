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

#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics.Drawables;
/// <summary>
/// Отрисовываемый текстовый объект
/// </summary>
public class TextDrawable : GameObject, IDrawable, IFTransformable3D
{
    /// <summary>
    /// Масштаб, позиция, вращение текста
    /// </summary>
    public FVector3 Scale { get; set; } = FVector3.One;
    /// <summary>
    /// Позиция, вращение и центр текста
    /// </summary>
    public FVector3 Position { get; set; }
    /// <summary>
    /// Вращение текста
    /// </summary>
    public FQuaternion Rotation { get; set; } = FQuaternion.Identity;
    /// <summary>
    /// Центр трансформации текста
    /// </summary>
    public FVector3 Center { get; set; }

    /// <summary>
    /// Текст для отрисовки
    /// </summary>
    private string _text = "";
    /// <summary>
    /// Шрифт для отрисовки текста
    /// </summary>
    private Font? _font;

    /// <summary>
    /// Шрифт для отрисовки текста
    /// </summary>
    [SerializableField, ShowInInspector]
    public Font? Font
    {
        get => _font;
        set
        {
            _task?.Unload();
            _font = value;
            if (_task == null) return;
            _task.Font = _font;
            _task?.Load();
        }
    }
    /// <summary>
    /// Текст для отрисовки
    /// </summary>
    [SerializableField, ShowInInspector]
    public string Text
    {
        get => _text;
        set
        {
            _task?.Unload();
            _text = value;
            if (_task == null) return;
            _task.Text = _text;
            _task.Load();
        }
    }
    /// <summary>
    /// Режим смешивания текста
    /// </summary>
    [SerializableField, ShowInInspector] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    /// <summary>
    /// Режим смешивания текста
    /// </summary>
    [SerializableField, ShowInInspector] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;

    /// <summary>
    /// Задача загрузки текста
    /// </summary>
    private TextLoadingTask _task;
    /// <summary>
    /// Создает задачу загрузки текста
    /// </summary>
    public void Create()
    {
        _task = new TextLoadingTask
        {
            Text = Text,
            Font = Font
        };
        Igdrasil.AddLoadingTask(_task);
    }
    /// <summary>
    /// Рисует текстовый объект
    /// </summary>
    /// <param name="viewport">Текущий видовой экран</param>
    /// <param name="state">Текущее состояние рендеринга</param>
    /// <exception cref="RenderContextException">Если контекст рендеринга не инициализирован</exception>
    public void Draw(Viewport viewport, RenderState state)
    {
        if (_task is not { Loaded: true }) return;
        if (Igdrasil.Context == null)
            throw new RenderContextException();
        var material = state.Materials[0];
        if (material == null || !material.IsShaderExists()) return;
        var textureBuffer = Igdrasil.Context.GetTextureBuffer();
        if (Font?.Name == null || !textureBuffer.Contains(Font.Name)) return;
        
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
        textureBuffer[Font.Name].Bind();

        Igdrasil.Context.SetBlend(SourceBlend, DestinationBlend);
        var transform = new FMatrix4x4(state.Transform);
        IFTransformable3D.Apply(this, ref transform);
        // material.SetSystemProperties(Color, viewport.WorldToView(transform).Transpose);
        if (!material.Apply()) return;
        if (!material.ApplyBaseProperties(viewport, transform)) return;
        
        _task.Attributes.Bind();
        Igdrasil.Context.DrawElements(PrimitiveType.Triangles, 0,(uint)(6 * Text.Length), DrawElementsType.UnsignedInt);
        
        _task.Attributes.DisableAttribute(posAttr.Value);
        _task.Attributes.DisableAttribute(uvAttr.Value);
    }
    /// <summary>
    /// Освобождает ресурсы задачи загрузки текста
    /// </summary>
    public void Dispose()
    {
        _task.Unload();
        Igdrasil.RemoveLoadingTask(_task);
    }
    /// <summary>
    /// Получает габариты текстового объекта
    /// </summary>
    /// <returns>Габариты текстового объекта</returns>
    public FBox3 GetBounds() => new(-0.5f, -0.5f, -0.5f, 0.5f, 0.5f, 0.5f);
    /// <summary>
    /// Задача загрузки текста
    /// </summary>
    private class TextLoadingTask : GraphicsLoadingTask
    {
        /// <summary>
        /// Загружен ли текст
        /// </summary>
        public bool Loaded;
        /// <summary>
        /// Вершины текста
        /// </summary>
        public IVertexBuffer<float> Vertices;
        /// <summary>
        /// Треугольники текста
        /// </summary>
        public IVertexBuffer<uint> Triangles;
        /// <summary>
        /// Атрибуты вершины текста
        /// </summary>
        public IVertexAttributes Attributes;
        /// <summary>
        /// Шрифт для отрисовки текста
        /// </summary>
        public Font? Font;
        /// <summary>
        /// Текст для отрисовки
        /// </summary>
        public string Text;

        /// <summary>
        /// Загружает ресурсы задачи
        /// </summary>
        protected override void OnLoad()
        {
            if (Igdrasil.Context == null || Font == null) return;
            Attributes = Igdrasil.Context.CreateVertexAttributes();
            Vertices = Igdrasil.Context.CreateVertexBuffer<float>(BufferTargetARB.ArrayBuffer);
            var vertices = new float[16 * Text.Length];
            var triangles = new uint[6 * Text.Length];

            var x = 0f;
            for (var i = 0; i < Text.Length; i++)
            {
                var pos = 16 * i;
                var uv = Font.GetCharacterUV(Text[i]);
                var size = Font.GetCharacterSize(Text[i]);
                vertices[pos + 8] = vertices[pos + 12] = x;
                vertices[pos] = vertices[pos + 4] = x + size.X;
                vertices[pos + 5] = vertices[pos + 9] = 0;
                vertices[pos + 1] = vertices[pos + 13] = size.Y;
                vertices[pos + 2] = vertices[pos + 6] = uv.Max.X;
                vertices[pos + 3] = vertices[pos + 15] = uv.Max.Y;
                vertices[pos + 10] = vertices[pos + 14] = uv.Min.X;
                vertices[pos + 7] = vertices[pos + 11] = uv.Min.Y;
                x += size.X;
                pos = 6 * i;
                var trig = (uint)(4 * i);
                triangles[pos] = trig;
                triangles[pos + 1] = triangles[pos + 3] = trig + 1;
                triangles[pos + 2] = triangles[pos + 5] = trig + 3;
                triangles[pos + 4] = trig + 2;
            }
            Vertices.Load(vertices, BufferUsageARB.StaticDraw);
            Triangles = Igdrasil.Context.CreateVertexBuffer<uint>(BufferTargetARB.ElementArrayBuffer);
            Triangles.Load(triangles, BufferUsageARB.StaticDraw);
            Loaded = true;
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
            Loaded = false;
        }
        /// <summary>
        /// Возвращает строковое представление задачи
        /// </summary>
        /// <returns>Строковое представление задачи</returns>
        public override string ToString() => $"TextLoading task for '{Text}' with font '{Font?.Name}'";
    }
}