#pragma once
#include "../../Core/Commands/CommandPool.h"
#include <vulkan/vulkan_raii.hpp>

namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanCommandPool final : public CommandPool
    {
        vk::raii::CommandPool _pool = nullptr;
    protected:
        std::unique_ptr<CommandBuffer> AllocateInternal(CommandBufferLevel level) override;
        void ResetInternal(bool releaseResources) override;
    public:
        VulkanCommandPool(VulkanLogicalDevice& device, const CommandPoolProperties& properties);
        ~VulkanCommandPool() override;
        void Release() override;
        const vk::raii::CommandPool& getInternal() const { return _pool; }
    };
}
