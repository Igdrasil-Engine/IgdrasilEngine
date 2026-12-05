#include "VulkanPipelineLayout.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Descriptors/VulkanDescriptorSetLayout.h"
#include "../Converters/DescriptorConverters.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanPipelineLayout::VulkanPipelineLayout(VulkanLogicalDevice& device, const PipelineLayoutProperties& p) : PipelineLayout(device, p)
    {
        const auto limits = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal().getProperties().limits;
        if (p.setLayouts.size() > limits.maxBoundDescriptorSets) throw std::invalid_argument("Too many pipeline descriptor set layouts.");
        std::vector<vk::DescriptorSetLayout> sets; std::vector<vk::PushConstantRange> ranges;
        for (auto* layout : p.setLayouts) sets.push_back(*dynamic_cast<VulkanDescriptorSetLayout&>(*layout).getInternal());
        for (const auto& range : p.pushConstants)
        {
            if (range.offset + range.size > limits.maxPushConstantsSize) throw std::invalid_argument("Push constant range exceeds device limit.");
            vk::PushConstantRange item{}; item.stageFlags = DescriptorNative(range.stages); item.offset = range.offset; item.size = range.size; ranges.push_back(item);
        }
        vk::PipelineLayoutCreateInfo info{};
        info.setLayoutCount = static_cast<uint32_t>(sets.size()); info.pSetLayouts = sets.data();
        info.pushConstantRangeCount = static_cast<uint32_t>(ranges.size()); info.pPushConstantRanges = ranges.data();
        _layout = vk::raii::PipelineLayout(device.getInternal(), info);
    }
    VulkanPipelineLayout::~VulkanPipelineLayout() { Release(); }
    void VulkanPipelineLayout::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _layout.clear(); DeviceResource::Release();
    }
}
