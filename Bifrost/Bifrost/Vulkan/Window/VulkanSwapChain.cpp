#define NOMINMAX

// #include <cstdint> // Necessary for uint32_t
#include <limits> // Necessary for std::numeric_limits
#include <algorithm> // Necessary for std::clamp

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

    VulkanSwapChain::VulkanSwapChain(const VulkanWindowData* windowData, const LogicalDevice& device) :
    _device(device),
    SwapChain(this),
    Device(this),
    SwapChainImageViews(this)
    {
        const auto& vkDevice = dynamic_cast<const VulkanLogicalDevice&>(device);
        const auto formats = vkDevice.getParent()->GetSurfaceFormats(windowData);
        const auto capabilities = vkDevice.getParent()->GetSurfaceCapabilities(windowData);
        const auto presentModes = vkDevice.getParent()->GetSurfacePresentModes(windowData);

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
        _swapChain = vk::raii::SwapchainKHR(vkDevice.Internal, swapChainCreateInfo);
        const auto swapChainImages = _swapChain.getImages();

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
            swapChainImageViews.emplace_back(vkDevice.Internal, imageViewCreateInfo);
        }
    }

    void VulkanSwapChain::Recreate()
    {
        _device.WaitIdle();
        _swapChain.release();

        // TODO: Implement swap chain recreation
    }

    void VulkanSwapChain::Release()
    {
        SwapChain::Release();
        _swapChain.release();
    }
}
