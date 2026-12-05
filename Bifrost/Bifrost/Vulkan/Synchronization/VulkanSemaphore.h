#pragma once
#include "../../Core/Synchronization/Semaphore.h"
#include <vulkan/vulkan_raii.hpp>

namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanSemaphore final : public Semaphore
    {
        vk::raii::Semaphore _semaphore = nullptr;
    protected:
        uint64_t GetValueInternal() const override;
        bool WaitInternal(uint64_t value, uint64_t timeoutNanoseconds) const override;
        void SignalInternal(uint64_t value) override;
    public:
        VulkanSemaphore(VulkanLogicalDevice& device, const SemaphoreProperties& properties);
        ~VulkanSemaphore() override;
        void Release() override;
        const vk::raii::Semaphore& getInternal() const { return _semaphore; }
    };
}
