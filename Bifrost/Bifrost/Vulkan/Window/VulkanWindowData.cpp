#include "VulkanWindowData.h"
#include "../VulkanRenderBackend.h"


#include "VulkanSwapChain.h"

namespace bifrost::vulkan
{
    VulkanWindowData::VulkanWindowData(const Window* window) :
        _window(window),
        Surface(this),
        Parent(this)
    {
        const auto vkBackend = dynamic_cast<const VulkanRenderBackend*>(window->getBackend());
        const auto& instance = vkBackend->getInstance();
        VkSurfaceKHR surface;
        if (glfwCreateWindowSurface(*instance, window->Handle, nullptr, &surface) != 0)
        {
            throw std::runtime_error("failed to create window surface!");
        }
        _surface = vk::raii::SurfaceKHR(instance, surface);
    }

    void VulkanWindowData::Close()
    {
        for (auto& swapChain : _swapChains)
            swapChain.Release();
        _swapChains.clear();
        _surface.release();
        _window = nullptr;
    }

    SwapChain VulkanWindowData::CreateSwapChain(const LogicalDevice& device)
    {
        const auto swapChain = VulkanSwapChain(this, device);
        _swapChains.push_back(swapChain);
        return swapChain;
    }
}
