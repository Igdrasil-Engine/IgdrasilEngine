using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Текстура для рендеринга сцены в текстуру
/// </summary>
public class RenderTexture : ITexture
{
    /// <summary>
    /// Размер текстуры, если она не была найдена при инициализации
    /// </summary>
    [SerializableField, ShowInInspector] private readonly IVector2? _textureSizeIfNoteExists;
    /// <summary>
    /// Имя текстуры в буфере текстур
    /// </summary>
    [SerializableField, ShowInInspector] public string TextureName { get; private set; }
    /// <summary>
    /// Ширина текстуры
    /// </summary>
    public uint Width { get; private set; }
    /// <summary>
    /// Высота текстуры
    /// </summary>
    public uint Height { get; private set; }
    /// <summary>
    /// Создает текстуру для рендеринга сцены в текстуру
    /// </summary>
    /// <param name="textureName">Имя текстуры</param>
    /// <param name="textureSizeIfNoteExists">Размер текстуры, если она не была найдена при инициализации</param>
    public RenderTexture(string textureName, IVector2? textureSizeIfNoteExists = null)
    {
        TextureName = textureName;
        _textureSizeIfNoteExists = textureSizeIfNoteExists;
        Igdrasil.AddLoadingTask(new RenderTextureLoadingTask(this));
    }
    /// <summary>
    /// Фреймбуфер для рендеринга в текстуру
    /// </summary>
    private IFramebuffer _framebuffer;
    /// <summary>
    /// Инициализирует текстуру для рендеринга
    /// </summary>
    /// <exception cref="NullReferenceException">Контекст не инициализирован</exception>
    /// <exception cref="Exception">Текстура не найдена и размер не был указан</exception>
    private void Initialize()
    {
        if (Igdrasil.Context == null)
            throw new NullReferenceException("Context not initialized!");
        var buffer = Igdrasil.Context.GetTextureBuffer();
        if (!buffer.Contains(TextureName))
        {
            if (!_textureSizeIfNoteExists.HasValue)
                throw new Exception($"Texture {TextureName} not found!");
            
            buffer[TextureName] = Igdrasil.Context.CreateTexture(new RawImage(
                (uint)_textureSizeIfNoteExists.Value.X,
                (uint)_textureSizeIfNoteExists.Value.Y)
            );
        }

        var texture = buffer[TextureName];
        Width = texture.Width;
        Height = texture.Height;
        _framebuffer = Igdrasil.Context.CreateFramebuffer(TextureName);
    }
    /// <summary>
    /// Привязывает текстуру для рендеринга
    /// </summary>
    public void Bind() => _framebuffer.Bind();
    /// <summary>
    /// Отвязывает текстуру и возвращает рендеринг на экран
    /// </summary>
    public void Unbind() => IFramebuffer.Screen?.Bind();
    /// <summary>
    /// Освобождает ресурсы текстуры
    /// </summary>
    public void Dispose() {
        _framebuffer.Dispose();
        GC.SuppressFinalize(this);
    }
    /// <summary>
    /// Задача загрузки текстуры для рендеринга
    /// </summary>
    /// <param name="texture">Текстура для рендеринга</param>
    private class RenderTextureLoadingTask(RenderTexture texture) : GraphicsLoadingTask
    {
        /// <summary>
        /// Выполняет задачу загрузки
        /// </summary>
        protected override void OnLoad() => texture.Initialize();

        /// <summary>
        /// Выполняет задачу выгрузки
        /// </summary>
        protected override void OnUnload() => texture.Dispose();
    }
    /// <summary>
    /// Указатель текстуры
    /// </summary>
    uint IPointable<uint>.Pointer => _framebuffer.Pointer;
}