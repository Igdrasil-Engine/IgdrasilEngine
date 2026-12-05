#pragma once
#include "VulkanWindowData.h"
#include "../../Core/Window/Backend/SwapChain.h"
namespace bifrost::vulkan
{
    class VulkanSwapChain final : public SwapChain
    {
        const VulkanWindowData* _windowData;
        vk::raii::SwapchainKHR _swapChain = nullptr;
        std::vector<vk::raii::Fence> _presentFences;
        std::vector<bool> _presentPending;
        uint32_t _framebufferWidth = 0, _framebufferHeight = 0;
        void Create();
        void ClearImages();
    protected:
        void RecreateInternal() override;
        SwapChainAcquireResult AcquireInternal(Semaphore& available, Fence* acquired, uint64_t timeout) override;
        SwapChainStatus PresentInternal(Queue& queue, uint32_t index, Semaphore& finished) override;
    public:
        VulkanSwapChain(const VulkanWindowData* windowData, LogicalDevice& device, const SwapChainProperties& properties = {});
        ~VulkanSwapChain() override;
        void Release() override;
        bool IsSuspended() const override;
        bool NeedsRecreation() const override;
        bool SupportsPresentCompletion() const override;
        void WaitForPresentation() override;
        const vk::raii::SwapchainKHR& getSwapChain() const { return _swapChain; }
    };
}
