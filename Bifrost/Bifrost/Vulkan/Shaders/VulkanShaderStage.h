#pragma once
#include "../../Core/Shaders/ShaderStage.h"
#include "VulkanShader.h"
#include "../Converters/DescriptorConverters.h"
namespace bifrost::vulkan
{
    class VulkanShaderStage
    {
        std::string _entry;
        std::vector<uint8_t> _data;
        std::vector<vk::SpecializationMapEntry> _entries;
        vk::SpecializationInfo _specialization{};
        vk::PipelineShaderStageCreateInfo _info{};
    public:
        explicit VulkanShaderStage(const ShaderStage& stage);
        VulkanShaderStage(const VulkanShaderStage&) = delete;
        VulkanShaderStage& operator=(const VulkanShaderStage&) = delete;
        const vk::PipelineShaderStageCreateInfo& getInfo() const { return _info; }
    };
}
