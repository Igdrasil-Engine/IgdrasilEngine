using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Input.Sources;

namespace IgdrasilEngine.Engine.Runtime;

/// <summary>Owns the main game loop, ECS update barrier and Forge window on its creating thread.</summary>
public sealed class GameApplication : IDisposable
{
    private static GameApplication? _current;
    private readonly IGameLoopHost _host;
    private readonly GameApplicationOptions _options;
    private readonly int _ownerThread = Environment.CurrentManagedThreadId;
    private readonly ConcurrentQueue<Action> _pending = new();
    private readonly object _gate = new();
    private bool _running, _closing, _disposed, _hasRun, _closeRequested;
    private IInputSource? _input;

    /// <summary>The single active runtime application, or null outside Run.</summary>
    public static GameApplication? Current => Volatile.Read(ref _current);
    /// <summary>Whether this application is inside its Run lifecycle.</summary>
    public bool IsRunning => Volatile.Read(ref _running);
    /// <summary>Number of successfully presented frames.</summary>
    public ulong PresentedFrames { get; private set; }
    /// <summary>Forge resources available on the owner thread after initialization.</summary>
    public ForgeContext Graphics
    {
        get { CheckThread(); ObjectDisposedException.ThrowIf(_disposed, this); return _host.Context; }
    }
    /// <summary>Forge window available on the owner thread after Loaded has begun.</summary>
    public ForgeWindow Window
    {
        get { CheckThread(); ObjectDisposedException.ThrowIf(_disposed, this); return _host.Window; }
    }

    /// <summary>Creates a game application. The default factory creates a Vulkan Forge context.</summary>
    /// <param name="options">Window, device and timing options.</param>
    /// <param name="contextFactory">Optional factory transferring ownership of a fresh Forge context to the application.</param>
    public GameApplication(GameApplicationOptions? options = null, Func<ForgeContext>? contextFactory = null)
    {
        _options = options ?? new();
        ValidateOptions(_options);
        _host = new ForgeGameLoopHost(contextFactory ?? (() => _options.DeviceName is null
            ? ForgeContext.CreateVulkan(_options.EnableValidation)
            : ForgeContext.CreateVulkan(_options.DeviceName, _options.EnableValidation)), _options.Window);
    }

    internal GameApplication(GameApplicationOptions options, IGameLoopHost host)
    {
        ValidateOptions(options);
        _options = options; _host = host;
    }

    /// <summary>Runs after graphics initialization; create resources and load the initial scene here.</summary>
    public event Action? Loaded;
    /// <summary>Runs on the owner thread before ECS updates are scheduled.</summary>
    public event Action<float>? Updating;
    /// <summary>Runs after awaited ECS work and queued owner-thread actions complete.</summary>
    public event Action? AfterUpdate;
    /// <summary>Additional rendering on a borrowed frame after scene draws; do not present or dispose this frame.</summary>
    public event Action<ForgeFrame, float>? Rendering;
    /// <summary>Runs only after successful presentation.</summary>
    public event Action<float>? FramePresented;
    /// <summary>Runs before scene shutdown while graphics resources remain accessible.</summary>
    public event Action? Closing;

    /// <summary>Queues an owner-thread action from game workers. Structural scene changes and resource creation belong here.</summary>
    /// <param name="action">Action to execute before rendering.</param>
    public void Post(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (!_running || _closing) throw new InvalidOperationException("Post requires a running application that is not closing.");
            _pending.Enqueue(action);
        }
    }

    /// <summary>Requests termination after the current update/frame; callable from any thread.</summary>
    public void RequestClose() => Volatile.Write(ref _closeRequested, true);

    /// <summary>Runs once on the creating thread. Releases scenes, task queues and graphics on success or failure.</summary>
    public void Run()
    {
        CheckThread(); ObjectDisposedException.ThrowIf(_disposed, this);
        if (_hasRun) throw new InvalidOperationException("A game application can run only once.");
        if (TaskManager.IsInitialized || SceneManager.Current is not null)
            throw new InvalidOperationException("Stop the previous task/scene host before starting GameApplication; load scenes from Loaded.");
        if (Interlocked.CompareExchange(ref _current, this, null) is not null)
            throw new InvalidOperationException("Another GameApplication is running.");
        _hasRun = true; _running = true;
        var failures = new List<Exception>();
        var ownsTasks = false; var ownsScenes = false; var hostReady = false;
        try
        {
            ownsTasks = true;
            TaskManager.Initialize(_options.LoggerFactory, renderMultiThreaded: false);
            SceneManager.Initialize(systemFilter: IsForgeCompatibleSystem, loggerFactory: _options.LoggerFactory,
                requestScene: (path, callback) => Igdrasil.AssetManager.RequestAsset(path, callback),
                waitForAssetRequests: Igdrasil.AssetManager.WaitRequests);
            ownsScenes = true;
            _host.Initialize(); hostReady = true;
            _input = _host.InputSource;
            InputSystem.Initialize(_input);
            InputSystem.SetClientSize(checked((int)_options.Window.Width), checked((int)_options.Window.Height));
            Loaded?.Invoke();
            DrainPending();
            var clock = Stopwatch.StartNew();
            var previous = 0.0;
            while (!Volatile.Read(ref _closeRequested) && _host.PumpEvents())
            {
                var now = clock.Elapsed.TotalSeconds;
                var delta = MathF.Min(_options.MaxDeltaSeconds, (float)(now - previous)); previous = now;
                DrainPending();
                if (Volatile.Read(ref _closeRequested)) break;
                InputSystem.UpdateSystem();
                Updating?.Invoke(delta);
                SceneManager.Current?.Update(delta);
                // Await ECS writes while also servicing owner-thread render tasks.
                while (!TaskManager.Wait(TimeSpan.FromMilliseconds(1))) TaskManager.RenderUpdate();
                TaskManager.RenderUpdate();
                DrainPending();
                AfterUpdate?.Invoke();
                if (Volatile.Read(ref _closeRequested)) break;
                if (_host.Render(SceneManager.Current, delta, Rendering))
                { PresentedFrames++; FramePresented?.Invoke(delta); }
                else if (_options.SuspendedDelayMilliseconds > 0) Thread.Sleep(_options.SuspendedDelayMilliseconds);
            }
        }
        catch (Exception error) { failures.Add(error); }
        finally
        {
            lock (_gate) _closing = true;
            Attempt(DrainPending);
            if (hostReady) Attempt(() => Closing?.Invoke());
            if (ownsScenes) Attempt(SceneManager.Shutdown);
            var input = _input;
            if (input is not null) Attempt(() => InputSystem.DetachSource(input));
            _input = null;
            Attempt(_host.Dispose);
            if (ownsTasks) Attempt(TaskManager.Shutdown);
            lock (_gate) { _disposed = true; _running = false; _pending.Clear(); }
            Interlocked.CompareExchange(ref _current, null, this);
        }
        if (failures.Count == 1) ExceptionDispatchInfo.Capture(failures[0]).Throw();
        if (failures.Count > 1) throw new AggregateException("Game execution and cleanup failed.", failures);

        void Attempt(Action action) { try { action(); } catch (Exception error) { failures.Add(error); } }
    }

    private void DrainPending() { while (_pending.TryDequeue(out var action)) action(); }

    private static bool IsForgeCompatibleSystem(ECS.System system)
    {
        for (var type = system.GetType(); type is not null; type = type.BaseType)
            if (type.FullName is "IgdrasilEngine.Engine.Render.Systems.Renderer" or
                "IgdrasilEngine.Engine.Render.Systems.CameraProcessor")
                return false;
        return true;
    }

    private void CheckThread()
    {
        if (Environment.CurrentManagedThreadId != _ownerThread)
            throw new InvalidOperationException("Run, graphics access and disposal require the application's creating thread; use Post from workers.");
    }

    private static void ValidateOptions(GameApplicationOptions options)
    {
        ArgumentNullException.ThrowIfNull(options); ArgumentNullException.ThrowIfNull(options.Window);
        if (!float.IsFinite(options.MaxDeltaSeconds) || options.MaxDeltaSeconds <= 0 || options.SuspendedDelayMilliseconds is < 0 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(options), "Delta must be finite/positive and suspended delay in 0..1000 ms.");
    }

    /// <summary>Requests close during Run, otherwise disposes an unstarted host. Call on the creating thread.</summary>
    public void Dispose()
    {
        CheckThread();
        if (_disposed) return;
        if (_running) { RequestClose(); return; }
        _disposed = true; _host.Dispose();
    }
}
