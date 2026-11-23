#include "VulkanDescriptorSet.h"
#include "VulkanDescriptorPool.h"
#include "../../Core/Descriptors/DescriptorSetLayout.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Images/VulkanImageView.h"
#include "../Buffers/VulkanBufferView.h"
#include "../Buffers/VulkanBuffer.h"
#include "../Samplers/VulkanSampler.h"
#include "../Converters/DescriptorConverters.h"
#include "../Converters/ResourceConverters.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanDescriptorSet::VulkanDescriptorSet(VulkanDescriptorPool& pool, DescriptorSetLayout& layout, vk::raii::DescriptorSet set)
        : DescriptorSet(pool, layout), _set(std::move(set)) {}
    VulkanDescriptorSet::~VulkanDescriptorSet() { Release(); }
    void VulkanDescriptorSet::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _set.clear(); DescriptorSet::Release();
    }
    void VulkanDescriptorSet::UpdateInternal(const std::vector<DescriptorWrite>& writes)
    {
        const auto& device = dynamic_cast<const VulkanLogicalDevice&>(getDevice());
        const auto limits = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal().getProperties().limits;
        // Each payload array owns its storage until the single native update call completes.
        std::vector<std::vector<vk::DescriptorBufferInfo>> buffers(writes.size());
        std::vector<std::vector<vk::DescriptorImageInfo>> images(writes.size());
        std::vector<std::vector<vk::BufferView>> texels(writes.size());
        std::vector<vk::WriteDescriptorSet> native;
        for (size_t i = 0; i < writes.size(); ++i)
        {
            const auto& write = writes[i];
            const auto type = getLayout()->GetBinding(write.binding).type;
            for (const auto& payload : write.buffers)
            {
                const bool uniform = type == DescriptorType::UniformBuffer || type == DescriptorType::UniformBufferDynamic;
                const auto alignment = uniform ? limits.minUniformBufferOffsetAlignment : limits.minStorageBufferOffsetAlignment;
                const auto range = payload.range == DeviceMemory::WholeSize ? payload.buffer->getProperties().size - payload.offset : payload.range;
                if (payload.offset % alignment != 0 || range > (uniform ? limits.maxUniformBufferRange : limits.maxStorageBufferRange))
                    throw std::invalid_argument("Descriptor buffer range or offset exceeds device limits.");
                vk::DescriptorBufferInfo info{};
                info.buffer = *dynamic_cast<const VulkanBuffer&>(*payload.buffer).getInternal(); info.offset = payload.offset; info.range = range;
                buffers[i].push_back(info);
            }
            for (const auto& payload : write.images)
            {
                vk::DescriptorImageInfo info{};
                if (payload.sampler) info.sampler = *dynamic_cast<const VulkanSampler&>(*payload.sampler).getInternal();
                if (payload.imageView) { info.imageView = *dynamic_cast<const VulkanImageView&>(*payload.imageView).getInternal(); info.imageLayout = ToVulkan(payload.layout); }
                images[i].push_back(info);
            }
            for (const auto* view : write.texelBuffers)
                texels[i].push_back(*dynamic_cast<const VulkanBufferView&>(*view).getInternal());
            vk::WriteDescriptorSet item{};
            item.dstSet = *_set; item.dstBinding = write.binding; item.dstArrayElement = write.arrayElement;
            item.descriptorType = DescriptorNative(type);
            item.descriptorCount = static_cast<uint32_t>(!buffers[i].empty() ? buffers[i].size() : !images[i].empty() ? images[i].size() : texels[i].size());
            item.pBufferInfo = buffers[i].data(); item.pImageInfo = images[i].data(); item.pTexelBufferView = texels[i].data();
            native.push_back(item);
        }
        device.getInternal().updateDescriptorSets(native, {});
    }
}
