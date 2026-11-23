#pragma once
#include "../../Core/Pipelines/PipelineLayout.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanPipelineLayout final : public PipelineLayout
    {
        vk::raii::PipelineLayout _layout = nullptr;
    public:
        VulkanPipelineLayout(VulkanLogicalDevice& device, const PipelineLayoutProperties& properties);
        ~VulkanPipelineLayout() override;
        void Release() override;
        const vk::raii::PipelineLayout& getInternal() const { return _layout; }
    };
}
