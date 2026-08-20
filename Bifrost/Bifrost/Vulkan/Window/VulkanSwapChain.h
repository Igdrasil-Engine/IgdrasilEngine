#pragma once

#include "VulkanWindowData.h"
#include "../../Core/Window/Backend/SwapChain.h"

namespace bifrost::vulkan
{
    class VulkanSwapChain : public SwapChain
    {
    private:
        vk::raii::SwapchainKHR _swapChain = nullptr;
        std::vector<vk::raii::ImageView> swapChainImageViews;
        const LogicalDevice _device;

    public:
        VulkanSwapChain(const VulkanWindowData* windowData, const LogicalDevice& device);
        void Recreate() override;
        void Release() override;
        GET(VulkanSwapChain, const vk::raii::SwapchainKHR&, SwapChain, {
            return _swapChain;
        })
        GET(VulkanSwapChain, const LogicalDevice&, Device, {
            return _device;
        })
        GET(VulkanSwapChain, const std::vector<vk::raii::ImageView>&, SwapChainImageViews, {
            return swapChainImageViews;
        })
    };
}
