using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;
using IgdrasilEngine.Engine.Bifrost.Exceptions;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Core;
using IgdrasilEngine.Engine.Bifrost.Vulkan.RenderPaths;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Core;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan;

public class VulkanRenderBackend : IRenderBackend
{
    private const string SwapchainExtensionName = "VK_KHR_swapchain";
    internal static readonly Version32 ApiVersion = Vk.Version13;
    internal static readonly Version32 EngineVersion = Vk.MakeVersion(1, 0, 0);

    public static void Initialize() =>
        WindowManager.RegisterRenderBackend(new VulkanRenderBackend());

    // Backend Description
    public string Name => "Vulkan";
    public GraphicsAPI WindowGraphicsAPI => new(
        ContextAPI.Vulkan,
        ContextProfile.Core,
        ContextFlags.ForwardCompatible,
        new APIVersion(ApiVersion)
    );
    public IShaderCompilerLibrary ShaderCompilers { get; } = VulkanShaderCompilerLibraryFactory.CreateDefault();
    public IReadOnlyList<RenderPathDescriptor> RenderPaths => VulkanRenderPathCatalog.Build(_activeFeatureRequirements);
    public RenderDeviceSession? DeviceSession { get; private set; }

    // Backend State
    private Vk? _vk;
    internal VulkanInstance? Instance { get; private set; }
    internal SurfaceKHR? Surface { get; private set; }
    internal VulkanPhysicalDevice? SelectedDevice => DeviceSession?.PhysicalDevice as VulkanPhysicalDevice;
    public ILogicalDevice? LogicalDevice => DeviceSession?.LogicalDevice;
    internal VulkanLogicalDevice? VulkanLogicalDevice => LogicalDevice as VulkanLogicalDevice;
    private LogicalDeviceFeatureRequirements _activeFeatureRequirements = new();
    private LoadProperties? _loadProperties;

    public void InitializeBackend(LoadProperties properties)
    {
        ArgumentNullException.ThrowIfNull(properties);

        _loadProperties = properties;
        _activeFeatureRequirements = properties.LogicalDeviceOptions.Features;
        _vk = Vk.GetApi();
        Instance = new VulkanInstance(this, _vk, properties);
        if (properties.VkSurface != null) Surface = Instance.CreateSurface(properties.VkSurface);
    }

    public IReadOnlyList<IPhysicalDevice> DiscoverPhysicalDevices()
    {
        if (Instance == null)
            throw new BifrostBackendException(this, "Vulkan backend must be initialized before physical-device discovery.");

        return Instance.GetPhysicalDevices().Cast<IPhysicalDevice>().ToArray();
    }

    public RenderDeviceSession CreateDeviceSession(RenderDeviceSessionCreateRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.PhysicalDevice is not VulkanPhysicalDevice selectedDevice)
            throw new BifrostBackendException(this, "The selected physical device does not belong to the Vulkan backend.");

        var normalizedOptions = NormalizeDeviceOptions(request.LogicalDeviceOptions, _loadProperties);
        var selectedRenderPath = RenderPathSelector.SelectBest(RenderPaths, request.RenderPathSelectionRequest);
        var logicalDevice = selectedDevice.CreateLogicalDevice(normalizedOptions);

        return new RenderDeviceSession(this, selectedDevice, logicalDevice, normalizedOptions, selectedRenderPath);
    }

    public void ActivateDeviceSession(RenderDeviceSession deviceSession)
    {
        ArgumentNullException.ThrowIfNull(deviceSession);
        if (!ReferenceEquals(deviceSession.Backend, this))
            throw new BifrostBackendException(this, "Cannot activate a device session created by another backend.");

        DeviceSession = deviceSession;
        _activeFeatureRequirements = deviceSession.CreateOptions.Features;
    }

    public void Load(LoadProperties properties)
    {
        InitializeBackend(properties);
        var physicalDevices = DiscoverPhysicalDevices().OrderBy(device => properties.DeviceOrderFunction(device)).ToArray();
        if (physicalDevices.Length == 0)
            throw new BifrostBackendException(this, "No Vulkan devices found.");

        var deviceSession = CreateDeviceSession(new RenderDeviceSessionCreateRequest(
            physicalDevices[0],
            properties.LogicalDeviceOptions,
            new RenderPathSelectionRequest(
                properties.VkSurface == null ? RenderPathExecutionMode.Headless : RenderPathExecutionMode.Presentation)));
        ActivateDeviceSession(deviceSession);
    }

    public IRenderPresentationContext? CreatePresentationContext(RenderWindow window)
    {
        if (Instance == null || window.Window.VkSurface == null)
            return null;

        var surface = Instance.CreateSurface(window.Window.VkSurface);
        if (surface == null)
            return null;

        var binding = new VulkanPresentationBinding(Instance, window, surface.Value);
        return new VulkanPresentationContext(this, window, binding);
    }

    public void Unload()
    {
        Instance?.Dispose();
        _vk?.Dispose();
        _vk = null;
        _loadProperties = null;
        DeviceSession = null;
        _activeFeatureRequirements = new LogicalDeviceFeatureRequirements();
    }

    private static LogicalDeviceCreateOptions NormalizeDeviceOptions(
        LogicalDeviceCreateOptions options,
        LoadProperties? properties)
    {
        if (properties?.VkSurface == null)
            return options;

        if (options.Extensions.Contains(SwapchainExtensionName, StringComparer.Ordinal))
            return options;

        return new LogicalDeviceCreateOptions
        {
            Queues = options.Queues,
            Features = options.Features,
            Extensions = [.. options.Extensions, SwapchainExtensionName]
        };
    }
}
