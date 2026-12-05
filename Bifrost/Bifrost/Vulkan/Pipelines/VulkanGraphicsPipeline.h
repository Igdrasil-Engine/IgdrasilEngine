#pragma once
#include "../../Core/Pipelines/GraphicsPipeline.h"
#include "../../Core/Pipelines/GraphicsPipelineProperties.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanGraphicsPipeline final : public GraphicsPipeline
    {
        vk::raii::Pipeline _pipeline = nullptr;
    public:
        VulkanGraphicsPipeline(VulkanLogicalDevice& device, const GraphicsPipelineProperties& properties);
        ~VulkanGraphicsPipeline() override;
        void Release() override;
        const vk::raii::Pipeline& getInternal() const { return _pipeline; }
    };
}
