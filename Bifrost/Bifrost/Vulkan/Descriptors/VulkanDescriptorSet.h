#pragma once
#include "../../Core/Descriptors/DescriptorSet.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanDescriptorPool;
    class VulkanDescriptorSet final : public DescriptorSet
    {
        vk::raii::DescriptorSet _set = nullptr;
    protected:
        void UpdateInternal(const std::vector<DescriptorWrite>& writes) override;
    public:
        VulkanDescriptorSet(VulkanDescriptorPool& pool, DescriptorSetLayout& layout, vk::raii::DescriptorSet set);
        ~VulkanDescriptorSet() override;
        void Release() override;
        const vk::raii::DescriptorSet& getInternal() const { return _set; }
    };
}
