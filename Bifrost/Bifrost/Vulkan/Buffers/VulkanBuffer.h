#pragma once
#include "../../Core/Buffers/Buffer.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanBuffer final : public Buffer
    {
        vk::raii::Buffer _buffer = nullptr;
    public:
        VulkanBuffer(VulkanLogicalDevice& device, const BufferProperties& properties);
        ~VulkanBuffer() override;
        void Release() override;
        const vk::raii::Buffer& getInternal() const { return _buffer; }
    };
}
