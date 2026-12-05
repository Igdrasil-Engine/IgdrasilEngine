#pragma once
#include "../../Core/Memory/DeviceMemory.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanDeviceMemory final : public DeviceMemory
    {
        VulkanLogicalDevice& _device;
        vk::raii::DeviceMemory _memory = nullptr;
        uint64_t _atomSize;
        uint32_t _typeIndex;
        VulkanDeviceMemory(VulkanLogicalDevice& device, const vk::MemoryRequirements& requirements,
            vk::Buffer buffer, vk::Image image, uint32_t typeIndex);
        vk::MappedMemoryRange GetMappedRange(uint64_t offset, uint64_t size) const;
    protected:
        void* MapInternal() override;
        void UnmapInternal() override;
        void FlushInternal(uint64_t offset, uint64_t size) override;
        void InvalidateInternal(uint64_t offset, uint64_t size) override;
    public:
        VulkanDeviceMemory(VulkanLogicalDevice& device, const vk::MemoryRequirements& requirements,
            vk::Buffer buffer, vk::Image image, MemoryProperty required, MemoryProperty preferred);
        ~VulkanDeviceMemory() override;
        const vk::raii::DeviceMemory& getInternal() const { return _memory; }
        uint32_t getMemoryTypeIndex() const { return _typeIndex; }
    };
}
