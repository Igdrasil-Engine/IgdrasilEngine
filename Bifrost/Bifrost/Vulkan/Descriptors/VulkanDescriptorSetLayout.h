#pragma once
#include "../../Core/Descriptors/DescriptorSetLayout.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanDescriptorSetLayout final : public DescriptorSetLayout
    {
        vk::raii::DescriptorSetLayout _layout = nullptr;
    public:
        VulkanDescriptorSetLayout(VulkanLogicalDevice& device, const DescriptorSetLayoutProperties& properties);
        ~VulkanDescriptorSetLayout() override;
        void Release() override;
        const vk::raii::DescriptorSetLayout& getInternal() const { return _layout; }
    };
}
