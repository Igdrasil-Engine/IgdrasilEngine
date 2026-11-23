#pragma once

#include "VulkanWindowData.h"
#include "../../Core/Window/Backend/SwapChain.h"

namespace bifrost::vulkan
{
    class VulkanSwapChain : public SwapChain
    {
    private:
        const VulkanWindowData* _windowData;
        vk::raii::SwapchainKHR _swapChain = nullptr;
        std::vector<vk::raii::ImageView> swapChainImageViews;
        void Create();

    public:
        VulkanSwapChain(const VulkanWindowData* windowData, LogicalDevice& device);
        ~VulkanSwapChain() override;
        void Recreate() override;
        void Release() override;
        GET(VulkanSwapChain, const vk::raii::SwapchainKHR&, SwapChain, {
            return _swapChain;
        })
        GET(VulkanSwapChain, const std::vector<vk::raii::ImageView>&, SwapChainImageViews, {
            return swapChainImageViews;
        })
    };
}
