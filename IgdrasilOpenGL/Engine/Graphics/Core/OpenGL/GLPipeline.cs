using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// OpenGL реализация графического пайплайна
/// </summary>
/// <remarks>
/// <see cref="GLPipeline"/> реализует интерфейс <see cref="IGraphicsPipeline"/> для работы с OpenGL.
/// Управляет инициализацией, загрузкой ресурсов и очисткой GPU-ресурсов при использовании OpenGL.
/// Поддерживает Depth Test и Blending по умолчанию.
/// </remarks>
internal class GLPipeline : IGraphicsPipeline
{
    /// <summary>
    /// OpenGL API контекст для выполнения команд
    /// </summary>
    /// <remarks>Инициализируется в <see cref="OnLoad"/> после создания окна</remarks>
    private GL _gl;
    
    /// <summary>
    /// Контекст рендера OpenGL с буферами и утилитами
    /// </summary>
    /// <remarks>Создается и управляется <see cref="OnLoad"/></remarks>
    private GLRenderContext _context;
    
    /// <summary>
    /// Загрузчики графических ресурсов (шейдеры, текстуры)
    /// </summary>
    /// <remarks>Выполняются при загрузке пайплайна и выгружаются при очистке</remarks>
    private readonly List<GraphicsLoadingTask> _loaders;

    /// <summary>
    /// Создает OpenGL пайплайн с заданными загрузчиками ресурсов
    /// </summary>
    /// <param name="loaders">Список загрузчиков графических ресурсов для выполнения при инициализации</param>
    /// <remarks>
    /// На этом этапе окно еще не создано. Все инициализации GPU откладываются до <see cref="OnLoad"/>.
    /// </remarks>
    internal GLPipeline(List<GraphicsLoadingTask> loaders) => _loaders = loaders;
    
    /// <summary>
    /// Контекст рендера OpenGL для выполнения операций рендера
    /// </summary>
    /// <remarks>Доступен только после вызова <see cref="OnLoad"/></remarks>
    public IRenderContext Context => _context;
    
    /// <summary>
    /// Инициализация параметров окна для OpenGL до создания окна
    /// </summary>
    /// <param name="options">Параметры окна Silk.NET для модификации</param>
    /// <remarks>
    /// Устанавливает API по умолчанию (GraphicsAPI.Default) для текущей платформы.
    /// Вызывается до создания Silk.NET окна.
    /// </remarks>
    public void OnInit(ref Silk.NET.Windowing.WindowOptions options) => 
        options.API = GraphicsAPI.Default;

    /// <summary>
    /// Загрузка OpenGL контекста и инициализация ресурсов
    /// </summary>
    /// <param name="window">Окно игры с созданным Silk.NET окном</param>
    /// <remarks>
    /// Выполняет следующие шаги:
    /// 1. Получает OpenGL API из окна
    /// 2. Создает <see cref="GLRenderContext"/>
    /// 3. Выполняет все загрузчики ресурсов
    /// 4. Включает Depth Test и Blending
    /// Вызывается после создания Silk.NET окна, перед пользовательским OnLoad.
    /// </remarks>
    public void OnLoad(GameWindow window)
    {
        _gl = GL.GetApi(window.Window);
        _context = new GLRenderContext(_gl);
        foreach (var loader in _loaders) 
            loader.Load();
        _gl.Enable(EnableCap.DepthTest);
        _gl.Enable(EnableCap.Blend);
    }

    /// <summary>
    /// Очистка всех GPU-ресурсов и завершение работы пайплайна
    /// </summary>
    /// <remarks>
    /// Выполняет следующие шаги в обратном порядке:
    /// 1. Выгружает все загрузчики ресурсов
    /// 2. Освобождает OpenGL контекст
    /// Вызывается при закрытии окна или смене пайплайна.
    /// </remarks>
    public void Cleanup()
    {
        foreach (var loader in _loaders) 
            loader.Unload();
        _gl.Dispose();
    }
}