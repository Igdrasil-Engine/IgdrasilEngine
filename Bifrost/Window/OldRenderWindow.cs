using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilLogging.Engine.Logging;
using JetBrains.Annotations;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;

namespace IgdrasilEngine.Engine.Bifrost.Window;

/// <summary>
/// Основной класс игрового окна и рендеринга
/// </summary>
[UsedImplicitly, Obsolete("Use IgdrasilEngine.Engine.Bifrost.Window.WindowManager instead")]
public class OldRenderWindow
{
    private readonly ILogger _logger;

    /// <summary>
    /// Зарегистрированные движки рендеринга
    /// </summary>
    private static readonly Dictionary<string, IRenderBackend> Backends = [];

    /// <summary>
    /// Добавление движка рендеринга
    /// </summary>
    /// <param name="pipeline">Движок рендеринга для добавления</param>
    public static void RegisterRenderBackend(IRenderBackend pipeline) => 
        Backends.Add(pipeline.Name, pipeline);
    /// <summary>
    /// Удаление движка рендеринга
    /// </summary>
    /// <param name="name">Имя движка рендеринга</param>
    public static void RemoveRenderEngine(string name) => 
        Backends.Remove(name);
    /// <summary>
    /// Список доступных движков рендеринга
    /// </summary>
    public static IReadOnlyCollection<string> RenderEngines => Backends.Keys;

    /// <summary>
    /// Текущий движок рендеринга
    /// </summary>
    // ReSharper disable once NullableWarningSuppressionIsUsed
    private string _engine = null!;
    /// <summary>
    /// Пайплайн рендеринга
    /// </summary>
    private IRenderBackend? _pipeline;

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
    /// Событие рендеринга кадра
    /// </summary>
    public event Action? OnLoad;
    /// <summary>
    /// Событие рендеринга кадра
    /// </summary>
    public event Action<IRenderBackend, float>? OnRender;

    /// <summary>
    /// Событие, которое вызывается перед началом процесса смены движка рендеринга.
    /// </summary>
    public event Action? OnEngineChangeStarted;

    /// <summary>
    /// Событие, вызываемое после успешного завершения изменения движка рендеринга.
    /// </summary>
    public event Action? OnEngineChangeCompleted;

    /// <summary>
    /// Версия приложения, представленная в формате мажорной, минорной и патч-версий.
    /// </summary>
    public Version AppVersion { get; }
    
    /// <summary>
    /// Движок рендеринга
    /// </summary>
    public string Engine
    {
        get => _engine;
        set
        {
            _logger.Info("Changing render engine...");
            if (Backends.TryGetValue(value, out var pipeline))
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
    /// <param name="appVersion">Версия игры</param>
    /// <param name="engine">Движок рендеринга (по умолчанию Vulkan)</param>
    public OldRenderWindow(ILogger logger, WindowOptions options, Version? appVersion, string engine = "Vulkan")
    {
        _logger = logger;
        Engine = engine;
        AppVersion = appVersion ?? new Version(1, 0, 0);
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
        _pipeline?.Load(new LoadProperties(
            _logger,
            null,
            AppVersion,
            Window.Title,
            Window.VkSurface,
            DeviceSelectors.Default, 
            new LogicalDeviceCreateOptions()
        ));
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
        if (Engine == "OpenGL") Window.SwapBuffers();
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
}
