#include "VulkanCommandPool.h"
#include "VulkanCommandBuffer.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Resources/WaitForResourceIdle.h"

namespace bifrost::vulkan
{
    VulkanCommandPool::VulkanCommandPool(VulkanLogicalDevice& device, const CommandPoolProperties& properties)
        : CommandPool(device, properties)
    {
        vk::CommandPoolCreateInfo info{};
        info.queueFamilyIndex = properties.familyIndex;
        if (properties.transient) info.flags |= vk::CommandPoolCreateFlagBits::eTransient;
        if (properties.resetCommandBuffer) info.flags |= vk::CommandPoolCreateFlagBits::eResetCommandBuffer;
        _pool = vk::raii::CommandPool(device.getInternal(), info);
    }

    VulkanCommandPool::~VulkanCommandPool() { Release(); }

    std::unique_ptr<CommandBuffer> VulkanCommandPool::AllocateInternal(CommandBufferLevel level)
    {
        auto& device = dynamic_cast<VulkanLogicalDevice&>(getDevice());
        vk::CommandBufferAllocateInfo info{};
        info.commandPool = *_pool;
        info.commandBufferCount = 1;
        info.level = level == CommandBufferLevel::Primary ? vk::CommandBufferLevel::ePrimary : vk::CommandBufferLevel::eSecondary;
        auto buffers = device.getInternal().allocateCommandBuffers(info);
        return std::make_unique<VulkanCommandBuffer>(*this, level, std::move(buffers.front()));
    }

    void VulkanCommandPool::ResetInternal(bool releaseResources)
    {
        vk::CommandPoolResetFlags flags{};
        if (releaseResources) flags |= vk::CommandPoolResetFlagBits::eReleaseResources;
        _pool.reset(flags);
    }

    void VulkanCommandPool::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice());
        CommandPool::Release();
        _pool.clear();
    }
}
