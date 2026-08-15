using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Windowing;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class RenderBackendSessionTests
{
    [Test]
    public void SwitchBackend_CreatesDeviceSessionAndSelectsPreferredRenderPath()
    {
        var backend = new TestRenderBackend();
        var session = new RenderBackendSession(new Version(1, 0), logger: null);

        session.SwitchBackend(
            "Test",
            backend,
            manager: null,
            deviceOrderFunction: device => device.DeviceProperties.DeviceName == "Fast" ? 0 : 100,
            renderPathSelectionRequest: new RenderPathSelectionRequest(
                RenderPathExecutionMode.Headless,
                [RenderPathKind.TransferOnly]));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(backend.InitializeBackendCalls, Is.EqualTo(1));
            Assert.That(backend.DiscoverPhysicalDevicesCalls, Is.EqualTo(1));
            Assert.That(backend.CreateDeviceSessionCalls, Is.EqualTo(1));
            Assert.That(backend.ActivateDeviceSessionCalls, Is.EqualTo(1));
            Assert.That(session.DeviceSession, Is.Not.Null);
            Assert.That(session.DeviceSession!.PhysicalDevice.DeviceProperties.DeviceName, Is.EqualTo("Fast"));
            Assert.That(session.DeviceSession.ActiveRenderPath.Kind, Is.EqualTo(RenderPathKind.TransferOnly));
            Assert.That(backend.DeviceSession, Is.SameAs(session.DeviceSession));
            Assert.That(backend.LogicalDevice, Is.SameAs(session.DeviceSession.LogicalDevice));
        }
    }

    private sealed class TestRenderBackend : IRenderBackend
    {
        private readonly IReadOnlyList<IPhysicalDevice> _physicalDevices =
        [
            new TestPhysicalDevice("Slow"),
            new TestPhysicalDevice("Fast")
        ];

        public string Name => "Test";

        public GraphicsAPI WindowGraphicsAPI => new(ContextAPI.None, ContextProfile.Core, ContextFlags.Default, new APIVersion(1, 0));

        public RenderDeviceSession? DeviceSession { get; private set; }

        public ILogicalDevice? LogicalDevice => DeviceSession?.LogicalDevice;

        public IShaderCompilerLibrary ShaderCompilers { get; } = new TestShaderCompilerLibrary();

        public IReadOnlyList<RenderPathDescriptor> RenderPaths { get; } =
        [
            new RenderPathDescriptor(
                "Dynamic",
                "Dynamic",
                RenderPathKind.DynamicRendering,
                priority: 300,
                supportedModes: [RenderPathExecutionMode.Presentation, RenderPathExecutionMode.Headless]),
            new RenderPathDescriptor(
                "Transfer",
                "Transfer",
                RenderPathKind.TransferOnly,
                priority: 100,
                supportedModes: [RenderPathExecutionMode.Headless])
        ];

        public int InitializeBackendCalls { get; private set; }

        public int DiscoverPhysicalDevicesCalls { get; private set; }

        public int CreateDeviceSessionCalls { get; private set; }

        public int ActivateDeviceSessionCalls { get; private set; }

        public void InitializeBackend(LoadProperties properties) => InitializeBackendCalls++;

        public IReadOnlyList<IPhysicalDevice> DiscoverPhysicalDevices()
        {
            DiscoverPhysicalDevicesCalls++;
            return _physicalDevices;
        }

        public RenderDeviceSession CreateDeviceSession(RenderDeviceSessionCreateRequest request)
        {
            CreateDeviceSessionCalls++;
            var renderPath = RenderPathSelector.SelectBest(RenderPaths, request.RenderPathSelectionRequest);
            return new RenderDeviceSession(this, request.PhysicalDevice, new TestLogicalDevice(), request.LogicalDeviceOptions, renderPath);
        }

        public void ActivateDeviceSession(RenderDeviceSession deviceSession)
        {
            ActivateDeviceSessionCalls++;
            DeviceSession = deviceSession;
        }

        public void Load(LoadProperties properties) => throw new NotSupportedException("The staged session flow should be used in this test.");

        public IRenderPresentationContext? CreatePresentationContext(RenderWindow window) => null;

        public void Unload() => DeviceSession = null;
    }

    private sealed class TestPhysicalDevice(string deviceName) : IPhysicalDevice
    {
        public PhysicalDeviceProperties DeviceProperties { get; } = new(
            new Version(1, 0),
            deviceName,
            DeviceType.DiscreteGpu,
            [],
            []);

        public IEnumerable<string> DeviceFeatures => [];

        public QueueFamilyProperties QueueFamilyProperties { get; } = new(
        [
            new QueueFamilyDescription(
                index: 0,
                queueCount: 1,
                timestampValidBits: 0,
                flags: 0,
                supportsGraphics: true,
                supportsCompute: false,
                supportsTransfer: true,
                supportsSparseBinding: false,
                supportsPresentation: false)
        ]);

        public IEnumerable<VersionedData<string>> GetDeviceExtensionProperties(string? layerName = null) => [];

        public IEnumerable<VersionedData<(string name, string description, Version implementationVersion)>> DeviceLayerProperties => [];

        public ILogicalDevice CreateLogicalDevice(LogicalDeviceCreateOptions options) => new TestLogicalDevice();
    }

    private sealed class TestLogicalDevice : ILogicalDevice
    {
        public IReadOnlyCollection<IGraphicsQueue> Queues { get; } = [];

        public IGraphicsQueue? GetQueue(GraphicsQueueRoles roles) => null;
    }

    private sealed class TestShaderCompilerLibrary : IShaderCompilerLibrary
    {
        public IReadOnlyList<IShaderCompiler> Compilers => [];

        public bool TryResolve(ShaderCompilationRequest request, out IShaderCompiler? compiler)
        {
            compiler = null;
            return false;
        }

        public IShaderCompiler Resolve(ShaderCompilationRequest request) =>
            throw new InvalidOperationException("No shader compilers are registered for the test backend.");

        public ShaderCompilationResult Compile(ShaderCompilationRequest request) =>
            throw new InvalidOperationException("No shader compilers are registered for the test backend.");
    }
}
