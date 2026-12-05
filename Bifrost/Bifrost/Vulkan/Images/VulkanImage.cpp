#include "VulkanImage.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Memory/VulkanDeviceMemory.h"
#include "../Converters/ResourceConverters.h"
#include "../Converters/Converters.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanImage::VulkanImage(VulkanLogicalDevice& device, const ImageProperties& properties) : Image(device, properties)
    {
        vk::ImageCreateInfo info{};
        if (properties.cubeCompatible) info.flags |= vk::ImageCreateFlagBits::eCubeCompatible;
        info.imageType = properties.type == ImageType::Image1D ? vk::ImageType::e1D :
            properties.type == ImageType::Image2D ? vk::ImageType::e2D : vk::ImageType::e3D;
        info.format = Converters::FormatConverter.Convert(properties.format);
        if (info.format == vk::Format::eUndefined) throw std::invalid_argument("Image format is undefined or unsupported.");
        info.extent.width = properties.extent.width; info.extent.height = properties.extent.height; info.extent.depth = properties.extent.depth;
        info.mipLevels = properties.mipLevels; info.arrayLayers = properties.arrayLayers;
        info.samples = static_cast<vk::SampleCountFlagBits>(properties.samples);
        info.tiling = properties.tiling == ImageTiling::Optimal ? vk::ImageTiling::eOptimal : vk::ImageTiling::eLinear;
        info.usage = Converters::ImageUsageConverter.ConvertMultiple(properties.usage);
        info.sharingMode = vk::SharingMode::eExclusive;
        info.initialLayout = ToVulkan(properties.initialLayout);
        const auto& physical = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal();
        const auto limits = physical.getImageFormatProperties(info.format, info.imageType, info.tiling, info.usage, info.flags);
        if (info.extent.width > limits.maxExtent.width || info.extent.height > limits.maxExtent.height ||
            info.extent.depth > limits.maxExtent.depth || info.mipLevels > limits.maxMipLevels || info.arrayLayers > limits.maxArrayLayers ||
            !(limits.sampleCounts & info.samples)) throw std::invalid_argument("Image configuration exceeds device format limits.");
        _image = vk::raii::Image(device.getInternal(), info);
        const auto requirements = _image.getMemoryRequirements();
        _requirements = {requirements.size, requirements.alignment, requirements.memoryTypeBits};
        auto memory = std::make_unique<VulkanDeviceMemory>(device, requirements, vk::Buffer{}, *_image,
            properties.requiredMemory, properties.preferredMemory);
        _image.bindMemory(*memory->getInternal(), 0);
        _memory = std::move(memory);
    }
    VulkanImage::~VulkanImage() { Release(); }
    VulkanImage::VulkanImage(VulkanLogicalDevice& device, const ImageProperties& properties, vk::Image borrowed)
        : Image(device, properties, true), _borrowed(borrowed) {}
    void VulkanImage::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice());
        ReleaseDependents();
        _image.clear();
        _borrowed = nullptr;
        MemoryResource::Release();
    }
}
