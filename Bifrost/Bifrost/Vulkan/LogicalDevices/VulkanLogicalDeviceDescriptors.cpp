#include "VulkanLogicalDevice.h"
#include "../Images/VulkanImageView.h"
#include "../Buffers/VulkanBufferView.h"
#include "../Samplers/VulkanSampler.h"
#include "../Descriptors/VulkanDescriptorSetLayout.h"
#include "../Descriptors/VulkanDescriptorPool.h"
namespace bifrost::vulkan
{
    std::unique_ptr<ImageView> VulkanLogicalDevice::CreateImageViewInternal(const ImageViewProperties& p)
    { return std::make_unique<VulkanImageView>(*this, p); }
    std::unique_ptr<BufferView> VulkanLogicalDevice::CreateBufferViewInternal(const BufferViewProperties& p)
    { return std::make_unique<VulkanBufferView>(*this, p); }
    std::unique_ptr<Sampler> VulkanLogicalDevice::CreateSamplerInternal(const SamplerProperties& p)
    { return std::make_unique<VulkanSampler>(*this, p); }
    std::unique_ptr<DescriptorSetLayout> VulkanLogicalDevice::CreateDescriptorSetLayoutInternal(const DescriptorSetLayoutProperties& p)
    { return std::make_unique<VulkanDescriptorSetLayout>(*this, p); }
    std::unique_ptr<DescriptorPool> VulkanLogicalDevice::CreateDescriptorPoolInternal(const DescriptorPoolProperties& p)
    { return std::make_unique<VulkanDescriptorPool>(*this, p); }
}
