#include "VulkanSampler.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/DescriptorConverters.h"
#include "../Resources/WaitForResourceIdle.h"
#include <cmath>
namespace bifrost::vulkan
{
    VulkanSampler::VulkanSampler(VulkanLogicalDevice& device, const SamplerProperties& p) : Sampler(device, p)
    {
        const auto limits = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal().getProperties().limits;
        if ((p.anisotropyEnable && (!device.IsFeatureEnabled("samplerAnisotropy") || p.maxAnisotropy > limits.maxSamplerAnisotropy)) ||
            std::abs(p.mipLodBias) > limits.maxSamplerLodBias)
            throw std::invalid_argument("Sampler features or LOD/anisotropy limits are not satisfied.");
        if ((p.addressU == SamplerAddressMode::MirrorClampToEdge || p.addressV == SamplerAddressMode::MirrorClampToEdge ||
            p.addressW == SamplerAddressMode::MirrorClampToEdge) && !device.IsFeatureEnabled("samplerMirrorClampToEdge"))
            throw std::logic_error("Enable samplerMirrorClampToEdge before using this address mode.");
        vk::SamplerCreateInfo info{};
        info.minFilter = DescriptorNative(p.minFilter); info.magFilter = DescriptorNative(p.magFilter);
        info.mipmapMode = p.mipmapFilter == Filter::Nearest ? vk::SamplerMipmapMode::eNearest : vk::SamplerMipmapMode::eLinear;
        info.addressModeU = DescriptorNative(p.addressU); info.addressModeV = DescriptorNative(p.addressV); info.addressModeW = DescriptorNative(p.addressW);
        info.mipLodBias = p.mipLodBias; info.minLod = p.minLod; info.maxLod = p.maxLod;
        info.anisotropyEnable = p.anisotropyEnable; info.maxAnisotropy = p.maxAnisotropy;
        info.compareEnable = p.compareEnable; info.compareOp = DescriptorNative(p.compareOperation);
        info.borderColor = DescriptorNative(p.borderColor); info.unnormalizedCoordinates = p.unnormalizedCoordinates;
        _sampler = vk::raii::Sampler(device.getInternal(), info);
    }
    VulkanSampler::~VulkanSampler() { Release(); }
    void VulkanSampler::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _sampler.clear(); DeviceResource::Release();
    }
}
