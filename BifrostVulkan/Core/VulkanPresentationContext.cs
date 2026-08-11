using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;
using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using VulkanSemaphore = Silk.NET.Vulkan.Semaphore;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public sealed unsafe class VulkanPresentationContext : IRenderPresentationContext
{
    private const int MaxFramesInFlight = 2;
    private readonly VulkanRenderBackend _backend;
    private bool _disposed;
    private KhrSwapchain? _swapchainExtension;
    private SwapchainKHR _swapchain;
    private VulkanSemaphore[] _imageAvailableSemaphores = [];
    private VulkanSemaphore[] _renderFinishedSemaphores = [];
    private Fence[] _inFlightFences = [];
    private int _currentFrame;

    public VulkanPresentationContext(
        VulkanRenderBackend backend,
        RenderWindow window,
        VulkanPresentationBinding binding)
    {
        _backend = backend;
        Window = window;
        Binding = binding;
        RefreshSurfaceDetails();
        CreateSwapchainResources();
    }

    public RenderWindow Window { get; }

    public VulkanPresentationBinding Binding { get; }

    public SurfaceCapabilitiesKHR SurfaceCapabilities { get; private set; }

    public SurfaceFormatKHR[] SurfaceFormats { get; private set; } = [];

    public PresentModeKHR[] PresentModes { get; private set; } = [];

    public SwapchainKHR Swapchain => _swapchain;

    public Image[] Images { get; private set; } = [];

    public ImageView[] ImageViews { get; private set; } = [];

    public Format ImageFormat { get; private set; }

    public Extent2D Extent { get; private set; }

    public bool IsInitialized { get; private set; }

    public bool IsInvalidated { get; private set; }

    /// <summary>
    /// Gets the current frame slot index in the frames-in-flight ring buffer.
    /// </summary>
    public uint CurrentFrameIndex => (uint)_currentFrame;

    /// <summary>
    /// Gets synchronization primitives for the current frame slot.
    /// </summary>
    public VulkanPresentationFrameResources CurrentFrameResources => new(
        (uint)_currentFrame,
        _imageAvailableSemaphores[_currentFrame],
        _renderFinishedSemaphores[_currentFrame],
        _inFlightFences[_currentFrame]);

    public void Invalidate()
    {
        if (_disposed)
            return;

        DestroySwapchainResources();
        IsInvalidated = true;
        IsInitialized = false;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        DestroySwapchainResources();
        Binding.Dispose();
        _disposed = true;
    }

    public bool TryAcquireNextImage(out uint imageIndex)
    {
        imageIndex = 0;
        if (_disposed)
            return false;

        if (IsInvalidated || !IsInitialized)
            RecreateSwapchain();

        var logicalDevice = _backend.VulkanLogicalDevice
            ?? throw new InvalidOperationException("Vulkan logical device is not initialized.");
        var instance = _backend.Instance ?? throw new InvalidOperationException("Vulkan instance is not initialized.");

        var fence = _inFlightFences[_currentFrame];
        var waitResult = instance.Vulkan.WaitForFences(logicalDevice.DeviceHandle, [fence], true, ulong.MaxValue);
        if (waitResult != Result.Success)
            throw new InvalidOperationException($"Failed to wait for Vulkan frame fence. Result: {waitResult}");

        var acquireResult = _swapchainExtension!.AcquireNextImage(
            logicalDevice.DeviceHandle,
            _swapchain,
            ulong.MaxValue,
            _imageAvailableSemaphores[_currentFrame],
            default,
            ref imageIndex);

        if (acquireResult == Result.ErrorOutOfDateKhr)
        {
            RecreateSwapchain();
            return false;
        }

        if (acquireResult != Result.Success && acquireResult != Result.SuboptimalKhr)
            throw new InvalidOperationException($"Failed to acquire Vulkan swapchain image. Result: {acquireResult}");

        return true;
    }

    public bool TryPresent(uint imageIndex)
        => TryPresent(imageIndex, []);

    /// <summary>
    /// Tries to present a previously acquired swapchain image and waits on the provided semaphores.
    /// </summary>
    /// <param name="imageIndex">The swapchain image index to present.</param>
    /// <param name="waitSemaphores">Semaphores that must be signaled before presentation can happen.</param>
    /// <returns><see langword="true"/> if presentation succeeded; otherwise, <see langword="false"/>.</returns>
    public bool TryPresent(uint imageIndex, IReadOnlyList<VulkanSemaphore> waitSemaphores)
    {
        if (_disposed)
            return false;

        if (IsInvalidated || !IsInitialized)
            RecreateSwapchain();

        var presentQueue = _backend.VulkanLogicalDevice?.GetQueue(GraphicsQueueRoles.Present) as VulkanGraphicsQueue
            ?? throw new InvalidOperationException("Vulkan present queue is not available.");

        var presentInfo = new PresentInfoKHR
        {
            SType = StructureType.PresentInfoKhr,
            WaitSemaphoreCount = (uint)waitSemaphores.Count,
            PWaitSemaphores = null,
            PSwapchains = null,
            SwapchainCount = 1,
            PImageIndices = null
        };

        unsafe
        {
            var swapchain = _swapchain;
            var imageIndexCopy = imageIndex;
            presentInfo.PSwapchains = &swapchain;
            presentInfo.PImageIndices = &imageIndexCopy;
            if (waitSemaphores.Count == 0)
            {
                var resultWithoutWait = _swapchainExtension!.QueuePresent(presentQueue.QueueHandle, &presentInfo);
                if (resultWithoutWait == Result.ErrorOutOfDateKhr || resultWithoutWait == Result.SuboptimalKhr)
                {
                    RecreateSwapchain();
                    return false;
                }

                if (resultWithoutWait != Result.Success)
                    throw new InvalidOperationException($"Failed to present Vulkan swapchain image. Result: {resultWithoutWait}");
            }
            else
            {
                var waitSemaphoreArray = waitSemaphores.ToArray();
                fixed (VulkanSemaphore* waitSemaphoresPtr = waitSemaphoreArray)
                {
                    presentInfo.PWaitSemaphores = waitSemaphoresPtr;
                    var result = _swapchainExtension!.QueuePresent(presentQueue.QueueHandle, &presentInfo);
                    if (result == Result.ErrorOutOfDateKhr || result == Result.SuboptimalKhr)
                    {
                        RecreateSwapchain();
                        return false;
                    }

                    if (result != Result.Success)
                        throw new InvalidOperationException($"Failed to present Vulkan swapchain image. Result: {result}");
                }
            }
        }

        _currentFrame = (_currentFrame + 1) % MaxFramesInFlight;
        return true;
    }

    /// <summary>
    /// Resets the in-flight fence for the current frame slot before command submission.
    /// </summary>
    public void ResetCurrentFrameFence()
    {
        if (_disposed || !IsInitialized)
            return;

        var logicalDevice = _backend.VulkanLogicalDevice
            ?? throw new InvalidOperationException("Vulkan logical device is not initialized.");
        var instance = _backend.Instance ?? throw new InvalidOperationException("Vulkan instance is not initialized.");
        var fence = _inFlightFences[_currentFrame];
        var resetResult = instance.Vulkan.ResetFences(logicalDevice.DeviceHandle, [fence]);
        if (resetResult != Result.Success)
            throw new InvalidOperationException($"Failed to reset Vulkan frame fence. Result: {resetResult}");
    }

    public void RecreateSwapchain()
    {
        if (_disposed)
            return;

        DestroySwapchainResources();
        RefreshSurfaceDetails();
        CreateSwapchainResources();
        IsInvalidated = false;
    }

    private void RefreshSurfaceDetails()
    {
        var instance = _backend.Instance ?? throw new InvalidOperationException("Vulkan instance is not initialized.");
        var physicalDevice = _backend.SelectedDevice?.PhysicalDeviceHandle
            ?? throw new InvalidOperationException("Vulkan physical device is not selected.");
        var khrSurface = instance.KhrSurface
            ?? throw new InvalidOperationException("VK_KHR_surface is not available.");

        var capabilitiesResult = khrSurface.GetPhysicalDeviceSurfaceCapabilities(
            physicalDevice,
            Binding.Surface,
            out var capabilities);
        if (capabilitiesResult != Result.Success)
            throw new InvalidOperationException($"Failed to query Vulkan surface capabilities. Result: {capabilitiesResult}");

        SurfaceCapabilities = capabilities;
        SurfaceFormats = EnumerateSurfaceFormats(khrSurface, physicalDevice, Binding.Surface);
        PresentModes = EnumeratePresentModes(khrSurface, physicalDevice, Binding.Surface);
    }

    private void CreateSwapchainResources()
    {
        EnsureSwapchainExtension();

        var logicalDevice = _backend.VulkanLogicalDevice
            ?? throw new InvalidOperationException("Vulkan logical device is not initialized.");
        var surfaceFormat = ChooseSurfaceFormat();
        var presentMode = ChoosePresentMode();
        Extent = ChooseExtent();
        ImageFormat = surfaceFormat.Format;

        var imageCount = SurfaceCapabilities.MinImageCount + 1;
        if (SurfaceCapabilities.MaxImageCount > 0 && imageCount > SurfaceCapabilities.MaxImageCount)
            imageCount = SurfaceCapabilities.MaxImageCount;

        var createInfo = new SwapchainCreateInfoKHR
        {
            SType = StructureType.SwapchainCreateInfoKhr,
            Surface = Binding.Surface,
            MinImageCount = imageCount,
            ImageFormat = surfaceFormat.Format,
            ImageColorSpace = surfaceFormat.ColorSpace,
            ImageExtent = Extent,
            ImageArrayLayers = 1,
            ImageUsage = ImageUsageFlags.ColorAttachmentBit,
            ImageSharingMode = SharingMode.Exclusive,
            PreTransform = SurfaceCapabilities.CurrentTransform,
            CompositeAlpha = CompositeAlphaFlagsKHR.OpaqueBitKhr,
            PresentMode = presentMode,
            Clipped = true,
            OldSwapchain = default
        };

        var result = _swapchainExtension!.CreateSwapchain(logicalDevice.DeviceHandle, in createInfo, null, out _swapchain);
        if (result != Result.Success)
            throw new InvalidOperationException($"Failed to create Vulkan swapchain. Result: {result}");

        Images = EnumerateSwapchainImages(_swapchainExtension, logicalDevice.DeviceHandle, _swapchain);
        ImageViews = CreateImageViews(instance: _backend.Instance!, logicalDevice.DeviceHandle, Images, ImageFormat);
        CreateSynchronizationObjects(_backend.Instance!, logicalDevice.DeviceHandle);
        IsInitialized = true;
    }

    private void DestroySwapchainResources()
    {
        if (_backend.Instance == null || _backend.VulkanLogicalDevice == null)
            return;

        foreach (var imageView in ImageViews)
            _backend.Instance.Vulkan.DestroyImageView(_backend.VulkanLogicalDevice.DeviceHandle, imageView, null);

        DestroySynchronizationObjects(_backend.Instance, _backend.VulkanLogicalDevice.DeviceHandle);
        ImageViews = [];
        Images = [];

        if (_swapchain.Handle != 0 && _swapchainExtension != null)
            _swapchainExtension.DestroySwapchain(_backend.VulkanLogicalDevice.DeviceHandle, _swapchain, null);

        _swapchain = default;
        IsInitialized = false;
    }

    private void EnsureSwapchainExtension()
    {
        if (_swapchainExtension != null)
            return;

        var instance = _backend.Instance ?? throw new InvalidOperationException("Vulkan instance is not initialized.");
        var logicalDevice = _backend.VulkanLogicalDevice
            ?? throw new InvalidOperationException("Vulkan logical device is not initialized.");
        if (!instance.Vulkan.TryGetDeviceExtension(instance.InstanceHandle, logicalDevice.DeviceHandle, out KhrSwapchain? swapchainExtension))
            throw new InvalidOperationException("VK_KHR_swapchain device extension is not available.");

        _swapchainExtension = swapchainExtension;
    }

    private SurfaceFormatKHR ChooseSurfaceFormat()
    {
        return SurfaceFormats.FirstOrDefault(format =>
            format.Format == Format.B8G8R8A8Srgb &&
            format.ColorSpace == ColorSpaceKHR.PaceSrgbNonlinearKhr)
            is { Format: not Format.Undefined } preferred
                ? preferred
                : SurfaceFormats.FirstOrDefault();
    }

    private PresentModeKHR ChoosePresentMode()
    {
        if (PresentModes.Contains(PresentModeKHR.MailboxKhr))
            return PresentModeKHR.MailboxKhr;
        if (PresentModes.Contains(PresentModeKHR.ImmediateKhr))
            return PresentModeKHR.ImmediateKhr;

        return PresentModeKHR.FifoKhr;
    }

    private Extent2D ChooseExtent()
    {
        if (SurfaceCapabilities.CurrentExtent.Width != uint.MaxValue)
            return SurfaceCapabilities.CurrentExtent;

        var framebufferSize = Window.Window.FramebufferSize;
        var width = Math.Clamp((uint)framebufferSize.X, SurfaceCapabilities.MinImageExtent.Width, SurfaceCapabilities.MaxImageExtent.Width);
        var height = Math.Clamp((uint)framebufferSize.Y, SurfaceCapabilities.MinImageExtent.Height, SurfaceCapabilities.MaxImageExtent.Height);
        return new Extent2D(width, height);
    }

    private static unsafe SurfaceFormatKHR[] EnumerateSurfaceFormats(KhrSurface khrSurface, PhysicalDevice physicalDevice, SurfaceKHR surface)
    {
        uint formatCount = 0;
        var result = khrSurface.GetPhysicalDeviceSurfaceFormats(physicalDevice, surface, ref formatCount, null);
        if (result != Result.Success || formatCount == 0)
            return [];

        var formats = new SurfaceFormatKHR[formatCount];
        result = khrSurface.GetPhysicalDeviceSurfaceFormats(physicalDevice, surface, ref formatCount, out formats[0]);
        if (result != Result.Success)
            throw new InvalidOperationException($"Failed to query Vulkan surface formats. Result: {result}");

        return formats;
    }

    private static unsafe PresentModeKHR[] EnumeratePresentModes(KhrSurface khrSurface, PhysicalDevice physicalDevice, SurfaceKHR surface)
    {
        uint presentModeCount = 0;
        var result = khrSurface.GetPhysicalDeviceSurfacePresentModes(physicalDevice, surface, ref presentModeCount, null);
        if (result != Result.Success || presentModeCount == 0)
            return [];

        var presentModes = new PresentModeKHR[presentModeCount];
        result = khrSurface.GetPhysicalDeviceSurfacePresentModes(physicalDevice, surface, ref presentModeCount, out presentModes[0]);
        if (result != Result.Success)
            throw new InvalidOperationException($"Failed to query Vulkan present modes. Result: {result}");

        return presentModes;
    }

    private static unsafe Image[] EnumerateSwapchainImages(KhrSwapchain khrSwapchain, Device device, SwapchainKHR swapchain)
    {
        uint imageCount = 0;
        var result = khrSwapchain.GetSwapchainImages(device, swapchain, ref imageCount, null);
        if (result != Result.Success || imageCount == 0)
            return [];

        var images = new Image[imageCount];
        result = khrSwapchain.GetSwapchainImages(device, swapchain, ref imageCount, out images[0]);
        if (result != Result.Success)
            throw new InvalidOperationException($"Failed to query Vulkan swapchain images. Result: {result}");

        return images;
    }

    private static unsafe ImageView[] CreateImageViews(VulkanInstance instance, Device device, IReadOnlyList<Image> images, Format imageFormat)
    {
        var imageViews = new ImageView[images.Count];
        for (var i = 0; i < images.Count; i++)
        {
            var createInfo = new ImageViewCreateInfo
            {
                SType = StructureType.ImageViewCreateInfo,
                Image = images[i],
                ViewType = ImageViewType.Type2D,
                Format = imageFormat,
                Components = new ComponentMapping(
                    ComponentSwizzle.Identity,
                    ComponentSwizzle.Identity,
                    ComponentSwizzle.Identity,
                    ComponentSwizzle.Identity),
                SubresourceRange = new ImageSubresourceRange(
                    ImageAspectFlags.ColorBit,
                    0,
                    1,
                    0,
                    1)
            };

            var result = instance.Vulkan.CreateImageView(device, in createInfo, null, out imageViews[i]);
            if (result != Result.Success)
                throw new InvalidOperationException($"Failed to create Vulkan image view. Result: {result}");
        }

        return imageViews;
    }

    private void CreateSynchronizationObjects(VulkanInstance instance, Device device)
    {
        DestroySynchronizationObjects(instance, device);

        _imageAvailableSemaphores = new VulkanSemaphore[MaxFramesInFlight];
        _renderFinishedSemaphores = new VulkanSemaphore[MaxFramesInFlight];
        _inFlightFences = new Fence[MaxFramesInFlight];

        var semaphoreCreateInfo = new SemaphoreCreateInfo
        {
            SType = StructureType.SemaphoreCreateInfo
        };
        var fenceCreateInfo = new FenceCreateInfo
        {
            SType = StructureType.FenceCreateInfo,
            Flags = FenceCreateFlags.SignaledBit
        };

        for (var i = 0; i < MaxFramesInFlight; i++)
        {
            var semaphoreResult = instance.Vulkan.CreateSemaphore(device, in semaphoreCreateInfo, null, out _imageAvailableSemaphores[i]);
            if (semaphoreResult != Result.Success)
                throw new InvalidOperationException($"Failed to create Vulkan image-available semaphore. Result: {semaphoreResult}");

            semaphoreResult = instance.Vulkan.CreateSemaphore(device, in semaphoreCreateInfo, null, out _renderFinishedSemaphores[i]);
            if (semaphoreResult != Result.Success)
                throw new InvalidOperationException($"Failed to create Vulkan render-finished semaphore. Result: {semaphoreResult}");

            var fenceResult = instance.Vulkan.CreateFence(device, in fenceCreateInfo, null, out _inFlightFences[i]);
            if (fenceResult != Result.Success)
                throw new InvalidOperationException($"Failed to create Vulkan in-flight fence. Result: {fenceResult}");
        }
    }

    private void DestroySynchronizationObjects(VulkanInstance instance, Device device)
    {
        foreach (var semaphore in _imageAvailableSemaphores)
            if (semaphore.Handle != 0)
                instance.Vulkan.DestroySemaphore(device, semaphore, null);

        foreach (var semaphore in _renderFinishedSemaphores)
            if (semaphore.Handle != 0)
                instance.Vulkan.DestroySemaphore(device, semaphore, null);

        foreach (var fence in _inFlightFences)
            if (fence.Handle != 0)
                instance.Vulkan.DestroyFence(device, fence, null);

        _imageAvailableSemaphores = [];
        _renderFinishedSemaphores = [];
        _inFlightFences = [];
        _currentFrame = 0;
    }
}
