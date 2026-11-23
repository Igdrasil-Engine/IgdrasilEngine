#include "VulkanBuffer.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Memory/VulkanDeviceMemory.h"
#include "../Converters/ResourceConverters.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanBuffer::VulkanBuffer(VulkanLogicalDevice& device, const BufferProperties& properties) : Buffer(device, properties)
    {
        vk::BufferCreateInfo info{};
        info.size = properties.size; info.usage = ToVulkan(properties.usage); info.sharingMode = vk::SharingMode::eExclusive;
        _buffer = vk::raii::Buffer(device.getInternal(), info);
        const auto requirements = _buffer.getMemoryRequirements();
        _requirements = {requirements.size, requirements.alignment, requirements.memoryTypeBits};
        auto memory = std::make_unique<VulkanDeviceMemory>(device, requirements, *_buffer, vk::Image{},
            properties.requiredMemory, properties.preferredMemory);
        _buffer.bindMemory(*memory->getInternal(), 0);
        _memory = std::move(memory);
    }
    VulkanBuffer::~VulkanBuffer() { Release(); }
    void VulkanBuffer::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice());
        ReleaseDependents();
        _buffer.clear();
        MemoryResource::Release();
    }
}
