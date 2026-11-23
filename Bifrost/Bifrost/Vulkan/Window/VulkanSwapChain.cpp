#define NOMINMAX

// #include <cstdint> // Necessary for uint32_t
#include <limits> // Necessary for std::numeric_limits
#include <algorithm> // Necessary for std::clamp
#include <stdexcept>
#include "../../Utils/BifrostLogging.h"

#include "VulkanSwapChain.h"

#include "../Converters/ColorSpaceConverter.h"
#include "../Converters/Converters.h"
#include "../Converters/FormatConverter.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"


namespace bifrost::vulkan
{
    
    const std::vector preferredPresentModes = {
        PresentMode::Mailbox,
        PresentMode::FifoRelaxed,
        PresentMode::Fifo,
        PresentMode::Immediate
    };

    VulkanSwapChain::VulkanSwapChain(const VulkanWindowData* windowData, LogicalDevice& device) :
    bifrost::SwapChain(device),
    _windowData(windowData),
    SwapChain(this),
    SwapChainImageViews(this)
    {
        Create();
    }

    void VulkanSwapChain::Create()
    {
        const auto* windowData = _windowData;
        const auto& vkDevice = dynamic_cast<const VulkanLogicalDevice&>(*getDevice());
        const auto formats = vkDevice.getParent()->GetSurfaceFormats(windowData);
        const auto capabilities = vkDevice.getParent()->GetSurfaceCapabilities(windowData);
        const auto presentModes = vkDevice.getParent()->GetSurfacePresentModes(windowData);
        if (formats.empty() || presentModes.empty())
            throw std::runtime_error("The surface has no supported formats or present modes.");

        const auto formatIt = std::find_if(
            formats.begin(),
            formats.end(),
            [](const SurfaceFormat& format)
            {
                return format.format == Format::B8G8R8A8Srgb
                    && format.colorSpace == ColorSpace::SrgbNonlinear;
            });
        const auto format = formatIt != formats.end() ? *formatIt : formats[0];

        auto presentMode = PresentMode::Undefined;
        for (auto mode : preferredPresentModes)
            if (std::find(presentModes.begin(), presentModes.end(), mode) != presentModes.end())
            {
                presentMode = mode;
                break;
            }
        if (presentMode == PresentMode::Undefined) presentMode = presentModes[0];

        vk::Extent2D extent;
        if (capabilities.currentExtent.width != std::numeric_limits<uint32_t>::max())
        {
            extent.width = capabilities.currentExtent.width;
            extent.height = capabilities.currentExtent.height;
        }
        else
        {
            const Extent2D framebuffer = windowData->getParent()->FramebufferSize;
            extent.width = std::clamp<uint32_t>(
                framebuffer.width,
                capabilities.minImageExtent.width,
                capabilities.maxImageExtent.width);
            extent.height = std::clamp<uint32_t>(
                framebuffer.height,
                capabilities.minImageExtent.height,
                capabilities.maxImageExtent.height);
        }

        auto minImageCount = std::max(3u, capabilities.minImageCount);
        if (0 < capabilities.maxImageCount && capabilities.maxImageCount < minImageCount)
            minImageCount = capabilities.maxImageCount;


        const auto imageFormat = Converters::FormatConverter.Convert(format.format);
        auto swapChainCreateInfo = vk::SwapchainCreateInfoKHR{};
        swapChainCreateInfo.surface = windowData->getSurface();
        swapChainCreateInfo.minImageCount = minImageCount;
        swapChainCreateInfo.imageFormat = imageFormat;
        swapChainCreateInfo.imageColorSpace = Converters::ColorSpaceConverter.Convert(format.colorSpace);
        swapChainCreateInfo.imageExtent = extent;
        swapChainCreateInfo.imageArrayLayers = 1;
        swapChainCreateInfo.imageUsage = vk::ImageUsageFlagBits::eColorAttachment;
        swapChainCreateInfo.imageSharingMode = vk::SharingMode::eExclusive;
        swapChainCreateInfo.preTransform = Converters::SurfaceTransformConverter.Convert(capabilities.currentTransform);
        swapChainCreateInfo.presentMode = Converters::PresentModeConverter.Convert(presentMode);
        swapChainCreateInfo.clipped = VK_TRUE;
        swapChainCreateInfo.compositeAlpha = vk::CompositeAlphaFlagBitsKHR::eOpaque;
        swapChainCreateInfo.oldSwapchain = nullptr;
        if (extent.width == 0 || extent.height == 0)
            throw std::runtime_error("Cannot create a swap chain for a zero-sized framebuffer.");
        auto newSwapChain = vk::raii::SwapchainKHR(vkDevice.getInternal(), swapChainCreateInfo);
        const auto swapChainImages = newSwapChain.getImages();
        std::vector<vk::raii::ImageView> newImageViews;

        vk::ImageViewCreateInfo imageViewCreateInfo;
        imageViewCreateInfo.viewType = vk::ImageViewType::e2D;
        imageViewCreateInfo.format = imageFormat;
        imageViewCreateInfo.subresourceRange = {
            vk::ImageAspectFlagBits::eColor,
            0, 1, 0, 1
        };
        imageViewCreateInfo.components = {
            vk::ComponentSwizzle::eIdentity,
            vk::ComponentSwizzle::eIdentity,
            vk::ComponentSwizzle::eIdentity,
            vk::ComponentSwizzle::eIdentity
        };
        vk::ImageSubresourceRange subresourceRange;
        subresourceRange.aspectMask = vk::ImageAspectFlagBits::eColor;
        subresourceRange.levelCount = 1;
        subresourceRange.layerCount = 1;
        imageViewCreateInfo.subresourceRange = subresourceRange;
        for (auto &image : swapChainImages)
        {
            imageViewCreateInfo.image = image;
            newImageViews.emplace_back(vkDevice.getInternal(), imageViewCreateInfo);
        }
        swapChainImageViews.clear();
        _swapChain = std::move(newSwapChain);
        swapChainImageViews = std::move(newImageViews);
    }

    void VulkanSwapChain::Recreate()
    {
        if (getIsReleased())
            throw std::logic_error("Cannot recreate a released swap chain.");
        const auto size = _windowData->getParent()->getFramebufferSize();
        if (size.width == 0 || size.height == 0) return;
        getDevice()->WaitIdle();
        swapChainImageViews.clear();
        _swapChain.clear();
        Create();
    }

    void VulkanSwapChain::Release()
    {
        if (getIsReleased()) return;
        try { getDevice()->WaitIdle(); }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        swapChainImageViews.clear();
        _swapChain.clear();
        _windowData = nullptr;
        bifrost::SwapChain::Release();
    }

    VulkanSwapChain::~VulkanSwapChain()
    {
        Release();
    }
}
