#include "VulkanCommandBuffer.h"
#include "VulkanCommandPool.h"
#include "../Resources/WaitForResourceIdle.h"

namespace bifrost::vulkan
{
    VulkanCommandBuffer::VulkanCommandBuffer(VulkanCommandPool& pool, CommandBufferLevel level, vk::raii::CommandBuffer buffer)
        : CommandBuffer(pool, level), _buffer(std::move(buffer)) {}

    VulkanCommandBuffer::~VulkanCommandBuffer() { Release(); }

    void VulkanCommandBuffer::BeginInternal(const CommandBufferBeginInfo& properties)
    {
        vk::CommandBufferBeginInfo info{};
        if (properties.oneTimeSubmit) info.flags |= vk::CommandBufferUsageFlagBits::eOneTimeSubmit;
        if (properties.simultaneousUse) info.flags |= vk::CommandBufferUsageFlagBits::eSimultaneousUse;
        vk::CommandBufferInheritanceInfo inheritance{};
        if (getLevel() == CommandBufferLevel::Secondary) info.pInheritanceInfo = &inheritance;
        _buffer.begin(info);
    }

    void VulkanCommandBuffer::EndInternal() { _buffer.end(); }

    void VulkanCommandBuffer::ResetInternal(bool releaseResources)
    {
        vk::CommandBufferResetFlags flags{};
        if (releaseResources) flags |= vk::CommandBufferResetFlagBits::eReleaseResources;
        _buffer.reset(flags);
    }

    void VulkanCommandBuffer::ExecuteInternal(const std::vector<CommandBuffer*>& buffers)
    {
        std::vector<vk::CommandBuffer> native;
        native.reserve(buffers.size());
        for (const auto* buffer : buffers)
            native.push_back(*dynamic_cast<const VulkanCommandBuffer&>(*buffer).getInternal());
        _buffer.executeCommands(native);
    }

    void VulkanCommandBuffer::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getPool().getDevice());
        _buffer.clear();
        CommandBuffer::Release();
    }
}
