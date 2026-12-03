using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Rendering;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Input.Forge;
using IgdrasilEngine.Engine.Input.Sources;

namespace IgdrasilEngine.Engine.Runtime;

internal sealed class ForgeGameLoopHost(Func<ForgeContext> factory, ForgeWindowOptions options) : IGameLoopHost
{
    private ForgeContext? _context;
    private ForgeWindow? _window;
    private IInputSource? _input;
    private readonly SceneRenderer _renderer = new();

    public ForgeContext Context => _context ?? throw new InvalidOperationException("The application has not opened its Forge context.");
    public ForgeWindow Window => _window ?? throw new InvalidOperationException("The application has not opened its Forge window.");
    public IInputSource InputSource => _input ?? throw new InvalidOperationException("The application has not initialized its input source.");

    public void Initialize()
    {
        var context = factory();
        try { _window = context.OpenWindow(options); _context = context; _input = new ForgeInputSource(_window); }
        catch { context.Dispose(); throw; }
    }

    public bool PumpEvents() => _window?.Update() ?? false;

    public bool Render(Scene? scene, float delta, Action<ForgeFrame, float>? rendering)
    {
        using var frame = _window?.BeginFrame();
        if (frame is null) return false;
        _renderer.Draw(scene, frame);
        rendering?.Invoke(frame, delta);
        frame.Present();
        return true;
    }

    public void Dispose()
    {
        try { _window?.Dispose(); }
        finally { _input = null; _window = null; _context?.Dispose(); _context = null; }
    }
}
