#pragma once
#include "../../Core/Shaders/Shader.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanShader final : public Shader
    {
        std::vector<uint32_t> _words;
        vk::raii::ShaderModule _module = nullptr;
    public:
        VulkanShader(VulkanLogicalDevice& device, const ShaderProperties& properties);
        ~VulkanShader() override;
        bool HasEntryPoint(ShaderStageFlags stage, const std::string& name) const override;
        void Release() override;
        const vk::raii::ShaderModule& getInternal() const { return _module; }
    };
}
