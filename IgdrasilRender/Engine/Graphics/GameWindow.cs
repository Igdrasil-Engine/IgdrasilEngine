using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Runtime.Task;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;

namespace IgdrasilEngine.Engine.Graphics;

/// <summary>
/// Основной класс игрового окна и рендеринга
/// </summary>
public class GameWindow
{
    /// <summary>
    /// Зарегистрированные движки рендеринга
    /// </summary>
    private static readonly Dictionary<string, Func<List<GraphicsLoadingTask>, IGraphicsPipeline>> Pipelines = [];
    /// <summary>
    /// Регистрация движка рендеринга
    /// </summary>
    /// <param name="name">Имя движка рендеринга</param>
    /// <param name="factory">Фабрика создания движка рендеринга</param>
    public static void AddRenderEngine(string name, Func<List<GraphicsLoadingTask>, IGraphicsPipeline> factory) => 
        Pipelines.Add(name, factory);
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
    private string _engine;
    /// <summary>
    /// Пайплайн рендеринга
    /// </summary>
    private IGraphicsPipeline? _pipeline;
    /// <summary>
    /// Флаг, указывающий, что окно инициализировано
    /// </summary>
    private bool _loaded;

    /// <summary>
    /// Контекст рендеринга
    /// </summary>
    public IRenderContext? Context => _pipeline?.Context; 
    /// <summary>
    /// Базовое окно игры
    /// </summary>
    public IWindow Window { get; }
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
            Igdrasil.Logger.Info("Changing render engine...");
            _pipeline?.Cleanup();
            _engine = value;

            if (Pipelines.TryGetValue(_engine, out var pipeline))
            {
                _pipeline = pipeline.Invoke(Igdrasil.GraphicsLoadersWritable);
                Igdrasil.Logger.Info($"Render Engine: {_engine}");
            }
            else Igdrasil.Logger.Info($"Render Engine not found: {_engine}");

            if (_loaded) OnLoadCall();
            Igdrasil.Logger.Info("Render engine changed!");
        }
    }

    /// <summary>
    /// Создает новое игровое окно с заданными опциями
    /// </summary>
    /// <param name="options">Опции окна</param>
    public GameWindow(WindowOptions options)
    {
        Engine = options.Engine;
        var silkOptions = options.SilkOptions;
        OnInit(ref silkOptions);
        Window = Create(silkOptions);
        Window.Load += OnLoadCall;
        Window.Render += OnRenderCall;
        Window.Update += dt => Update?.Invoke(dt);
        Window.Closing += () =>
        {
            _pipeline?.Cleanup();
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
    /// Инициализация окна перед созданием Silk.NET окна
    /// </summary>
    /// <param name="options">Опции окна Silk.NET</param>
    private void OnInit(ref Silk.NET.Windowing.WindowOptions options) => 
        _pipeline?.OnInit(ref options);

    /// <summary>
    /// Вызов при загрузке окна
    /// </summary>
    private void OnLoadCall()
    {
        _pipeline?.OnLoad(this);
        OnLoad?.Invoke(); // invoke user-defined load actions ONLY after pipeline is loaded
        TaskManager.WaitAll();
        _loaded = true;
        Igdrasil.Logger.Info("Window loaded!");
    }
    /// <summary>
    /// Вызов при рендеринге кадра
    /// </summary>
    /// <param name="delta">Время, прошедшее с последнего кадра</param>
    private void OnRenderCall(double delta)
    {
        TaskManager.RenderUpdate();
        if (_pipeline != null) OnRender?.Invoke(_pipeline.Context, (float)delta);
        TaskManager.RenderUpdate();
        Window.SwapBuffers();
    }
    /// <summary>
    /// Закрытие окна и очистка ресурсов
    /// </summary>
    public void Close()
    {
        _pipeline?.Cleanup();
        Window.Close();
        _loaded = false; 
        Igdrasil.Logger.Info("Window closed!");
    }
    /// <summary>
    /// Событие рендеринга кадра
    /// </summary>
    public event Action? OnLoad;
    /// <summary>
    /// Событие рендеринга кадра
    /// </summary>
    public event Action<IRenderContext, float>? OnRender;
}