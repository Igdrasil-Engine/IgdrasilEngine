#pragma once
#include "../../Core/Samplers/Sampler.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanSampler final : public Sampler
    {
        vk::raii::Sampler _sampler = nullptr;
    public:
        VulkanSampler(VulkanLogicalDevice& device, const SamplerProperties& properties);
        ~VulkanSampler() override;
        void Release() override;
        const vk::raii::Sampler& getInternal() const { return _sampler; }
    };
}
