using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Exceptions;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Core;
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
    public SupportedRenderFeatures Features => SupportedRenderFeatures.ModernRendering;
    public GraphicsAPI WindowGraphicsAPI => new(
        ContextAPI.Vulkan, 
        ContextProfile.Core, 
        ContextFlags.ForwardCompatible, 
        new APIVersion(ApiVersion)
    );

    // Backend State
    private Vk? _vk;
    internal VulkanInstance? Instance { get; private set; }
    internal SurfaceKHR? Surface { get; private set; }
    internal VulkanPhysicalDevice? SelectedDevice { get; private set; }
    public ILogicalDevice? LogicalDevice { get; private set; }
    internal VulkanLogicalDevice? VulkanLogicalDevice => LogicalDevice as VulkanLogicalDevice;
    private List<VulkanPhysicalDevice>? _devices;


    public void Load(LoadProperties properties)
    {
        var deviceOptions = NormalizeDeviceOptions(properties);
        _vk = Vk.GetApi();
        Instance = new VulkanInstance(this, _vk, properties);
        if (properties.VkSurface != null) Surface = Instance.CreateSurface(properties.VkSurface);
        _devices = Instance.GetPhysicalDevices().OrderBy(x => properties.DeviceOrderFunction(x)).ToList();
        if (_devices.Count == 0) throw new BifrostBackendException(this, "No Vulkan devices found.");
        SelectedDevice = _devices.First();
        LogicalDevice = SelectedDevice.CreateLogicalDevice(deviceOptions);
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
    }

    private static LogicalDeviceCreateOptions NormalizeDeviceOptions(LoadProperties properties)
    {
        if (properties.VkSurface == null)
            return properties.LogicalDeviceOptions;

        if (properties.LogicalDeviceOptions.Extensions.Contains(SwapchainExtensionName, StringComparer.Ordinal))
            return properties.LogicalDeviceOptions;

        return new LogicalDeviceCreateOptions
        {
            Queues = properties.LogicalDeviceOptions.Queues,
            Features = properties.LogicalDeviceOptions.Features,
            Extensions = [.. properties.LogicalDeviceOptions.Extensions, SwapchainExtensionName]
        };
    }
}
