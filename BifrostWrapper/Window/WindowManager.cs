using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Bifrost.Window;

public class WindowManager
{
    private static readonly Dictionary<string, IRenderBackend> Backends = [];

    public static void RegisterRenderBackend(IRenderBackend pipeline) =>
        Backends.Add(pipeline.Name, pipeline);

    public static void RemoveRenderEngine(string name) =>
        Backends.Remove(name);

    public static IReadOnlyCollection<string> RenderEngines => Backends.Keys;

    private string _engine = null!;
    private readonly Version _appVersion;
    private readonly ILogger? _logger;
    private readonly List<RenderWindow> _windows = [];

    public WindowManager(Version appVersion, ILogger? logger, string engineName = "Vulkan")
    {
        _appVersion = appVersion;
        _logger = logger;
        Session = new RenderBackendSession(appVersion, logger);
        Engine = engineName;
    }

    public Version AppVersion => _appVersion;

    public RenderBackendSession Session { get; }

    internal IRenderBackend? Pipeline => Session.Backend;

    public string Engine
    {
        get => _engine;
        set => SwitchEngine(value);
    }

    public event Action? OnEngineChangeStarted;

    public event Action? OnEngineChangeCompleted;

    public RenderWindow AddWindow(WindowOptions options)
    {
        var window = new RenderWindow(_logger, options, this);
        _windows.Add(window);
        return window;
    }

    internal void RemoveWindow(RenderWindow window) => _windows.Remove(window);

    public void Close()
    {
        foreach (var window in _windows.ToArray())
            window.Close();

        Session.Unload();
    }

    private void SwitchEngine(string engineName)
    {
        _logger?.Info("Changing render engine...");
        if (!Backends.TryGetValue(engineName, out var pipeline))
        {
            _logger?.Info($"Render Engine not found: {engineName}");
            return;
        }

        _engine = engineName;
        OnEngineChangeStarted?.Invoke();
        Session.SwitchBackend(
            engineName,
            pipeline,
            this,
            DeviceSelectors.Default,
            new LogicalDeviceCreateOptions(),
            title: ResolveSessionTitle());

        foreach (var window in _windows)
            window.Recreate();

        _logger?.Info($"Render Engine: {_engine}");
        _logger?.Info("Render engine changed!");
        OnEngineChangeCompleted?.Invoke();
    }

    private string ResolveSessionTitle() =>
        _windows.FirstOrDefault()?.Window.Title ?? "Igdrasil Engine";
}
