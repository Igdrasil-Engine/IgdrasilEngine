#include "VulkanImageView.h"
#include "VulkanImage.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/DescriptorConverters.h"
#include "../Converters/ResourceConverters.h"
#include "../Converters/Converters.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanImageView::VulkanImageView(VulkanLogicalDevice& device, const ImageViewProperties& p) : ImageView(device, p)
    {
        if (p.type == ImageViewType::CubeArray && !device.IsFeatureEnabled("imageCubeArray"))
            throw std::logic_error("Enable imageCubeArray before creating cube array views.");
        vk::ImageViewCreateInfo info{};
        info.image = dynamic_cast<VulkanImage&>(*p.image).getHandle();
        info.viewType = DescriptorNative(p.type); info.format = Converters::FormatConverter.Convert(p.format);
        info.components.r = DescriptorNative(p.components.r); info.components.g = DescriptorNative(p.components.g);
        info.components.b = DescriptorNative(p.components.b); info.components.a = DescriptorNative(p.components.a);
        info.subresourceRange.aspectMask = ToVulkan(p.subresource.aspects);
        info.subresourceRange.baseMipLevel = p.subresource.baseMipLevel; info.subresourceRange.levelCount = p.subresource.levelCount;
        info.subresourceRange.baseArrayLayer = p.subresource.baseArrayLayer; info.subresourceRange.layerCount = p.subresource.layerCount;
        _view = vk::raii::ImageView(device.getInternal(), info);
    }
    VulkanImageView::~VulkanImageView() { Release(); }
    void VulkanImageView::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _view.clear(); DeviceResource::Release();
    }
}
