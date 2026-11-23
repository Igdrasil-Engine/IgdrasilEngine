#pragma once
#include "../../Core/Buffers/BufferView.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanBufferView final : public BufferView
    {
        vk::raii::BufferView _view = nullptr;
    public:
        VulkanBufferView(VulkanLogicalDevice& device, const BufferViewProperties& properties);
        ~VulkanBufferView() override;
        void Release() override;
        const vk::raii::BufferView& getInternal() const { return _view; }
    };
}
