using System.Text;
using IgdrasilEngine.Engine.Bifrost.Exceptions;
using IgdrasilEngine.Engine.Bifrost.Window;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.Core;
using Silk.NET.Core.Contexts;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public class VulkanInstance : IDisposable
{
    internal ILogger? Logger { get; }
    internal VulkanRenderBackend Backend { get; }
    internal Vk Vulkan { get; }
    internal KhrSurface? KhrSurface { get; }
    internal Instance InstanceHandle => _instance;
    private Instance _instance;

    public unsafe VulkanInstance(VulkanRenderBackend backend, Vk vk, LoadProperties properties)
    {
        Backend = backend;
        Vulkan = vk;
        byte** extPtr;
        uint extCount;
        if (properties.VkSurface != null)
        {
            extPtr = properties.VkSurface.GetRequiredExtensions(out extCount);
            if (extCount != 0)
            {
                properties.Logger?.Debug("Vulkan required extensions:");
                foreach (var e in SilkMarshal.PtrToStringArray((nint)extPtr, (int)extCount))
                    properties.Logger?.Debug(e);
            }
        }
        else
        {
            extCount = 0;
            extPtr = null;
        }

        var appInfo = new ApplicationInfo
        {
            SType = StructureType.ApplicationInfo,
            PApplicationName = SilkMarshal.StringToMemory(properties.Title).AsPtr<byte>(),
            ApplicationVersion = (Version32)properties.AppVersion,
            PEngineName = SilkMarshal.StringToMemory("Bifrost Vulkan").AsPtr<byte>(),
            EngineVersion = VulkanRenderBackend.EngineVersion,
            ApiVersion = VulkanRenderBackend.ApiVersion
        };
        var instanceInfo = new InstanceCreateInfo
        {
            SType = StructureType.InstanceCreateInfo,
            PApplicationInfo = &appInfo,
            EnabledExtensionCount = extCount,
            PpEnabledExtensionNames = extPtr,
            EnabledLayerCount = 0,
            PpEnabledLayerNames = null
        };
        var code = vk.CreateInstance(&instanceInfo, null, out _instance);
        if (code != Result.Success)
            throw new BifrostBackendException(backend, "Failed to create Vulkan instance. Error code: " + code);
        vk.TryGetInstanceExtension<KhrSurface>(_instance, out var khrSurface);
        KhrSurface = khrSurface;
        Logger = properties.Logger;

        SilkMarshal.Free((nint)appInfo.PApplicationName);
        SilkMarshal.Free((nint)appInfo.PEngineName);
    }

    public unsafe IEnumerable<VulkanPhysicalDevice> GetPhysicalDevices()
    {
        uint deviceCount = 0;
        var code = Vulkan.EnumeratePhysicalDevices(_instance, ref deviceCount, null);
        if (code != Result.Success)
            throw new BifrostBackendException(Backend, "Failed to enumerate Vulkan devices. Error code: " + code);
        if (deviceCount == 0)
            return [];

        var devices = new VulkanPhysicalDevice[deviceCount];
        var physicalDevices = new PhysicalDevice[deviceCount];
        fixed (PhysicalDevice* physicalDevicesPtr = physicalDevices)
        {
            code = Vulkan.EnumeratePhysicalDevices(_instance, ref deviceCount, physicalDevicesPtr);
            if (code != Result.Success)
                throw new BifrostBackendException(Backend, "Failed to read Vulkan devices. Error code: " + code);
        }

        for (var i = 0; i < deviceCount; i++)
            devices[i] = new VulkanPhysicalDevice(this, physicalDevices[i]);
        return devices;
    }

    public unsafe SurfaceKHR? CreateSurface(IVkSurface surface) => surface.Create<AllocationCallbacks>(_instance.ToHandle(), null).ToSurface();

    public unsafe void DestroySurface(SurfaceKHR surface)
    {
        if (surface.Handle == 0 || KhrSurface == null)
            return;

        KhrSurface.DestroySurface(_instance, surface, null);
    }

    public unsafe void Dispose()
    {
        Vulkan.DestroyInstance(_instance, null);
    }
}
