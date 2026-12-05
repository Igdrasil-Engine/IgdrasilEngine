#include "Fixtures/TestLogicalDevice.h"
#include "../Bifrost/Core/Images/CopyTexelSize.h"
#include "../Bifrost/Core/Resources/EnumFlags.h"
#include <stdexcept>
#include <type_traits>

using namespace bifrost;
void Check(bool condition, const char* message);
template<typename Exception, typename Action> void RejectMemory(Action action, const char* message)
{
    try { action(); } catch (const Exception&) { return; }
    throw std::runtime_error(message);
}
static_assert(!std::is_copy_constructible_v<Buffer> && !std::is_move_constructible_v<Image>);
static_assert(!std::is_copy_constructible_v<DeviceMemory>);
static_assert((ImageUsageFlags::TransferSrc | ImageUsageFlags::TransferDst) != ImageUsageFlags::Sampled);

void MappingAndCacheRangesAreChecked()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "memory", events);
    BufferProperties p{}; p.size = 64; p.usage = BufferUsage::TransferSource; p.requiredMemory = MemoryProperty::HostVisible;
    auto& buffer = device.CreateBuffer(p);
    auto& memory = buffer.getMemory();
    RejectMemory<std::logic_error>([&] { memory.Flush(); }, "Flush accepted unmapped memory.");
    auto* data = static_cast<uint8_t*>(memory.Map()); data[63] = 42;
    RejectMemory<std::logic_error>([&] { memory.Map(); }, "Duplicate mapping accepted.");
    memory.Flush(63, 1); memory.Invalidate();
    RejectMemory<std::out_of_range>([&] { memory.Flush(63, 2); }, "Out-of-bounds flush accepted.");
    RejectMemory<std::out_of_range>([&] { memory.Invalidate(UINT64_MAX, 1); }, "Overflow range accepted.");
    RejectMemory<std::out_of_range>([&] { memory.Flush(0, 0); }, "Empty flush accepted.");
    memory.Unmap(); memory.Unmap();
    p.requiredMemory = MemoryProperty::DeviceLocal;
    auto& local = device.CreateBuffer(p);
    RejectMemory<std::logic_error>([&] { local.getMemory().Map(); }, "Device-only memory was mapped.");
    const auto count = events.size();
    buffer.Release(); buffer.Release();
    Check(events.size() == count + 2 && events[count] == "buffer released" && events[count + 1] == "memory freed",
        "Allocation was not freed after its buffer, or release was not idempotent.");
    RejectMemory<std::logic_error>([&] { buffer.getMemory(); }, "Released buffer exposed allocation.");
}

void ResourcePropertiesAndMipsAreChecked()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "memory", events);
    BufferProperties buffer{};
    RejectMemory<std::invalid_argument>([&] { device.CreateBuffer(buffer); }, "Empty buffer accepted.");
    ImageProperties image{}; image.extent = {8, 4, 1}; image.mipLevels = 4;
    image.usage = ImageUsageFlags::TransferSrc | ImageUsageFlags::TransferDst;
    auto& resource = device.CreateImage(image);
    Check(resource.GetMipExtent(2).width == 2 && resource.GetMipExtent(3).height == 1, "Mip extent calculation failed.");
    RejectMemory<std::out_of_range>([&] { resource.GetMipExtent(4); }, "Invalid mip accepted.");
    image.mipLevels = 5;
    RejectMemory<std::invalid_argument>([&] { device.CreateImage(image); }, "Too many mip levels accepted.");
    image.mipLevels = 1; image.extent.depth = 2;
    RejectMemory<std::invalid_argument>([&] { device.CreateImage(image); }, "Invalid 2D depth accepted.");
    image.extent.depth = 1; image.initialLayout = ImageLayout::General;
    RejectMemory<std::invalid_argument>([&] { device.CreateImage(image); }, "Invalid initial layout accepted.");
    image.initialLayout = ImageLayout::Undefined; image.format = Format::D24UnormS8Uint;
    auto& depth = device.CreateImage(image);
    Check(HasFlags(depth.GetAspects(), ImageAspect::Depth | ImageAspect::Stencil), "Depth/stencil aspects missing.");
    Check(GetCopyTexelSize(Format::D24UnormS8Uint, ImageAspect::Stencil) == 1, "Stencil footprint is incorrect.");
}

void CopyCommandsRejectInvalidResourcesAndFootprints()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "memory", events), foreign(nullptr, "foreign", events);
    auto& commands = device.CreateCommandPool({}).Allocate();
    BufferProperties p{}; p.size = 256; p.usage = BufferUsage::TransferSource | BufferUsage::TransferDestination;
    auto& source = device.CreateBuffer(p); auto& destination = device.CreateBuffer(p); auto& foreignBuffer = foreign.CreateBuffer(p);
    RejectMemory<std::logic_error>([&] { commands.CopyBuffer(source, destination, {{0, 0, 16}}); }, "Copy outside recording accepted.");
    commands.Begin(); commands.CopyBuffer(source, destination, {{0, 0, 16}});
    RejectMemory<std::out_of_range>([&] { commands.CopyBuffer(source, destination, {{UINT64_MAX, 0, 8}}); }, "Overflow source range accepted.");
    RejectMemory<std::invalid_argument>([&] { commands.CopyBuffer(source, source, {{0, 4, 16}}); }, "Overlapping copy accepted.");
    RejectMemory<std::invalid_argument>([&] { commands.CopyBuffer(source, foreignBuffer, {{0, 0, 16}}); }, "Foreign copy accepted.");
    ImageProperties ip{}; ip.extent = {8, 8, 1}; ip.mipLevels = 2; ip.arrayLayers = 2;
    ip.usage = ImageUsageFlags::TransferSrc | ImageUsageFlags::TransferDst;
    auto& image = device.CreateImage(ip); auto& otherImage = device.CreateImage(ip);
    BufferImageCopyRegion region{}; region.imageExtent = {8, 8, 1};
    commands.CopyBufferToImage(source, image, ImageLayout::TransferDestinationOptimal, {region});
    commands.CopyImageToBuffer(image, ImageLayout::TransferSourceOptimal, destination, {region});
    region.bufferOffset = 4;
    RejectMemory<std::out_of_range>([&] { commands.CopyBufferToImage(source, image, ImageLayout::General, {region}); }, "Buffer footprint overrun accepted.");
    region.bufferOffset = 0; region.imageSubresource.mipLevel = 1;
    RejectMemory<std::out_of_range>([&] { commands.CopyBufferToImage(source, image, ImageLayout::General, {region}); }, "Mip overrun accepted.");
    region.imageExtent = {4, 4, 1}; region.imageSubresource.baseArrayLayer = 1;
    commands.CopyBufferToImage(source, image, ImageLayout::General, {region});
    region.bufferRowLength = UINT32_MAX; region.bufferImageHeight = UINT32_MAX; region.imageSubresource.baseArrayLayer = 0;
    region.imageSubresource.layerCount = 2;
    RejectMemory<std::overflow_error>([&] { commands.CopyBufferToImage(source, image, ImageLayout::General, {region}); }, "Copy arithmetic overflow accepted.");
    ImageCopyRegion copy{}; copy.extent = {4, 4, 1};
    commands.CopyImage(image, ImageLayout::TransferSourceOptimal, otherImage, ImageLayout::TransferDestinationOptimal, {copy});
    source.Release();
    RejectMemory<std::invalid_argument>([&] { commands.CopyBuffer(source, destination, {{0, 0, 16}}); }, "Released source accepted.");
    commands.End();
}

void BarriersCheckStatesRangesAndLayouts()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "memory", events);
    auto& commands = device.CreateCommandPool({}).Allocate();
    BufferProperties p{}; p.size = 64; p.usage = BufferUsage::TransferDestination;
    auto& buffer = device.CreateBuffer(p);
    ImageProperties ip{}; ip.extent = {4, 4, 1}; ip.usage = ImageUsageFlags::TransferDst;
    auto& image = device.CreateImage(ip);
    commands.Begin();
    PipelineBarrierInfo barrier{}; BufferMemoryBarrier b{}; b.buffer = &buffer;
    barrier.bufferBarriers = {b}; commands.PipelineBarrier(barrier);
    barrier.bufferBarriers[0].offset = 64;
    RejectMemory<std::out_of_range>([&] { commands.PipelineBarrier(barrier); }, "Invalid buffer barrier range accepted.");
    barrier.bufferBarriers.clear(); ImageMemoryBarrier i{}; i.image = &image; i.newLayout = ImageLayout::TransferDestinationOptimal;
    barrier.imageBarriers = {i}; commands.PipelineBarrier(barrier);
    barrier.imageBarriers[0].newLayout = ImageLayout::Undefined;
    RejectMemory<std::invalid_argument>([&] { commands.PipelineBarrier(barrier); }, "Undefined destination layout accepted.");
    barrier.imageBarriers[0] = i; barrier.imageBarriers[0].subresource.levelCount = 2;
    RejectMemory<std::out_of_range>([&] { commands.PipelineBarrier(barrier); }, "Image barrier mip overrun accepted.");
    barrier.imageBarriers[0] = i; barrier.imageBarriers[0].sourceQueueFamily = 0;
    RejectMemory<std::invalid_argument>([&] { commands.PipelineBarrier(barrier); }, "One-sided queue ownership transfer accepted.");
    commands.End();
}

void RunMemoryTests()
{
    MappingAndCacheRangesAreChecked();
    ResourcePropertiesAndMipsAreChecked();
    CopyCommandsRejectInvalidResourcesAndFootprints();
    BarriersCheckStatesRangesAndLayouts();
}
