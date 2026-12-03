using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Input.Sources;
using IgdrasilEngine.Engine.Runtime.Task;
using LegacyRenderer = IgdrasilEngine.Engine.Render.Systems.Renderer;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, NonParallelizable]
public class GameApplicationTests
{
    [Test]
    public void Run_UpdatesSceneBeforeRenderingAndCleansUp()
    {
        var host = new TestHost(frameCount: 2);
        var system = new CountingSystem();
        var scene = new Scene();
        scene.Systems.Add(system);
        scene.Entities.Add(new Entity());
        using var application = new GameApplication(new GameApplicationOptions(), host);
        application.Loaded += () =>
        {
            SceneManager.Add("runtime", scene);
            Assert.That(SceneManager.Load("runtime"), Is.True);
        };

        application.Run();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(system.SceneStarts, Is.EqualTo(1));
            Assert.That(system.EntityStarts, Is.EqualTo(1));
            Assert.That(system.SceneUpdates, Is.EqualTo(2));
            Assert.That(system.EntityUpdates, Is.EqualTo(2));
            Assert.That(system.SceneEnds, Is.EqualTo(1));
            Assert.That(system.EntityEnds, Is.EqualTo(1));
            Assert.That(application.PresentedFrames, Is.EqualTo(2));
            Assert.That(host.DisposeCount, Is.EqualTo(1));
            Assert.That(SceneManager.Current, Is.Null);
        }
    }

    [Test]
    public void Run_DoesNotExecuteLegacyRendererSystems()
    {
        var host = new TestHost(frameCount: 1);
        var renderer = new CountingLegacyRenderer();
        var scene = new Scene();
        scene.Systems.Add(renderer);
        scene.Entities.Add(new Entity());
        using var application = new GameApplication(new GameApplicationOptions(), host);
        application.Loaded += () =>
        {
            SceneManager.Add("filtered", scene);
            SceneManager.Load("filtered");
        };

        application.Run();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(renderer.SceneStarts, Is.Zero);
            Assert.That(renderer.EntityStarts, Is.Zero);
            Assert.That(renderer.SceneUpdates, Is.Zero);
            Assert.That(renderer.EntityUpdates, Is.Zero);
            Assert.That(renderer.SceneEnds, Is.Zero);
            Assert.That(renderer.EntityEnds, Is.Zero);
        }
    }

    [Test]
    public void Post_ExecutesOnOwnerThreadBeforeTheNextFrame()
    {
        var host = new TestHost(frameCount: 2);
        using var application = new GameApplication(new GameApplicationOptions(), host);
        var ownerThread = Environment.CurrentManagedThreadId;
        var executedThread = 0;
        application.Loaded += () =>
        {
            var worker = new Thread(() => application.Post(() => executedThread = Environment.CurrentManagedThreadId));
            worker.Start();
            worker.Join();
        };

        application.Run();

        Assert.That(executedThread, Is.EqualTo(ownerThread));
    }

    [Test]
    public void Run_ProcessesHostInputBeforeUpdatesAndDetachesItBeforeDisposal()
    {
        var host = new TestHost(frameCount: 2);
        host.InputFrames.Enqueue([new(InputEventType.Key,42,1,0,0)]);
        host.InputFrames.Enqueue([new(InputEventType.Key,42,0,0,0)]);
        var phases = new List<string>();
        void Received(InputEvent input) => phases.Add($"input:{input.Action}");
        InputSystem.EventReceived += Received;
        try
        {
            using var application = new GameApplication(new GameApplicationOptions(),host);
            application.Updating += _ => phases.Add("update");
            application.FramePresented += _ => phases.Add("present");
            application.Run();
            Assert.That(phases,Is.EqualTo(new[] { "input:1","update","present","input:0","update","present" }));
            Assert.That(host.InputUpdates,Is.EqualTo(2));
            InputSystem.UpdateSystem();
            Assert.That(host.InputUpdates,Is.EqualTo(2),"The disposed host must no longer produce global input.");
        }
        finally { InputSystem.EventReceived -= Received; }
    }

    [TestCase("Loaded")]
    [TestCase("Input")]
    [TestCase("Updating")]
    public void Run_DetachesInputAndReleasesLifecycleWhenExecutionFails(string phase)
    {
        var host = new TestHost(frameCount: 1);
        var failure = new InvalidOperationException("Expected lifecycle failure.");
        using var application = new GameApplication(new GameApplicationOptions(),host);
        if (phase == "Loaded") application.Loaded += () => throw failure;
        else if (phase == "Input") host.InputFailure = failure;
        else application.Updating += _ => throw failure;

        var actual = Assert.Throws<InvalidOperationException>((Action)application.Run);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(actual,Is.SameAs(failure));
            Assert.That(host.DisposeCount,Is.EqualTo(1));
            Assert.That(GameApplication.Current,Is.Null);
            Assert.That(TaskManager.IsInitialized,Is.False);
            Assert.That(SceneManager.Current,Is.Null);
        }
        InputSystem.UpdateSystem();
    }

    [Test]
    public void Run_PreservesAnInputSourceReplacedDuringClosing()
    {
        var host = new TestHost(frameCount: 1);
        var replacement = new TestHost(frameCount: 0);
        using var application = new GameApplication(new GameApplicationOptions(),host);
        application.Closing += () => InputSystem.Initialize(replacement);
        try
        {
            application.Run();
            InputSystem.UpdateSystem();
            Assert.That(host.InputUpdates,Is.EqualTo(1));
            Assert.That(replacement.InputUpdates,Is.EqualTo(1));
        }
        finally { InputSystem.DetachSource(replacement); replacement.Dispose(); }
    }

    private sealed class CountingSystem : IgdrasilEngine.Engine.ECS.System
    {
        public int SceneStarts, EntityStarts, SceneUpdates, EntityUpdates, SceneEnds, EntityEnds;
        public override void OnStartScene() => SceneStarts++;
        public override void OnStart(Entity entity) => EntityStarts++;
        public override void OnUpdateScene(float deltaTime) => SceneUpdates++;
        public override void OnUpdate(Entity entity, float deltaTime) => EntityUpdates++;
        public override void OnEndScene() => SceneEnds++;
        public override void OnEnd(Entity entity) => EntityEnds++;
    }

    private sealed class CountingLegacyRenderer : LegacyRenderer
    {
        public int SceneStarts, EntityStarts, SceneUpdates, EntityUpdates, SceneEnds, EntityEnds;
        public override void OnStartScene() => SceneStarts++;
        public override void OnStart(Entity entity) => EntityStarts++;
        public override void OnUpdateScene(float deltaTime) => SceneUpdates++;
        public override void OnUpdate(Entity entity, float deltaTime) => EntityUpdates++;
        public override void OnEndScene() => SceneEnds++;
        public override void OnEnd(Entity entity) => EntityEnds++;
    }

    private sealed class TestHost(int frameCount) : IGameLoopHost, IInputSource
    {
        private int _remainingFrames = frameCount;
        public int DisposeCount { get; private set; }
        public IInputSource InputSource => this;
        public int InputUpdates { get; private set; }
        public Exception? InputFailure { get; set; }
        public Queue<IReadOnlyList<InputEvent>> InputFrames { get; } = [];
        public IReadOnlyList<InputEvent> Update()
        {
            ObjectDisposedException.ThrowIf(DisposeCount != 0,this);
            InputUpdates++;
            if (InputFailure is not null) throw InputFailure;
            return InputFrames.TryDequeue(out var events) ? events : [];
        }
        public ForgeContext Context => throw new NotSupportedException();
        public ForgeWindow Window => throw new NotSupportedException();
        public void Initialize() { }
        public bool PumpEvents() => _remainingFrames-- > 0;
        public bool Render(Scene? scene, float delta, Action<ForgeFrame, float>? rendering) => true;
        public void Dispose() => DisposeCount++;
    }
}
