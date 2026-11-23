#pragma once
#include "../../Core/Synchronization/Fence.h"
#include <vulkan/vulkan_raii.hpp>

namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanFence final : public Fence
    {
        vk::raii::Fence _fence = nullptr;
    protected:
        bool IsSignaledInternal() const override;
        bool WaitInternal(uint64_t timeoutNanoseconds) const override;
        void ResetInternal() override;
    public:
        VulkanFence(VulkanLogicalDevice& device, bool signaled);
        ~VulkanFence() override;
        void Release() override;
        const vk::raii::Fence& getInternal() const { return _fence; }
    };
}
