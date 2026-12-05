#include "VulkanWindowData.h"
#include "../VulkanRenderBackend.h"


#include "VulkanSwapChain.h"

namespace bifrost::vulkan
{
    VulkanWindowData::VulkanWindowData(const Window* window) :
        BackendWindowData(window->getBackend()),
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
        BackendWindowData::Close();
        _surface.clear();
        _window = nullptr;
    }

    VulkanWindowData::~VulkanWindowData()
    {
        Close();
    }

    SwapChain& VulkanWindowData::CreateSwapChain(LogicalDevice& device, const SwapChainProperties& properties)
    {
        if (_window == nullptr || device.getParent() == nullptr || device.getParent()->getBackend() != _backend)
            throw std::invalid_argument("Swap chain requires an open window and a device from the same backend.");
        auto swapChain = std::make_unique<VulkanSwapChain>(this, device, properties);
        auto& result = *swapChain;
        _swapChains.push_back(std::move(swapChain));
        return result;
    }
}
