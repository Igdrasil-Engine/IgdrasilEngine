#pragma once

#include <vulkan/vulkan_raii.hpp>

#include "../../Core/LogicalDevices/LogicalDevice.h"
#include "../PhysicalDevices/VulkanPhysicalDevice.h"

namespace bifrost::vulkan
{
    class VulkanLogicalDevice : public LogicalDevice
    {
    private:
        vk::raii::Device _device = nullptr;
        bool _timelineSemaphoreEnabled = false;
        std::set<std::string> _enabledFeatures;
        std::set<std::string> _enabledExtensions;
    protected:
        std::unique_ptr<CommandPool> CreateCommandPoolInternal(const CommandPoolProperties& properties) override;
        std::unique_ptr<Fence> CreateFenceInternal(bool signaled) override;
        std::unique_ptr<Semaphore> CreateSemaphoreInternal(const SemaphoreProperties& properties) override;
        std::unique_ptr<Buffer> CreateBufferInternal(const BufferProperties& properties) override;
        std::unique_ptr<Image> CreateImageInternal(const ImageProperties& properties) override;
        std::unique_ptr<ImageView> CreateImageViewInternal(const ImageViewProperties& properties) override;
        std::unique_ptr<BufferView> CreateBufferViewInternal(const BufferViewProperties& properties) override;
        std::unique_ptr<Sampler> CreateSamplerInternal(const SamplerProperties& properties) override;
        std::unique_ptr<DescriptorSetLayout> CreateDescriptorSetLayoutInternal(const DescriptorSetLayoutProperties& properties) override;
        std::unique_ptr<DescriptorPool> CreateDescriptorPoolInternal(const DescriptorPoolProperties& properties) override;
        std::unique_ptr<Shader> CreateShaderInternal(const ShaderProperties& properties) override;
        std::unique_ptr<PipelineLayout> CreatePipelineLayoutInternal(const PipelineLayoutProperties& properties) override;
        std::unique_ptr<ComputePipeline> CreateComputePipelineInternal(const ComputePipelineProperties& properties) override;
        std::unique_ptr<GraphicsPipeline> CreateGraphicsPipelineInternal(const GraphicsPipelineProperties& properties) override;
    public:
        explicit VulkanLogicalDevice(
        const VulkanPhysicalDevice* parent,
        const LogicalDeviceProperties& properties);
        void Release() override;
        ~VulkanLogicalDevice() override;
        void WaitIdle() const override;
        std::vector<std::string> GetShaderCodeFormats() const override { return {"spirv"}; }
        bool IsFeatureEnabled(const char* name) const { return name && _enabledFeatures.count(name) != 0; }
        bool IsExtensionEnabled(const char* name) const { return name && _enabledExtensions.count(name) != 0; }
        GET(VulkanLogicalDevice, const vk::raii::Device&, Internal, {
            return _device;
        })
    };
}
