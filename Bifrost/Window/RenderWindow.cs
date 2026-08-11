using IgdrasilLogging.Engine.Logging;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;
using IgdrasilEngine.Engine.Bifrost.Core;

namespace IgdrasilEngine.Engine.Bifrost.Window;

public class RenderWindow
{
    private readonly ILogger? _logger;
    private readonly WindowManager _manager;
    private readonly WindowOptions _options;

    public bool Loaded { get; private set; }

    public IWindow Window { get; private set; } = null!;

    public IRenderPresentationContext? PresentationContext { get; internal set; }

    /// <summary>
    /// Raised when the framebuffer size changes.
    /// </summary>
    public event Action<WindowFramebufferResizeEventArgs>? OnFramebufferResize;

    /// <summary>
    /// Raised after the current presentation context was invalidated.
    /// </summary>
    public event Action? OnPresentationInvalidated;

    internal RenderWindow(ILogger? logger, WindowOptions options, WindowManager manager)
    {
        _logger = logger;
        _manager = manager;
        _options = options;
        CreateWindow();
    }

    internal void Recreate()
    {
        DisposeWindow();
        CreateWindow();
    }

    public void Close()
    {
        DisposeWindow();
        _manager.RemoveWindow(this);
    }

    private void CreateWindow()
    {
        var silkOptions = _options.SilkOptions;
        if (_manager.Pipeline != null)
            silkOptions.API = _manager.Pipeline.WindowGraphicsAPI;

        Window = Create(silkOptions);
        Window.Load += OnLoad;
        Window.FramebufferResize += OnFramebufferResizeInternal;
        Window.Closing += OnClosing;
        _manager.Session.AttachWindow(_manager, this);
    }

    private void DisposeWindow()
    {
        if (Window == null)
            return;

        _manager.Session.DetachWindow(this);
        Window.Load -= OnLoad;
        Window.FramebufferResize -= OnFramebufferResizeInternal;
        Window.Closing -= OnClosing;
        Window.Close();
        Window.Dispose();
        Loaded = false;
    }

    private void OnLoad()
    {
        Loaded = true;
        _logger?.Info($"Window loaded: {Window.Title}");
    }

    private void OnClosing()
    {
        Loaded = false;
        InvalidatePresentation();
    }

    /// <summary>
    /// Invalidates the active presentation context, forcing backend presentation resources to be recreated.
    /// </summary>
    public void InvalidatePresentation()
    {
        PresentationContext?.Invalidate();
        OnPresentationInvalidated?.Invoke();
    }

    private void OnFramebufferResizeInternal(Vector2D<int> size)
    {
        if (!Loaded)
            return;

        _logger?.Info($"Framebuffer resized: {Window.Title} -> {size.X}x{size.Y}");
        InvalidatePresentation();
        OnFramebufferResize?.Invoke(new WindowFramebufferResizeEventArgs(size));
    }
}
