#include "VulkanDeviceMemory.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/ResourceConverters.h"
#include <algorithm>
#include <stdexcept>
namespace bifrost::vulkan
{
    namespace
    {
        uint32_t ChooseMemoryType(const VulkanLogicalDevice& device, const vk::MemoryRequirements& requirements,
            MemoryProperty required, MemoryProperty preferred)
        {
            const auto& physical = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent());
            const auto memory = physical.getInternal().getMemoryProperties();
            const auto needed = ToVulkan(required), wanted = ToVulkan(preferred);
            uint32_t best = UINT32_MAX, bestScore = 0;
            for (uint32_t i = 0; i < memory.memoryTypeCount; ++i)
            {
                const auto flags = memory.memoryTypes[i].propertyFlags;
                if (!(requirements.memoryTypeBits & (1u << i)) || (flags & needed) != needed) continue;
                auto matches = static_cast<uint32_t>(flags & wanted);
                uint32_t score = 0;
                while(matches) { score += matches & 1u; matches >>= 1; }
                if (best == UINT32_MAX || score > bestScore) { best = i; bestScore = score; }
            }
            if (best == UINT32_MAX) throw std::runtime_error("No compatible memory type satisfies the required properties.");
            return best;
        }
    }
    VulkanDeviceMemory::VulkanDeviceMemory(VulkanLogicalDevice& device, const vk::MemoryRequirements& requirements,
        vk::Buffer buffer, vk::Image image, MemoryProperty required, MemoryProperty preferred)
        : VulkanDeviceMemory(device, requirements, buffer, image, ChooseMemoryType(device, requirements, required, preferred)) {}

    VulkanDeviceMemory::VulkanDeviceMemory(VulkanLogicalDevice& device, const vk::MemoryRequirements& requirements,
        vk::Buffer buffer, vk::Image image, uint32_t typeIndex)
        : DeviceMemory(requirements.size, FromVulkan(dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent())
            .getInternal().getMemoryProperties().memoryTypes[typeIndex].propertyFlags)),
          _device(device),
          _atomSize(dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal().getProperties().limits.nonCoherentAtomSize),
          _typeIndex(typeIndex)
    {
        vk::MemoryDedicatedAllocateInfo dedicated{};
        dedicated.buffer = buffer; dedicated.image = image;
        vk::MemoryAllocateInfo info{};
        info.allocationSize = requirements.size;
        info.memoryTypeIndex = typeIndex;
        info.pNext = &dedicated;
        _memory = vk::raii::DeviceMemory(device.getInternal(), info);
    }
    VulkanDeviceMemory::~VulkanDeviceMemory() { Unmap(); }
    void* VulkanDeviceMemory::MapInternal() { return _memory.mapMemory(0, VK_WHOLE_SIZE); }
    void VulkanDeviceMemory::UnmapInternal() { _memory.unmapMemory(); }
    vk::MappedMemoryRange VulkanDeviceMemory::GetMappedRange(uint64_t offset, uint64_t size) const
    {
        const auto start = offset - offset % _atomSize;
        auto end = offset + size;
        if (end % _atomSize != 0) end += (std::min)(_atomSize - end % _atomSize, getSize() - end);
        vk::MappedMemoryRange range{};
        range.memory = *_memory; range.offset = start; range.size = end - start;
        return range;
    }
    void VulkanDeviceMemory::FlushInternal(uint64_t offset, uint64_t size)
    {
        if (!HasFlags(getProperties(), MemoryProperty::HostCoherent))
            _device.getInternal().flushMappedMemoryRanges(GetMappedRange(offset, size));
    }
    void VulkanDeviceMemory::InvalidateInternal(uint64_t offset, uint64_t size)
    {
        if (!HasFlags(getProperties(), MemoryProperty::HostCoherent))
            _device.getInternal().invalidateMappedMemoryRanges(GetMappedRange(offset, size));
    }
}
