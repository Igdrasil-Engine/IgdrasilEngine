using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Bifrost.Window;

public class RenderBackendSession(Version appVersion, ILogger? logger)
{
    private readonly List<IRenderPresentationContext> _presentationContexts = [];
    private Func<IPhysicalDevice, long> _deviceOrderFunction = DeviceSelectors.Default;
    private LogicalDeviceCreateOptions _logicalDeviceCreateOptions = new();
    private RenderPathSelectionRequest _renderPathSelectionRequest = new(RenderPathExecutionMode.Headless);

    public IRenderBackend? Backend { get; private set; }

    public RenderDeviceSession? DeviceSession { get; private set; }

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
    /// Raised before the active device session is replaced.
    /// </summary>
    public event Action<RenderBackendSessionDeviceSessionEventArgs>? OnDeviceSessionSwitching;

    /// <summary>
    /// Raised after the active device session was replaced.
    /// </summary>
    public event Action<RenderBackendSessionDeviceSessionEventArgs>? OnDeviceSessionSwitched;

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
        RenderPathSelectionRequest? renderPathSelectionRequest = null,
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
        _renderPathSelectionRequest = renderPathSelectionRequest ?? ResolveDefaultRenderPathSelectionRequest(vkSurface);

        var loadProperties = new LoadProperties(
            logger,
            manager,
            appVersion,
            title,
            vkSurface,
            _deviceOrderFunction,
            _logicalDeviceCreateOptions);

        Backend.InitializeBackend(loadProperties);
        var physicalDevices = Backend.DiscoverPhysicalDevices();
        if (physicalDevices.Count == 0)
            throw new InvalidOperationException($"Render backend '{backend.Name}' did not discover any physical devices.");

        var selectedPhysicalDevice = physicalDevices
            .OrderBy(device => _deviceOrderFunction(device))
            .First();

        var previousDeviceSession = DeviceSession;
        OnDeviceSessionSwitching?.Invoke(new RenderBackendSessionDeviceSessionEventArgs(engineName, previousDeviceSession, null));
        DeviceSession = Backend.CreateDeviceSession(new RenderDeviceSessionCreateRequest(
            selectedPhysicalDevice,
            _logicalDeviceCreateOptions,
            _renderPathSelectionRequest));
        Backend.ActivateDeviceSession(DeviceSession);
        OnDeviceSessionSwitched?.Invoke(new RenderBackendSessionDeviceSessionEventArgs(engineName, previousDeviceSession, DeviceSession));
        OnBackendSwitched?.Invoke(new RenderBackendSessionBackendEventArgs(engineName, previousBackend, Backend));
    }

    public void Unload()
    {
        if (Backend != null)
            OnBackendSwitching?.Invoke(new RenderBackendSessionBackendEventArgs(EngineName ?? Backend.Name, Backend, null));

        if (DeviceSession != null)
            OnDeviceSessionSwitching?.Invoke(new RenderBackendSessionDeviceSessionEventArgs(EngineName ?? Backend?.Name ?? string.Empty, DeviceSession, null));

        DestroyPresentationBindings();
        Backend?.Unload();
        DeviceSession = null;
        Backend = null;
        EngineName = null;
        OnDeviceSessionSwitched?.Invoke(new RenderBackendSessionDeviceSessionEventArgs(string.Empty, null, null));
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
                new RenderPathSelectionRequest(RenderPathExecutionMode.Presentation),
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

    private static RenderPathSelectionRequest ResolveDefaultRenderPathSelectionRequest(
        Silk.NET.Core.Contexts.IVkSurface? vkSurface) =>
        new(vkSurface == null ? RenderPathExecutionMode.Headless : RenderPathExecutionMode.Presentation);
}
