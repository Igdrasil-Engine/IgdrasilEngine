#include "VulkanBufferView.h"
#include "VulkanBuffer.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/Converters.h"
#include "../../Core/Images/CopyTexelSize.h"
#include "../../Core/Resources/EnumFlags.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanBufferView::VulkanBufferView(VulkanLogicalDevice& device, const BufferViewProperties& p) : BufferView(device, p)
    {
        const auto& physical = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal();
        const auto limits = physical.getProperties().limits;
        if (p.offset % limits.minTexelBufferOffsetAlignment != 0 ||
            p.range / GetCopyTexelSize(p.format, ImageAspect::Color) > limits.maxTexelBufferElements)
            throw std::invalid_argument("Texel view exceeds device range/alignment limits.");
        const auto format = Converters::FormatConverter.Convert(p.format);
        const auto features = physical.getFormatProperties(format).bufferFeatures;
        const auto usage = p.buffer->getProperties().usage;
        if ((HasFlags(usage, BufferUsage::UniformTexel) && !(features & vk::FormatFeatureFlagBits::eUniformTexelBuffer)) ||
            (HasFlags(usage, BufferUsage::StorageTexel) && !(features & vk::FormatFeatureFlagBits::eStorageTexelBuffer)))
            throw std::invalid_argument("Format does not support the buffer's texel usages.");
        vk::BufferViewCreateInfo info{};
        info.buffer = *dynamic_cast<VulkanBuffer&>(*p.buffer).getInternal();
        info.format = format; info.offset = p.offset; info.range = p.range;
        _view = vk::raii::BufferView(device.getInternal(), info);
    }
    VulkanBufferView::~VulkanBufferView() { Release(); }
    void VulkanBufferView::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _view.clear(); DeviceResource::Release();
    }
}
