#pragma once

#include <vulkan/vulkan_raii.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Core/Window/Window.h"


namespace bifrost::vulkan
{
    class VulkanWindowData : public BackendWindowData
    {
        friend class VulkanLogicalDevice;
    private:
        const Window* _window = nullptr;
        vk::raii::SurfaceKHR _surface = nullptr;
    public:
        SwapChain& CreateSwapChain(LogicalDevice& device, const SwapChainProperties& properties = {}) override;
        explicit VulkanWindowData(const Window* window);
        ~VulkanWindowData() override;
        void Close() override;

        GET(VulkanWindowData, const vk::raii::SurfaceKHR&, Surface, {
            return _surface;
        })
        GET(VulkanWindowData, const Window*, Parent, {
            return _window;
        })
    };
}
