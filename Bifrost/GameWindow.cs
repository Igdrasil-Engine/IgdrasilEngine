using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilLogging.Engine.Logging;
using JetBrains.Annotations;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;

namespace IgdrasilEngine.Engine.Bifrost;

/// <summary>
/// Основной класс игрового окна и рендеринга
/// </summary>
[UsedImplicitly]
public class GameWindow
{
    private readonly ILogger _logger;

    /// <summary>
    /// Зарегистрированные движки рендеринга
    /// </summary>
    private static readonly Dictionary<string, IGraphicsPipeline> Pipelines = [];

    /// <summary>
    /// Добавление движка рендеринга
    /// </summary>
    /// <param name="pipeline">Движок рендеринга для добавления</param>
    public static void AddRenderEngine(IGraphicsPipeline pipeline) => 
        Pipelines.Add(pipeline.Name, pipeline);
    /// <summary>
    /// Удаление движка рендеринга
    /// </summary>
    /// <param name="name">Имя движка рендеринга</param>
    public static void RemoveRenderEngine(string name) => 
        Pipelines.Remove(name);
    /// <summary>
    /// Список доступных движков рендеринга
    /// </summary>
    public static IReadOnlyCollection<string> RenderEngines => Pipelines.Keys;

    /// <summary>
    /// Текущий движок рендеринга
    /// </summary>
    // ReSharper disable once NullableWarningSuppressionIsUsed
    private string _engine = null!;
    /// <summary>
    /// Пайплайн рендеринга
    /// </summary>
    private IGraphicsPipeline? _pipeline;

    /// <summary>
    /// Флаг, указывающий, что окно инициализировано
    /// </summary>
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public bool Loaded { get; private set; }

    /// <summary>
    /// Базовое окно игры
    /// </summary>
    // ReSharper disable once NullableWarningSuppressionIsUsed
    // ReSharper disable once MemberCanBePrivate.Global
    public IWindow Window { get; set; } = null!;

    /// <summary>
    /// Событие загрузки окна
    /// </summary>
    public event Action<double>? Update;
    /// <summary>
    /// Событие закрытия окна
    /// </summary>
    public event Action? Closing;
    
    /// <summary>
    /// Движок рендеринга
    /// </summary>
    public string Engine
    {
        get => _engine;
        set
        {
            _logger.Info("Changing render engine...");
            if (Pipelines.TryGetValue(value, out var pipeline))
            {
                _engine = value;
                _pipeline = pipeline;
                _logger.Info($"Render Engine: {_engine}");
                
                var options = new Silk.NET.Windowing.WindowOptions
                {
                    IsVisible = Window.IsVisible,
                    Position = Window.Position,
                    Size = Window.Size,
                    FramesPerSecond = Window.FramesPerSecond,
                    UpdatesPerSecond = Window.UpdatesPerSecond,
                    API = _pipeline.WindowGraphicsAPI,
                    Title = Window.Title,
                    WindowState = Window.WindowState,
                    WindowBorder = Window.WindowBorder,
                    ShouldSwapAutomatically = Window.ShouldSwapAutomatically,
                    VideoMode = Window.VideoMode,
                    TransparentFramebuffer = Window.TransparentFramebuffer,
                    TopMost = Window.TopMost,
                    IsEventDriven = Window.IsEventDriven,
                    VSync = Window.VSync,
                    SharedContext = Window.SharedContext,
                    PreferredDepthBufferBits = Window.PreferredDepthBufferBits,
                    PreferredStencilBufferBits = Window.PreferredStencilBufferBits,
                    PreferredBitDepth = Window.PreferredBitDepth,
                    Samples = Window.Samples,
                    WindowClass = Window.WindowClass,
                    IsContextControlDisabled = Window.IsContextControlDisabled
                };
                Close();
                OnEngineChangeStarted?.Invoke();
                CreateWindow(options);
                _logger.Info("Render engine changed!");
                OnEngineChangeCompleted?.Invoke();
            }
            else _logger.Info($"Render Engine not found: {_engine}");
        }
    }

    /// <summary>
    /// Создает новое игровое окно с заданными опциями
    /// </summary>
    /// <param name="logger">Логгер окна</param>
    /// <param name="options">Опции окна</param>
    public GameWindow(ILogger logger, WindowOptions options)
    {
        _logger = logger;
        Engine = options.Engine;
        var silkOptions = options.SilkOptions;
        if (_pipeline != null) silkOptions.API = _pipeline.WindowGraphicsAPI;
        CreateWindow(silkOptions);
    }

    private void CreateWindow(Silk.NET.Windowing.WindowOptions silkOptions)
    {
        Window = Create(silkOptions);
        Window.Load += OnLoadCall;
        Window.Render += OnRenderCall;
        Window.Update += dt => Update?.Invoke(dt);
        Window.Closing += () =>
        {
            _pipeline?.Unload();
            Closing?.Invoke();
        };
    }

    /// <summary>
    /// Запускает главное игровое окно
    /// </summary>
    public void Run()
    {
        Window.IsVisible = true;
        Window.Run();
    }

    /// <summary>
    /// Вызов при загрузке окна
    /// </summary>
    private void OnLoadCall()
    {
        _pipeline?.Load(this);
        OnLoad?.Invoke(); // invoke user-defined load actions ONLY after the pipeline is loaded
        TaskManager.WaitAll();
        Loaded = true;
        _logger.Info("Window loaded!");
    }
    /// <summary>
    /// Вызов при рендеринге кадра
    /// </summary>
    /// <param name="delta">Время, прошедшее с последнего кадра</param>
    private void OnRenderCall(double delta)
    {
        TaskManager.RenderUpdate();
        if (_pipeline != null) OnRender?.Invoke(_pipeline, (float)delta);
        TaskManager.RenderUpdate();
        Window.SwapBuffers();
    }
    /// <summary>
    /// Закрытие окна и очистка ресурсов
    /// </summary>
    // ReSharper disable once MemberCanBePrivate.Global
    public void Close()
    {
        _pipeline?.Unload();
        Window.Close();
        Loaded = false; 
        _logger.Info("Window closed!");
    }
    /// <summary>
    /// Событие рендеринга кадра
    /// </summary>
    public event Action? OnLoad;
    /// <summary>
    /// Событие рендеринга кадра
    /// </summary>
    public event Action<IGraphicsPipeline, float>? OnRender;

    /// <summary>
    /// Событие, которое вызывается перед началом процесса смены движка рендеринга.
    /// </summary>
    public event Action? OnEngineChangeStarted;

    /// <summary>
    /// Событие, вызываемое после успешного завершения изменения движка рендеринга.
    /// </summary>
    public event Action? OnEngineChangeCompleted;
}