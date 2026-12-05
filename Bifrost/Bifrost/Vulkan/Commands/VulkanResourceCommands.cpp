#include "VulkanCommandBuffer.h"
#include "../Buffers/VulkanBuffer.h"
#include "../Images/VulkanImage.h"
#include "../Converters/ResourceConverters.h"

namespace bifrost::vulkan
{
    namespace
    {
        vk::ImageSubresourceLayers Layers(const ImageSubresourceLayers& sub)
        {
            vk::ImageSubresourceLayers result{};
            result.aspectMask = ToVulkan(sub.aspect); result.mipLevel = sub.mipLevel;
            result.baseArrayLayer = sub.baseArrayLayer; result.layerCount = sub.layerCount;
            return result;
        }
        vk::Offset3D Offset(const bifrost::Offset3D& offset)
        { vk::Offset3D result{}; result.x = offset.x; result.y = offset.y; result.z = offset.z; return result; }
        vk::Extent3D Extent(const bifrost::Extent3D& extent)
        { vk::Extent3D result{}; result.width = extent.width; result.height = extent.height; result.depth = extent.depth; return result; }
        std::vector<vk::BufferImageCopy> BufferImageRegions(const std::vector<BufferImageCopyRegion>& regions)
        {
            std::vector<vk::BufferImageCopy> native;
            for (const auto& r : regions)
            {
                vk::BufferImageCopy item{};
                item.bufferOffset = r.bufferOffset; item.bufferRowLength = r.bufferRowLength; item.bufferImageHeight = r.bufferImageHeight;
                item.imageSubresource = Layers(r.imageSubresource); item.imageOffset = Offset(r.imageOffset); item.imageExtent = Extent(r.imageExtent);
                native.push_back(item);
            }
            return native;
        }
    }
    void VulkanCommandBuffer::CopyBufferInternal(Buffer& source, Buffer& destination, const std::vector<BufferCopyRegion>& regions)
    {
        std::vector<vk::BufferCopy> native;
        for (const auto& r : regions)
        {
            vk::BufferCopy item{}; item.srcOffset = r.sourceOffset; item.dstOffset = r.destinationOffset; item.size = r.size;
            native.push_back(item);
        }
        _buffer.copyBuffer(*dynamic_cast<VulkanBuffer&>(source).getInternal(), *dynamic_cast<VulkanBuffer&>(destination).getInternal(), native);
    }
    void VulkanCommandBuffer::CopyBufferToImageInternal(Buffer& source, Image& destination, ImageLayout layout,
        const std::vector<BufferImageCopyRegion>& regions)
    {
        _buffer.copyBufferToImage(*dynamic_cast<VulkanBuffer&>(source).getInternal(), dynamic_cast<VulkanImage&>(destination).getHandle(),
            ToVulkan(layout), BufferImageRegions(regions));
    }
    void VulkanCommandBuffer::CopyImageToBufferInternal(Image& source, ImageLayout layout, Buffer& destination,
        const std::vector<BufferImageCopyRegion>& regions)
    {
        _buffer.copyImageToBuffer(dynamic_cast<VulkanImage&>(source).getHandle(), ToVulkan(layout),
            *dynamic_cast<VulkanBuffer&>(destination).getInternal(), BufferImageRegions(regions));
    }
    void VulkanCommandBuffer::CopyImageInternal(Image& source, ImageLayout sourceLayout, Image& destination, ImageLayout destinationLayout,
        const std::vector<ImageCopyRegion>& regions)
    {
        std::vector<vk::ImageCopy> native;
        for (const auto& r : regions)
        {
            vk::ImageCopy item{};
            item.srcSubresource = Layers(r.sourceSubresource); item.srcOffset = Offset(r.sourceOffset);
            item.dstSubresource = Layers(r.destinationSubresource); item.dstOffset = Offset(r.destinationOffset); item.extent = Extent(r.extent);
            native.push_back(item);
        }
        _buffer.copyImage(dynamic_cast<VulkanImage&>(source).getHandle(), ToVulkan(sourceLayout),
            dynamic_cast<VulkanImage&>(destination).getHandle(), ToVulkan(destinationLayout), native);
    }
    void VulkanCommandBuffer::PipelineBarrierInternal(const PipelineBarrierInfo& info)
    {
        std::vector<vk::MemoryBarrier> memory;
        std::vector<vk::BufferMemoryBarrier> buffers;
        std::vector<vk::ImageMemoryBarrier> images;
        for (const auto& r : info.memoryBarriers)
        {
            vk::MemoryBarrier item{}; item.srcAccessMask = ToVulkan(r.sourceAccess); item.dstAccessMask = ToVulkan(r.destinationAccess);
            memory.push_back(item);
        }
        for (const auto& r : info.bufferBarriers)
        {
            vk::BufferMemoryBarrier item{};
            item.srcAccessMask = ToVulkan(r.sourceAccess); item.dstAccessMask = ToVulkan(r.destinationAccess);
            item.srcQueueFamilyIndex = r.sourceQueueFamily; item.dstQueueFamilyIndex = r.destinationQueueFamily;
            item.buffer = *dynamic_cast<VulkanBuffer&>(*r.buffer).getInternal(); item.offset = r.offset; item.size = r.size;
            buffers.push_back(item);
        }
        for (const auto& r : info.imageBarriers)
        {
            vk::ImageMemoryBarrier item{};
            item.srcAccessMask = ToVulkan(r.sourceAccess); item.dstAccessMask = ToVulkan(r.destinationAccess);
            item.srcQueueFamilyIndex = r.sourceQueueFamily; item.dstQueueFamilyIndex = r.destinationQueueFamily;
            item.image = dynamic_cast<VulkanImage&>(*r.image).getHandle(); item.oldLayout = ToVulkan(r.oldLayout); item.newLayout = ToVulkan(r.newLayout);
            item.subresourceRange.aspectMask = ToVulkan(r.subresource.aspects);
            item.subresourceRange.baseMipLevel = r.subresource.baseMipLevel; item.subresourceRange.levelCount = r.subresource.levelCount;
            item.subresourceRange.baseArrayLayer = r.subresource.baseArrayLayer; item.subresourceRange.layerCount = r.subresource.layerCount;
            images.push_back(item);
        }
        vk::DependencyFlags flags{};
        if (info.byRegion) flags |= vk::DependencyFlagBits::eByRegion;
        _buffer.pipelineBarrier(ToVulkan(info.sourceStages), ToVulkan(info.destinationStages), flags, memory, buffers, images);
    }
}
