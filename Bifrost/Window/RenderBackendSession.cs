using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Bifrost.Window;

public class RenderBackendSession(Version appVersion, ILogger? logger)
{
    private readonly List<IRenderPresentationContext> _presentationContexts = [];
    private Func<IPhysicalDevice, long> _deviceOrderFunction = DeviceSelectors.Default;
    private LogicalDeviceCreateOptions _logicalDeviceCreateOptions = new();

    public IRenderBackend? Backend { get; private set; }

    public string? EngineName { get; private set; }

    public IReadOnlyCollection<IRenderPresentationContext> PresentationContexts => _presentationContexts;

    /// <summary>
    /// Raised before the active backend is replaced.
    /// </summary>
    public event Action<RenderBackendSessionBackendEventArgs>? OnBackendSwitching;

    /// <summary>
    /// Raised after the active backend was replaced.
    /// </summary>
    public event Action<RenderBackendSessionBackendEventArgs>? OnBackendSwitched;

    /// <summary>
    /// Raised when a presentation context was attached to the session.
    /// </summary>
    public event Action<RenderPresentationContextEventArgs>? OnPresentationContextAttached;

    /// <summary>
    /// Raised before a presentation context is detached from the session.
    /// </summary>
    public event Action<RenderPresentationContextEventArgs>? OnPresentationContextDetaching;

    public void SwitchBackend(
        string engineName,
        IRenderBackend backend,
        WindowManager? manager,
        Func<IPhysicalDevice, long>? deviceOrderFunction = null,
        LogicalDeviceCreateOptions? logicalDeviceOptions = null,
        string title = "Igdrasil Engine",
        Silk.NET.Core.Contexts.IVkSurface? vkSurface = null)
    {
        ArgumentNullException.ThrowIfNull(engineName);
        ArgumentNullException.ThrowIfNull(backend);

        var previousBackend = Backend;
        OnBackendSwitching?.Invoke(new RenderBackendSessionBackendEventArgs(engineName, previousBackend, backend));
        DestroyPresentationBindings();
        previousBackend?.Unload();
        Backend = backend;
        EngineName = engineName;
        _deviceOrderFunction = deviceOrderFunction ?? DeviceSelectors.Default;
        _logicalDeviceCreateOptions = logicalDeviceOptions ?? new LogicalDeviceCreateOptions();
        Backend.Load(new LoadProperties(
            logger,
            manager,
            appVersion,
            title,
            vkSurface,
            _deviceOrderFunction,
            _logicalDeviceCreateOptions));
        OnBackendSwitched?.Invoke(new RenderBackendSessionBackendEventArgs(engineName, previousBackend, Backend));
    }

    public void Unload()
    {
        if (Backend != null)
            OnBackendSwitching?.Invoke(new RenderBackendSessionBackendEventArgs(EngineName ?? Backend.Name, Backend, null));

        DestroyPresentationBindings();
        Backend?.Unload();
        Backend = null;
        EngineName = null;
        OnBackendSwitched?.Invoke(new RenderBackendSessionBackendEventArgs(string.Empty, null, null));
    }

    /// <summary>
    /// Invalidates every active presentation context in the session.
    /// </summary>
    public void InvalidatePresentationContexts()
    {
        foreach (var context in _presentationContexts)
            context.Invalidate();
    }

    internal void AttachWindow(WindowManager manager, RenderWindow window)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(window);

        if (Backend == null || window.Window.VkSurface == null)
            return;

        if (_presentationContexts.Any(context => ReferenceEquals(context.Window, window)))
            return;

        if (_presentationContexts.Count == 0)
        {
            SwitchBackend(
                EngineName ?? Backend.Name,
                Backend,
                manager,
                _deviceOrderFunction,
                _logicalDeviceCreateOptions,
                window.Window.Title,
                window.Window.VkSurface);
        }

        var context = Backend.CreatePresentationContext(window);
        if (context == null)
            return;

        _presentationContexts.Add(context);
        window.PresentationContext = context;
        OnPresentationContextAttached?.Invoke(new RenderPresentationContextEventArgs(window, context));
    }

    internal void DetachWindow(RenderWindow window)
    {
        var context = _presentationContexts.FirstOrDefault(x => ReferenceEquals(x.Window, window));
        if (context == null)
            return;

        OnPresentationContextDetaching?.Invoke(new RenderPresentationContextEventArgs(window, context));
        context.Dispose();
        _presentationContexts.Remove(context);
        window.PresentationContext = null;
    }

    private void DestroyPresentationBindings()
    {
        foreach (var context in _presentationContexts)
        {
            OnPresentationContextDetaching?.Invoke(new RenderPresentationContextEventArgs(context.Window, context));
            context.Window.PresentationContext = null;
            context.Dispose();
        }

        _presentationContexts.Clear();
    }
}
