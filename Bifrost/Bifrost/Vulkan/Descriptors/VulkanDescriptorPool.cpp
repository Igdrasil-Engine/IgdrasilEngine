#include "VulkanDescriptorPool.h"
#include "VulkanDescriptorSet.h"
#include "VulkanDescriptorSetLayout.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/DescriptorConverters.h"
#include "../Resources/WaitForResourceIdle.h"
#include <map>
namespace bifrost::vulkan
{
    VulkanDescriptorPool::VulkanDescriptorPool(VulkanLogicalDevice& device, const DescriptorPoolProperties& p) : DescriptorPool(device, p)
    {
        std::map<DescriptorType, uint32_t> totals;
        for (const auto& size : p.sizes) totals[size.type] += size.count;
        std::vector<vk::DescriptorPoolSize> sizes;
        for (const auto& size : totals)
        { vk::DescriptorPoolSize item{}; item.type = DescriptorNative(size.first); item.descriptorCount = size.second; sizes.push_back(item); }
        vk::DescriptorPoolCreateInfo info{};
        info.flags = vk::DescriptorPoolCreateFlagBits::eFreeDescriptorSet; info.maxSets = p.maxSets;
        info.poolSizeCount = static_cast<uint32_t>(sizes.size()); info.pPoolSizes = sizes.data();
        _pool = vk::raii::DescriptorPool(device.getInternal(), info);
    }
    VulkanDescriptorPool::~VulkanDescriptorPool() { Release(); }
    std::unique_ptr<DescriptorSet> VulkanDescriptorPool::AllocateInternal(DescriptorSetLayout& layout)
    {
        const auto nativeLayout = *dynamic_cast<VulkanDescriptorSetLayout&>(layout).getInternal();
        vk::DescriptorSetAllocateInfo info{};
        info.descriptorPool = *_pool; info.descriptorSetCount = 1; info.pSetLayouts = &nativeLayout;
        auto sets = dynamic_cast<VulkanLogicalDevice&>(getDevice()).getInternal().allocateDescriptorSets(info);
        return std::make_unique<VulkanDescriptorSet>(*this, layout, std::move(sets.front()));
    }
    void VulkanDescriptorPool::ResetInternal() { _pool.reset(); }
    void VulkanDescriptorPool::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); DescriptorPool::Release(); _pool.clear();
    }
}
