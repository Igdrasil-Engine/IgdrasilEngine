#include "CommandBuffer.h"
#include "CommandPool.h"
#include "../Buffers/Buffer.h"
#include "../Images/Image.h"
#include "../Images/CopyTexelSize.h"
#include "../Resources/EnumFlags.h"
#include <stdexcept>
#include <limits>

namespace bifrost
{
    namespace
    {
        void RequireRecording(const CommandBuffer& commands)
        {
            if (commands.getState() != CommandBufferState::Recording || commands.getPool().getIsReleased())
                throw std::logic_error("Commands require a recording command buffer.");
        }
        void CheckResource(const CommandBuffer& commands, const DeviceResource& resource)
        {
            if (resource.getIsReleased() || &resource.getDevice() != &commands.getPool().getDevice())
                throw std::invalid_argument("Resource must be live and belong to the command buffer's device.");
        }
        void CheckRange(uint64_t offset, uint64_t size, uint64_t capacity)
        {
            if (size == 0 || offset > capacity || size > capacity - offset)
                throw std::out_of_range("Copy/barrier range exceeds resource bounds.");
        }
        uint64_t Multiply(uint64_t a, uint64_t b)
        {
            if (b && a > UINT64_MAX / b) throw std::overflow_error("Copy footprint overflow.");
            return a * b;
        }
        uint64_t Add(uint64_t a, uint64_t b)
        {
            if (b > UINT64_MAX - a) throw std::overflow_error("Copy footprint overflow.");
            return a + b;
        }
        void CheckLayout(ImageLayout layout, bool source)
        {
            if (layout != ImageLayout::General && layout != (source ? ImageLayout::TransferSourceOptimal : ImageLayout::TransferDestinationOptimal))
                throw std::invalid_argument("Copy requires General or the appropriate transfer layout.");
        }
        void CheckImageRegion(const Image& image, const ImageSubresourceLayers& sub, const Offset3D& offset, const Extent3D& extent)
        {
            const auto mip = image.GetMipExtent(sub.mipLevel);
            if (sub.layerCount == 0 || sub.baseArrayLayer >= image.getProperties().arrayLayers ||
                sub.layerCount > image.getProperties().arrayLayers - sub.baseArrayLayer ||
                !HasFlags(image.GetAspects(), sub.aspect) ||
                (sub.aspect != ImageAspect::Color && sub.aspect != ImageAspect::Depth && sub.aspect != ImageAspect::Stencil))
                throw std::invalid_argument("Invalid copy aspect or array layer range.");
            if (offset.x < 0 || offset.y < 0 || offset.z < 0) throw std::out_of_range("Negative image copy offset.");
            CheckRange(offset.x, extent.width, mip.width);
            CheckRange(offset.y, extent.height, mip.height);
            CheckRange(offset.z, extent.depth, mip.depth);
        }
        void CheckBufferImage(const Buffer& buffer, const Image& image, const BufferImageCopyRegion& region)
        {
            CheckImageRegion(image, region.imageSubresource, region.imageOffset, region.imageExtent);
            if (image.getProperties().samples != 1) throw std::invalid_argument("Buffer/image copies require a single-sampled image.");
            const auto bytes = GetCopyTexelSize(image.getProperties().format, region.imageSubresource.aspect);
            // Four-byte alignment also satisfies depth/stencil buffer-copy requirements.
            if (region.bufferOffset % bytes != 0 || region.bufferOffset % 4 != 0)
                throw std::invalid_argument("Buffer/image copy offset must be texel-size and four-byte aligned.");
            const uint64_t row = region.bufferRowLength ? region.bufferRowLength : region.imageExtent.width;
            const uint64_t height = region.bufferImageHeight ? region.bufferImageHeight : region.imageExtent.height;
            if (row < region.imageExtent.width || height < region.imageExtent.height)
                throw std::invalid_argument("Copy row length or image height is too small.");
            const auto slices = Multiply(region.imageExtent.depth, region.imageSubresource.layerCount);
            auto texels = Add(Multiply(slices - 1, Multiply(row, height)), Multiply(region.imageExtent.height - 1, row));
            texels = Add(texels, region.imageExtent.width);
            CheckRange(region.bufferOffset, Multiply(texels, bytes), buffer.getProperties().size);
        }
        void CheckAccess(AccessFlags access)
        {
            if ((static_cast<uint32_t>(access) & ~0x1ffffu) != 0) throw std::invalid_argument("Unknown access flags.");
        }
        void CheckFamilies(uint32_t source, uint32_t destination)
        {
            if ((source == UINT32_MAX) != (destination == UINT32_MAX))
                throw std::invalid_argument("Both queue families must be ignored or specified.");
        }
    }

    void CommandBuffer::CopyBuffer(Buffer& source, Buffer& destination, const std::vector<BufferCopyRegion>& regions)
    {
        if (_rendering) throw std::logic_error("Copies require recording outside rendering.");
        RequireRecording(*this); CheckResource(*this, source); CheckResource(*this, destination);
        if (regions.empty() || !HasFlags(source.getProperties().usage, BufferUsage::TransferSource) ||
            !HasFlags(destination.getProperties().usage, BufferUsage::TransferDestination))
            throw std::invalid_argument("Copy requires regions and transfer buffer usage.");
        for (const auto& r : regions)
        {
            CheckRange(r.sourceOffset, r.size, source.getProperties().size);
            CheckRange(r.destinationOffset, r.size, destination.getProperties().size);
            if (&source == &destination)
                for (const auto& other : regions)
                    if (r.sourceOffset < other.destinationOffset + other.size && other.destinationOffset < r.sourceOffset + r.size)
                        throw std::invalid_argument("Source and destination buffer ranges overlap.");
        }
        CopyBufferInternal(source, destination, regions);
    }

    void CommandBuffer::CopyBufferToImage(Buffer& source, Image& destination, ImageLayout layout, const std::vector<BufferImageCopyRegion>& regions)
    {
        if (_rendering) throw std::logic_error("Copies require recording outside rendering.");
        RequireRecording(*this); CheckResource(*this, source); CheckResource(*this, destination); CheckLayout(layout, false);
        if (regions.empty() || !HasFlags(source.getProperties().usage, BufferUsage::TransferSource) ||
            !HasFlags(destination.getProperties().usage, ImageUsageFlags::TransferDst))
            throw std::invalid_argument("Copy requires regions and transfer usage.");
        for (const auto& r : regions) CheckBufferImage(source, destination, r);
        CopyBufferToImageInternal(source, destination, layout, regions);
    }

    void CommandBuffer::CopyImageToBuffer(Image& source, ImageLayout layout, Buffer& destination, const std::vector<BufferImageCopyRegion>& regions)
    {
        if (_rendering) throw std::logic_error("Copies require recording outside rendering.");
        RequireRecording(*this); CheckResource(*this, source); CheckResource(*this, destination); CheckLayout(layout, true);
        if (regions.empty() || !HasFlags(source.getProperties().usage, ImageUsageFlags::TransferSrc) ||
            !HasFlags(destination.getProperties().usage, BufferUsage::TransferDestination))
            throw std::invalid_argument("Copy requires regions and transfer usage.");
        for (const auto& r : regions) CheckBufferImage(destination, source, r);
        CopyImageToBufferInternal(source, layout, destination, regions);
    }

    void CommandBuffer::CopyImage(Image& source, ImageLayout sourceLayout, Image& destination, ImageLayout destinationLayout,
        const std::vector<ImageCopyRegion>& regions)
    {
        if (_rendering) throw std::logic_error("Copies require recording outside rendering.");
        RequireRecording(*this); CheckResource(*this, source); CheckResource(*this, destination);
        CheckLayout(sourceLayout, true); CheckLayout(destinationLayout, false);
        if (&source == &destination) throw std::invalid_argument("CopyImage currently requires distinct images.");
        if (regions.empty() || !HasFlags(source.getProperties().usage, ImageUsageFlags::TransferSrc) ||
            !HasFlags(destination.getProperties().usage, ImageUsageFlags::TransferDst) ||
            source.getProperties().format != destination.getProperties().format ||
            source.getProperties().samples != destination.getProperties().samples)
            throw std::invalid_argument("Image copy requires matching format/samples and transfer usage.");
        for (const auto& r : regions)
        {
            CheckImageRegion(source, r.sourceSubresource, r.sourceOffset, r.extent);
            CheckImageRegion(destination, r.destinationSubresource, r.destinationOffset, r.extent);
            if (r.sourceSubresource.aspect != r.destinationSubresource.aspect || r.sourceSubresource.layerCount != r.destinationSubresource.layerCount ||
                source.getProperties().type != destination.getProperties().type)
                throw std::invalid_argument("Image copy requires matching aspect, layer count and image type.");
            GetCopyTexelSize(source.getProperties().format, r.sourceSubresource.aspect);
        }
        CopyImageInternal(source, sourceLayout, destination, destinationLayout, regions);
    }

    void CommandBuffer::PipelineBarrier(const PipelineBarrierInfo& info)
    {
        if (_rendering) throw std::logic_error("Memory barriers are supported outside rendering scopes.");
        RequireRecording(*this);
        const auto src = static_cast<uint32_t>(info.sourceStages), dst = static_cast<uint32_t>(info.destinationStages);
        if (src == 0 || dst == 0 || ((src | dst) & ~0x1ffffu) != 0)
            throw std::invalid_argument("Barrier requires valid, nonempty stage masks.");
        for (const auto& barrier : info.memoryBarriers)
        { CheckAccess(barrier.sourceAccess); CheckAccess(barrier.destinationAccess); }
        for (const auto& barrier : info.bufferBarriers)
        {
            if (!barrier.buffer) throw std::invalid_argument("Buffer barrier requires a buffer.");
            CheckResource(*this, *barrier.buffer);
            const auto capacity = barrier.buffer->getProperties().size;
            if (barrier.offset >= capacity) throw std::out_of_range("Barrier offset exceeds the buffer.");
            CheckRange(barrier.offset, barrier.size == DeviceMemory::WholeSize ? capacity - barrier.offset : barrier.size, capacity);
            CheckAccess(barrier.sourceAccess); CheckAccess(barrier.destinationAccess);
            CheckFamilies(barrier.sourceQueueFamily, barrier.destinationQueueFamily);
        }
        for (const auto& barrier : info.imageBarriers)
        {
            if (!barrier.image) throw std::invalid_argument("Image barrier requires an image.");
            CheckResource(*this, *barrier.image);
            CheckAccess(barrier.sourceAccess); CheckAccess(barrier.destinationAccess);
            CheckFamilies(barrier.sourceQueueFamily, barrier.destinationQueueFamily);
            const auto& p = barrier.image->getProperties(); const auto& r = barrier.subresource;
            if (r.aspects == ImageAspect::None || !HasFlags(barrier.image->GetAspects(), r.aspects) ||
                r.levelCount == 0 || r.baseMipLevel >= p.mipLevels || r.levelCount > p.mipLevels - r.baseMipLevel ||
                r.layerCount == 0 || r.baseArrayLayer >= p.arrayLayers || r.layerCount > p.arrayLayers - r.baseArrayLayer)
                throw std::out_of_range("Image barrier subresource range is invalid.");
            if (barrier.newLayout == ImageLayout::Undefined || barrier.newLayout == ImageLayout::Preinitialized ||
                static_cast<unsigned>(barrier.oldLayout) > static_cast<unsigned>(ImageLayout::Preinitialized) ||
                static_cast<unsigned>(barrier.newLayout) > static_cast<unsigned>(ImageLayout::Preinitialized))
                throw std::invalid_argument("Invalid image barrier layout.");
        }
        PipelineBarrierInternal(info);
    }
}
