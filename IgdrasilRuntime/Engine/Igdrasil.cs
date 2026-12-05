using IgdrasilEngine.Engine.ECS.Events;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.ResourceManagement;
using IgdrasilEngine.Engine.Rendering;
using IgdrasilEngine.Engine.Utils;
using IgdrasilLogging.Engine.Logging;
using System.Text;

namespace IgdrasilEngine.Engine;

/// <summary>
/// Primary Igdrasil application entry point backed by Bifrost Forge.
/// Create the window with <see cref="Initialize"/>, register the initial scene in <see cref="OnLoad"/>, then call <see cref="Start"/>.
/// </summary>
public static class Igdrasil
{
    private static GameApplication? _application;
    private static ForgeAssetCache? _assets;
    private static readonly StringBuilder LogBuffer = new();
    private static readonly LoggingContext LoggingContext = new(Console.Out, new StringWriter(LogBuffer));

    /// <summary>Controls the minimum severity emitted by engine loggers.</summary>
    public static LoggingLevel LogLevel
    {
        get => LoggingContext.Level;
        set => LoggingContext.Level = value;
    }

    /// <summary>Tags that should resolve to a no-op logger.</summary>
    public static HashSet<string> ExcludedLoggerTags { get; } = [];

    /// <summary>Creates a logger connected to the current Forge engine logging context.</summary>
    public static ILogger GetLogger(string tag) => ExcludedLoggerTags.Contains(tag)
        ? LoggerFactory.NullLogger
        : LoggerFactory.CreateLogger(tag, LoggingContext);

    /// <summary>Adds output writers to the engine logging context.</summary>
    public static void ModifyLoggerContext(params TextWriter[] writers)
    {
        foreach (var writer in writers)
            LoggingContext.AddWriter(writer);
    }

    static Igdrasil()
    {
        var logger = GetLogger("Igdrasil Engine");
        ResourceHelper.Logger = logger;
#pragma warning disable CS0618
        AbstractGameEvent.Logger = logger;
#pragma warning restore CS0618
        AbstractGameEventOptimized.Logger = logger;
    }

    /// <summary>Active Forge application, available after initialization.</summary>
    public static GameApplication? Application => _application;
    /// <summary>CPU asset manager shared by scenes and game code.</summary>
    public static IAssetManager AssetManager { get; private set; } = new ForgeAssetManager();
    /// <summary>Context-bound Forge resource cache, available from OnLoad until OnClose returns.</summary>
    public static ForgeAssetCache? Assets => _assets;
    /// <summary>Forge context available while the application runs.</summary>
    public static ForgeContext Graphics => RequireApplication().Graphics;
    /// <summary>Forge window available while the application runs.</summary>
    public static ForgeWindow Window => RequireApplication().Window;

    /// <summary>Runs after Forge initialization; create GPU resources and load the first scene here.</summary>
    public static event Action? OnLoad;
    /// <summary>Runs once per game update before ECS scene updates.</summary>
    public static event Action<float>? OnUpdate;
    /// <summary>Runs after ECS work completes and before recording the frame.</summary>
    public static event Action? OnAfterUpdate;
    /// <summary>Runs before scene and Forge shutdown; dispose application-owned GPU resources here.</summary>
    public static event Action? OnClose;

    /// <summary>Replaces the CPU asset manager before initializing the application.</summary>
    public static void ChangeAssetManager(IAssetManager assetManager)
    {
        ArgumentNullException.ThrowIfNull(assetManager);
        if (_application is not null) throw new InvalidOperationException("Change the asset manager before Igdrasil.Initialize.");
        AssetManager = assetManager;
    }

    /// <summary>Creates the one Forge-backed engine application.</summary>
    public static void Initialize(GameApplicationOptions? options = null, Func<ForgeContext>? contextFactory = null)
    {
        if (_application is not null) throw new InvalidOperationException("Igdrasil is already initialized.");
        var effectiveOptions = (options ?? new()) with { LoggerFactory = options?.LoggerFactory ?? GetLogger };
        var application = new GameApplication(effectiveOptions, contextFactory);
        application.Loaded += () => { _assets = new ForgeAssetCache(); OnLoad?.Invoke(); };
        application.Updating += delta => OnUpdate?.Invoke(delta);
        application.AfterUpdate += () => OnAfterUpdate?.Invoke();
        application.Closing += () =>
        {
            try { OnClose?.Invoke(); }
            finally { _assets?.Dispose(); _assets = null; AssetManager.Clear(); }
        };
        _application = application;
    }

    /// <summary>Runs the Forge game loop and releases its resources on exit.</summary>
    public static void Start()
    {
        var application = RequireApplication();
        try { application.Run(); }
        finally { application.Dispose(); _application = null; }
    }

    /// <summary>Requests the Forge game loop to stop after the current frame.</summary>
    public static void Exit() => RequireApplication().RequestClose();

    /// <summary>Queues owner-thread scene or resource work from a worker.</summary>
    public static void Post(Action action) => RequireApplication().Post(action);

    private static GameApplication RequireApplication() => _application ?? throw new InvalidOperationException("Call Igdrasil.Initialize before accessing the Forge application.");
}
