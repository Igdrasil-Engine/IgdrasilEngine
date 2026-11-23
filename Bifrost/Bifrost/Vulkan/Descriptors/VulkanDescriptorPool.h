#pragma once
#include "../../Core/Descriptors/DescriptorPool.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanDescriptorPool final : public DescriptorPool
    {
        vk::raii::DescriptorPool _pool = nullptr;
    protected:
        std::unique_ptr<DescriptorSet> AllocateInternal(DescriptorSetLayout& layout) override;
        void ResetInternal() override;
    public:
        VulkanDescriptorPool(VulkanLogicalDevice& device, const DescriptorPoolProperties& properties);
        ~VulkanDescriptorPool() override;
        void Release() override;
        const vk::raii::DescriptorPool& getInternal() const { return _pool; }
    };
}
