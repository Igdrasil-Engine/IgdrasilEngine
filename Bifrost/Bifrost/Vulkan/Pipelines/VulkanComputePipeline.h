#pragma once
#include "../../Core/Pipelines/ComputePipeline.h"
#include "../../Core/Pipelines/ComputePipelineProperties.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanComputePipeline final : public ComputePipeline
    {
        vk::raii::Pipeline _pipeline = nullptr;
    public:
        VulkanComputePipeline(VulkanLogicalDevice& device, const ComputePipelineProperties& properties);
        ~VulkanComputePipeline() override;
        void Release() override;
        const vk::raii::Pipeline& getInternal() const { return _pipeline; }
    };
}
