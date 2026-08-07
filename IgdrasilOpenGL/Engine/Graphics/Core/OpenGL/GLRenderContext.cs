using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// OpenGL реализация контекста рендера
/// </summary>
/// <remarks>
/// <see cref="GLRenderContext"/> предоставляет высокоуровневый интерфейс для работы с OpenGL.
/// Управляет созданием шейдеров, текстур, буферов и другими GPU-ресурсами.
/// </remarks>
internal class GLRenderContext : IRenderContext
{
    /// <summary>
    /// OpenGL API контекст
    /// </summary>
    /// <remarks>Используется для всех OpenGL вызовов</remarks>
    private readonly GL _gl;
    
    /// <summary>
    /// Буфер созданных шейдеров с доступом по имени
    /// </summary>
    /// <remarks>Хранит все активные шейдеры, загруженные в этом контексте</remarks>
    private readonly Buffer<IShader> _shaderBuffer = new();
    
    /// <summary>
    /// Буфер созданных текстур с доступом по имени
    /// </summary>
    /// <remarks>Хранит все активные текстуры, загруженные в этом контексте</remarks>
    private readonly Buffer<ITexture> _textureBuffer = new();

    /// <summary>
    /// Создает контекст рендера OpenGL
    /// </summary>
    /// <param name="gl">OpenGL API контекст из Silk.NET</param>
    /// <remarks>
    /// Контекст должен быть создан только после инициализации OpenGL API.
    /// Обычно это происходит в <see cref="GLPipeline.OnLoad"/>.
    /// </remarks>
    public GLRenderContext(GL gl)
    {
        _gl = gl;
    }

    /// <summary>
    /// Создает шейдер из скомпилированной программы
    /// </summary>
    /// <param name="shaderProgram">Скомпилированная программа шейдера</param>
    /// <returns>OpenGL реализация интерфейса IShader</returns>
    /// <remarks>
    /// Используется для загрузки кешированного шейдера (ускоренная загрузка).
    /// Данные должны быть получены из <see cref="GLShader.Export"/>.
    /// </remarks>
    public IShader CreateShader(CompiledShaderProgram shaderProgram) => new GLShader(_gl, shaderProgram);

    /// <summary>
    /// Очищает выбранные буферы текущего фреймбуфера
    /// </summary>
    /// <param name="mask">Флаги буферов для очистки (Color, Depth, Stencil)</param>
    /// <remarks>
    /// Перед вызовом обычно устанавливается цвет очистки через <see cref="ClearColor"/>.
    /// </remarks>
    public void Clear(ClearBufferMask mask) => _gl.Clear(mask);

    /// <summary>
    /// Устанавливает цвет для очистки буфера цвета
    /// </summary>
    /// <param name="color">Цвет в формате RGBA (0.0 - 1.0)</param>
    public void ClearColor(FVector4 color) => 
        _gl.ClearColor(color.X, color.Y, color.Z, color.W);

    /// <summary>
    /// Получает буфер со всеми созданными шейдерами
    /// </summary>
    /// <returns>Буфер шейдеров с доступом по имени</returns>
    public Buffer<IShader> GetShaderBuffer() => _shaderBuffer;

    /// <summary>
    /// Получает буфер со всеми созданными текстурами
    /// </summary>
    /// <returns>Буфер текстур с доступом по имени</returns>
    public Buffer<ITexture> GetTextureBuffer() => _textureBuffer;

    /// <summary>
    /// Создает вершинный буфер для хранения данных вершин
    /// </summary>
    /// <typeparam name="T">Тип вершины (должен быть unmanaged)</typeparam>
    /// <param name="target">Цель буфера (Array, ElementArray и т.д.)</param>
    /// <returns>OpenGL реализация интерфейса IVertexBuffer</returns>
    /// <remarks>
    /// Используется для хранения и управления данными вершин на GPU.
    /// </remarks>
    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged => 
        new GLVertexBuffer<T>(_gl, target);

    /// <summary>
    /// Создает объект атрибутов вершин (VAO)
    /// </summary>
    /// <returns>OpenGL реализация интерфейса IVertexAttributes</returns>
    /// <remarks>
    /// VAO описывает расположение и формат данных вершин в VBO.
    /// </remarks>
    public IVertexAttributes CreateVertexAttributes() => 
        new GLVertexAttributes(_gl);

    /// <summary>
    /// Создает текстуру из изображения в памяти
    /// </summary>
    /// <param name="image">Исходное изображение (RawImage)</param>
    /// <returns>OpenGL реализация интерфейса ITexture</returns>
    /// <remarks>
    /// Автоматически загружает изображение на GPU и генерирует мипмапы.
    /// </remarks>
    public ITexture CreateTexture(RawImage image) => 
        new GLTexture(_gl, image);

    /// <summary>
    /// Устанавливает активный текстурный блок
    /// </summary>
    /// <param name="unit">Текстурный блок (Texture0, Texture1 и т.д.)</param>
    /// <remarks>
    /// Последующие операции с текстурой будут влиять на этот блок.
    /// </remarks>
    public void SetActiveTexture(TextureUnit unit) => 
        _gl.ActiveTexture(unit);

    /// <summary>
    /// Устанавливает режим растеризации полигонов
    /// </summary>
    /// <param name="face">Какие полигоны (Front, Back, FrontAndBack)</param>
    /// <param name="mode">Режим отрисовки (Fill, Line, Point)</param>
    /// <remarks>
    /// Полезно для отладки (режим каркаса) или специальных эффектов.
    /// </remarks>
    public void SetPolygonMode(TriangleFace face, PolygonMode mode) => 
        _gl.PolygonMode(face, mode);

    /// <summary>
    /// Устанавливает функцию смешивания цветов
    /// </summary>
    /// <param name="source">Коэффициент для исходного цвета</param>
    /// <param name="destination">Коэффициент для целевого цвета</param>
    /// <remarks>
    /// Используется для отрисовки прозрачных объектов с правильным смешиванием.
    /// </remarks>
    public void SetBlend(BlendingFactor source, BlendingFactor destination) => 
        _gl.BlendFunc(source, destination);

    /// <summary>
    /// Включает или отключает проверку глубины.
    /// </summary>
    /// <param name="enabled">Включить проверку глубины</param>
    public void SetDepthTest(bool enabled)
    {
        if (enabled)
            _gl.Enable(EnableCap.DepthTest);
        else
            _gl.Disable(EnableCap.DepthTest);
    }

    /// <summary>
    /// Создает шейдер из исходного текста
    /// </summary>
    /// <param name="shaders">Список скриптов шейдеров (vertex, fragment и т.д.)</param>
    /// <returns>OpenGL реализация интерфейса IShader</returns>
    /// <remarks>
    /// Компилирует шейдеры и линкует программу. Медленнее, чем загрузка скомпилированного.
    /// </remarks>
    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders) => 
        new GLShader(_gl, shaders);

    /// <summary>
    /// Отрисовывает массив вершин
    /// </summary>
    /// <param name="primitiveType">Тип примитива (Triangle, TriangleStrip и т.д.)</param>
    /// <param name="shift">Смещение в буфере (в вершинах)</param>
    /// <param name="size">Количество вершин для отрисовки</param>
    /// <remarks>
    /// Отрисовывает данные из текущего VAO и VBO.
    /// </remarks>
    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size) => 
        _gl.DrawArrays(primitiveType, shift, size);

    /// <summary>
    /// Отрисовывает элементы по индексам
    /// </summary>
    /// <param name="primitiveType">Тип примитива (Triangle, TriangleStrip и т.д.)</param>
    /// <param name="shift">Смещение в буфере индексов</param>
    /// <param name="size">Количество индексов для отрисовки</param>
    /// <param name="type">Тип данных индексов (UnsignedByte, UnsignedShort и т.д.)</param>
    /// <remarks>
    /// Более гибкий способ отрисовки с использованием индексных буферов.
    /// </remarks>
    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type)
    {
        unsafe
        {
            _gl.DrawElements(primitiveType, size, type, (void*)shift);
        }
    }

    /// <summary>
    /// Создает фреймбуфер для отрисовки в текстуру
    /// </summary>
    /// <param name="textureName">Имя текстуры из буфера текстур</param>
    /// <returns>Фреймбуфер или null если текстура не найдена</returns>
    /// <remarks>
    /// Текстура должна быть предварительно загружена в <see cref="GetTextureBuffer"/>.
    /// </remarks>
    public IFramebuffer? CreateFramebuffer(string textureName)
    { 
        if (!_textureBuffer.Contains(textureName)) return null;
        var id = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, id);
        var texture = _textureBuffer[textureName];
        texture.Bind();
        return new GLFramebuffer(_gl, 
            (GLTexture)texture, 
            () => new IVector2((int) texture.Width, (int) texture.Height),
            id);
    }

    /// <summary>
    /// Создает фреймбуфер для существующего буфера (например, экран)
    /// </summary>
    /// <param name="id">OpenGL идентификатор фреймбуфера (0 для экрана)</param>
    /// <param name="viewportSize">Функция для получения текущего размера вьюпорта</param>
    /// <returns>OpenGL реализация интерфейса IFramebuffer</returns>
    /// <remarks>
    /// Используется для работы с системным фреймбуфером (id=0) или внешними фреймбуферами.
    /// </remarks>
    public IFramebuffer CreateFramebuffer(uint id, Func<IVector2> viewportSize) => 
        new GLFramebuffer(_gl, null, viewportSize, id);
}
