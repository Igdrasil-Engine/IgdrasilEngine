#include "VulkanLogicalDevice.h"
#include "../Shaders/VulkanShader.h"
#include "../Pipelines/VulkanPipelineLayout.h"
#include "../Pipelines/VulkanComputePipeline.h"
#include "../Pipelines/VulkanGraphicsPipeline.h"
namespace bifrost::vulkan
{
    std::unique_ptr<Shader> VulkanLogicalDevice::CreateShaderInternal(const ShaderProperties& p) { return std::make_unique<VulkanShader>(*this, p); }
    std::unique_ptr<PipelineLayout> VulkanLogicalDevice::CreatePipelineLayoutInternal(const PipelineLayoutProperties& p) { return std::make_unique<VulkanPipelineLayout>(*this, p); }
    std::unique_ptr<ComputePipeline> VulkanLogicalDevice::CreateComputePipelineInternal(const ComputePipelineProperties& p) { return std::make_unique<VulkanComputePipeline>(*this, p); }
    std::unique_ptr<GraphicsPipeline> VulkanLogicalDevice::CreateGraphicsPipelineInternal(const GraphicsPipelineProperties& p) { return std::make_unique<VulkanGraphicsPipeline>(*this, p); }
}
