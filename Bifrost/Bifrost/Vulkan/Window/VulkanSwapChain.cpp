#define NOMINMAX
#include "VulkanSwapChain.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Queues/VulkanQueue.h"
#include "../Images/VulkanImage.h"
#include "../Images/VulkanImageView.h"
#include "../Synchronization/VulkanSemaphore.h"
#include "../Synchronization/VulkanFence.h"
#include "../Converters/Converters.h"
#include "../../Core/Resources/EnumFlags.h"
#include "../../Utils/BifrostLogging.h"
#include <algorithm>
#include <string>
namespace bifrost::vulkan
{
    namespace
    {
        SwapChainStatus Status(vk::Result result)
        {
            switch(result) {
            case vk::Result::eSuccess: return SwapChainStatus::Success;
            case vk::Result::eSuboptimalKHR: return SwapChainStatus::Suboptimal;
            case vk::Result::eErrorOutOfDateKHR: return SwapChainStatus::OutOfDate;
            case vk::Result::eErrorSurfaceLostKHR: return SwapChainStatus::SurfaceLost;
            case vk::Result::eTimeout: case vk::Result::eNotReady: return SwapChainStatus::NotReady;
            default: throw vk::SystemError(vk::make_error_code(result), "Swapchain operation failed");
            }
        }
    }
    VulkanSwapChain::VulkanSwapChain(const VulkanWindowData* windowData, LogicalDevice& device, const SwapChainProperties& properties)
        : SwapChain(device, properties), _windowData(windowData)
    {
        const auto& native = dynamic_cast<const VulkanLogicalDevice&>(device);
        if (!native.IsExtensionEnabled(VK_KHR_SWAPCHAIN_EXTENSION_NAME)) throw std::logic_error("Enable VK_KHR_swapchain on the Vulkan logical device.");
        if (!_properties.preferredImageCount) throw std::invalid_argument("Preferred image count must be positive.");
        const auto families = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal().getQueueFamilyProperties();
        for (auto* queue : device.getQueues())
        {
            if (!_properties.graphicsQueue && (families[queue->getFamilyIndex()].queueFlags & vk::QueueFlagBits::eGraphics)) _properties.graphicsQueue = queue;
            if (!_properties.presentQueue && device.getParent()->IsWindowSupported(queue->getFamilyIndex(), windowData)) _properties.presentQueue = queue;
        }
        if (!_properties.graphicsQueue || !_properties.presentQueue || _properties.graphicsQueue->getIsReleased() || _properties.presentQueue->getIsReleased() ||
            _properties.graphicsQueue->getParent() != &device || _properties.presentQueue->getParent() != &device ||
            !(families[_properties.graphicsQueue->getFamilyIndex()].queueFlags & vk::QueueFlagBits::eGraphics) ||
            !device.getParent()->IsWindowSupported(_properties.presentQueue->getFamilyIndex(), windowData))
            throw std::invalid_argument("Swapchain requires compatible graphics and presentation queues.");
        Create();
    }
    bool VulkanSwapChain::SupportsPresentCompletion() const
    { return getDevice() && dynamic_cast<const VulkanLogicalDevice&>(*getDevice()).IsFeatureEnabled("swapchainMaintenance1"); }
    bool VulkanSwapChain::IsSuspended() const
    {
        if (!_windowData || !_windowData->getParent() || _windowData->getParent()->getIsClosed()) return true;
        if (glfwGetWindowAttrib(_windowData->getParent()->getHandle(), GLFW_ICONIFIED)) return true;
        const auto size = _windowData->getParent()->getFramebufferSize(); return !size.width || !size.height;
    }
    bool VulkanSwapChain::NeedsRecreation() const
    {
        if (SwapChain::NeedsRecreation()) return true;
        if (IsSuspended()) return false;
        const auto size = _windowData->getParent()->getFramebufferSize();
        return size.width != _framebufferWidth || size.height != _framebufferHeight;
    }
    void VulkanSwapChain::Create()
    {
        _info.width = _info.height = _info.imageCount = 0; _info.format = Format::Undefined;
        if (IsSuspended()) return;
        auto& device = dynamic_cast<VulkanLogicalDevice&>(*getDevice());
        const auto formats = device.getParent()->GetSurfaceFormats(_windowData);
        const auto capabilities = device.getParent()->GetSurfaceCapabilities(_windowData);
        const auto modes = device.getParent()->GetSurfacePresentModes(_windowData);
        if (formats.empty() || modes.empty()) throw std::runtime_error("Surface has no supported formats or present modes.");
        if (!HasFlags(capabilities.supportedUsageFlags, ImageUsageFlags::ColorAttachment)) throw std::runtime_error("Surface does not support color attachments.");
        auto format = formats.front();
        for (const auto& candidate : formats)
            if (candidate.format == Format::B8G8R8A8Srgb && candidate.colorSpace == ColorSpace::SrgbNonlinear) { format = candidate; break; }
        if (format.format == Format::Undefined) format.format = Format::B8G8R8A8Srgb;
        auto mode = PresentMode::Fifo;
        if (!_properties.verticalSync)
            for (auto preferred : {PresentMode::Mailbox, PresentMode::Immediate, PresentMode::FifoRelaxed, PresentMode::Fifo})
                if (std::find(modes.begin(), modes.end(), preferred) != modes.end()) { mode = preferred; break; }
        if (_properties.presentMode)
        {
            mode = *_properties.presentMode;
            if (std::find(modes.begin(), modes.end(), mode) == modes.end())
                throw std::invalid_argument("The explicitly requested present mode is not supported by this surface.");
        }
        const auto framebuffer = _windowData->getParent()->getFramebufferSize();
        uint32_t width = capabilities.currentExtent.width, height = capabilities.currentExtent.height;
        if (width == UINT32_MAX)
        {
            width = std::clamp(framebuffer.width, capabilities.minImageExtent.width, capabilities.maxImageExtent.width);
            height = std::clamp(framebuffer.height, capabilities.minImageExtent.height, capabilities.maxImageExtent.height);
        }
        if (!width || !height) return;
        auto count = (std::max)(_properties.preferredImageCount, capabilities.minImageCount);
        if (capabilities.maxImageCount) count = (std::min)(count, capabilities.maxImageCount);
        vk::SwapchainCreateInfoKHR info{};
        info.surface = *_windowData->getSurface(); info.minImageCount = count;
        info.imageFormat = Converters::FormatConverter.Convert(format.format); info.imageColorSpace = Converters::ColorSpaceConverter.Convert(format.colorSpace);
        info.imageExtent.width = width; info.imageExtent.height = height; info.imageArrayLayers = 1; info.imageUsage = vk::ImageUsageFlagBits::eColorAttachment;
        uint32_t families[] = {_properties.graphicsQueue->getFamilyIndex(), _properties.presentQueue->getFamilyIndex()};
        info.imageSharingMode = families[0] == families[1] ? vk::SharingMode::eExclusive : vk::SharingMode::eConcurrent;
        if (families[0] != families[1]) { info.queueFamilyIndexCount = 2; info.pQueueFamilyIndices = families; }
        info.preTransform = Converters::SurfaceTransformConverter.Convert(capabilities.currentTransform);
        info.presentMode = Converters::PresentModeConverter.Convert(mode); info.clipped = true;
        for (auto candidate : {CompositeAlphaFlag::Opaque, CompositeAlphaFlag::PreMultiplied, CompositeAlphaFlag::PostMultiplied, CompositeAlphaFlag::Inherit})
            if ((capabilities.supportedCompositeAlpha & candidate) == candidate) { info.compositeAlpha = Converters::CompositeAlphaConverter.Convert(candidate); break; }
        auto replacement = vk::raii::SwapchainKHR(device.getInternal(), info);
        const char* modeName = mode == PresentMode::Mailbox ? "Mailbox" : mode == PresentMode::Immediate ? "Immediate" :
            mode == PresentMode::FifoRelaxed ? "FIFO relaxed" : "FIFO";
        std::vector<std::unique_ptr<Image>> images; std::vector<std::unique_ptr<ImageView>> views;
        std::vector<vk::raii::Fence> fences;
        for (auto handle : replacement.getImages())
        {
            ImageProperties p{}; p.format = format.format; p.extent = {width, height, 1}; p.usage = ImageUsageFlags::ColorAttachment;
            auto image = std::make_unique<VulkanImage>(device, p, handle);
            ImageViewProperties v{}; v.image = image.get(); v.format = p.format;
            views.push_back(std::make_unique<VulkanImageView>(device, v)); images.push_back(std::move(image));
            if (SupportsPresentCompletion()) fences.emplace_back(device.getInternal(), vk::FenceCreateInfo{});
        }
        _swapChain = std::move(replacement); _images = std::move(images); _views = std::move(views); _presentFences = std::move(fences);
        _presentPending.assign(_images.size(), false); _framebufferWidth = framebuffer.width; _framebufferHeight = framebuffer.height;
        _info.width = width; _info.height = height; _info.imageCount = static_cast<uint32_t>(_images.size()); _info.format = format.format;
        BF_LOG_INFO((std::string("Swapchain present mode: ") + modeName + "; extent: " +
            std::to_string(width) + "x" + std::to_string(height) + "; images: " + std::to_string(_info.imageCount)).c_str());
    }
    void VulkanSwapChain::WaitForPresentation()
    {
        if (!getDevice()) return;
        auto& device = dynamic_cast<VulkanLogicalDevice&>(*getDevice());
        if (SupportsPresentCompletion())
        {
            for (size_t i = 0; i < _presentPending.size(); ++i)
                if (_presentPending[i]) { const auto result = device.getInternal().waitForFences(*_presentFences[i], true, UINT64_MAX); (void)result; _presentPending[i] = false; }
        }
        else if (_properties.presentQueue) _properties.presentQueue->WaitIdle();
    }
    void VulkanSwapChain::ClearImages()
    {
        _views.clear(); _images.clear(); _presentFences.clear(); _presentPending.clear(); _swapChain.clear();
        _info.width = _info.height = _info.imageCount = 0;
    }
    void VulkanSwapChain::RecreateInternal()
    { getDevice()->WaitIdle(); WaitForPresentation(); ClearImages(); Create(); }
    SwapChainAcquireResult VulkanSwapChain::AcquireInternal(Semaphore& available, Fence* acquired, uint64_t timeout)
    {
        const auto& device = dynamic_cast<const VulkanLogicalDevice&>(*getDevice()).getInternal();
        uint32_t index = UINT32_MAX;
        const auto result = static_cast<vk::Result>(_swapChain.getDispatcher()->vkAcquireNextImageKHR(static_cast<VkDevice>(*device),
            static_cast<VkSwapchainKHR>(*_swapChain), timeout, static_cast<VkSemaphore>(*dynamic_cast<VulkanSemaphore&>(available).getInternal()),
            acquired ? static_cast<VkFence>(*dynamic_cast<VulkanFence&>(*acquired).getInternal()) : VK_NULL_HANDLE, &index));
        const auto status = Status(result);
        return {status, status == SwapChainStatus::Success || status == SwapChainStatus::Suboptimal ? index : UINT32_MAX};
    }
    SwapChainStatus VulkanSwapChain::PresentInternal(Queue& queue, uint32_t index, Semaphore& finished)
    {
        if (!getDevice()->getParent()->IsWindowSupported(queue.getFamilyIndex(), _windowData)) throw std::invalid_argument("Queue cannot present to this surface.");
        const auto& native = dynamic_cast<VulkanQueue&>(queue).getInternal();
        const auto semaphore = *dynamic_cast<VulkanSemaphore&>(finished).getInternal(); const auto chain = *_swapChain;
        vk::PresentInfoKHR info{}; info.waitSemaphoreCount = 1; info.pWaitSemaphores = &semaphore;
        info.swapchainCount = 1; info.pSwapchains = &chain; info.pImageIndices = &index;
        vk::SwapchainPresentFenceInfoEXT presentation{}; vk::Fence fence{};
        if (SupportsPresentCompletion())
        {
            auto& device = dynamic_cast<VulkanLogicalDevice&>(*getDevice()).getInternal();
            if (_presentPending[index]) { const auto result = device.waitForFences(*_presentFences[index], true, UINT64_MAX); (void)result; }
            device.resetFences(*_presentFences[index]); fence = *_presentFences[index];
            presentation.swapchainCount = 1; presentation.pFences = &fence; info.pNext = &presentation;
        }
        const auto result = static_cast<vk::Result>(native.getDispatcher()->vkQueuePresentKHR(static_cast<VkQueue>(*native), reinterpret_cast<const VkPresentInfoKHR*>(&info)));
        const auto status = Status(result);
        if (SupportsPresentCompletion()) _presentPending[index] = true;
        return status;
    }
    void VulkanSwapChain::Release()
    {
        if (getIsReleased()) return;
        ReleaseFrameLoop();
        try { getDevice()->WaitIdle(); WaitForPresentation(); } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        ClearImages(); _windowData = nullptr; SwapChain::Release();
    }
    VulkanSwapChain::~VulkanSwapChain() { Release(); }
}
