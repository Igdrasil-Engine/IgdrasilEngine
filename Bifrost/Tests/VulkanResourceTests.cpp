#include "../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "../Bifrost/Core/Buffers/Buffer.h"
#include "../Bifrost/Core/Images/Image.h"
#include "../Bifrost/Core/Commands/CommandPool.h"
#include "../Bifrost/Core/Synchronization/Fence.h"
#include <array>
#include <cstring>
#include <iostream>

using namespace bifrost;
void Check(bool condition, const char* message);

void RunVulkanResourceTests(LogicalDevice& device, Queue& queue)
{
    constexpr uint64_t size = 320;
    BufferProperties host{};
    host.size = size; host.usage = BufferUsage::TransferSource;
    host.requiredMemory = MemoryProperty::HostVisible; host.preferredMemory = MemoryProperty::HostCoherent;
    auto& upload = device.CreateBuffer(host);
    host.usage = BufferUsage::TransferDestination;
    auto& readback = device.CreateBuffer(host);
    BufferProperties local{};
    local.size = size; local.usage = BufferUsage::TransferSource | BufferUsage::TransferDestination;
    auto& intermediate = device.CreateBuffer(local);
    ImageProperties image{};
    image.extent = {8, 8, 1}; image.mipLevels = 2; image.arrayLayers = 2;
    image.usage = ImageUsageFlags::TransferSrc | ImageUsageFlags::TransferDst;
    auto& first = device.CreateImage(image); auto& second = device.CreateImage(image);
    Check(upload.getMemoryRequirements().size >= size, "Buffer allocation is smaller than the resource.");
    std::array<uint8_t, size> expected{};
    for (size_t i = 0; i < expected.size(); ++i) expected[i] = static_cast<uint8_t>((i * 37 + 11) % 251);
    auto* mapping = upload.getMemory().Map();
    std::memcpy(mapping, expected.data(), expected.size());
    upload.getMemory().Flush(0, size);
    upload.getMemory().Unmap();

    CommandPoolProperties poolProperties{}; poolProperties.familyIndex = queue.getFamilyIndex();
    auto& pool = device.CreateCommandPool(poolProperties);
    auto& commands = pool.Allocate();
    auto& fence = device.CreateFence();
    commands.Begin();
    PipelineBarrierInfo hostReady{};
    hostReady.sourceStages = PipelineStage::Host; hostReady.destinationStages = PipelineStage::Transfer;
    hostReady.memoryBarriers = {{AccessFlags::HostWrite, AccessFlags::TransferRead}};
    commands.PipelineBarrier(hostReady);
    commands.CopyBuffer(upload, intermediate, {{0, 0, size}});
    PipelineBarrierInfo bufferReady{};
    bufferReady.sourceStages = PipelineStage::Transfer; bufferReady.destinationStages = PipelineStage::Transfer;
    BufferMemoryBarrier bufferBarrier{};
    bufferBarrier.buffer = &intermediate; bufferBarrier.sourceAccess = AccessFlags::TransferWrite;
    bufferBarrier.destinationAccess = AccessFlags::TransferRead;
    bufferReady.bufferBarriers = {bufferBarrier}; commands.PipelineBarrier(bufferReady);

    ImageMemoryBarrier transition{};
    transition.newLayout = ImageLayout::TransferDestinationOptimal;
    transition.destinationAccess = AccessFlags::TransferWrite;
    transition.subresource.levelCount = 2; transition.subresource.layerCount = 2;
    PipelineBarrierInfo imageReady{};
    imageReady.sourceStages = PipelineStage::TopOfPipe; imageReady.destinationStages = PipelineStage::Transfer;
    transition.image = &first; imageReady.imageBarriers.push_back(transition);
    transition.image = &second; imageReady.imageBarriers.push_back(transition);
    commands.PipelineBarrier(imageReady);
    BufferImageCopyRegion base{}; base.imageExtent = {8, 8, 1};
    BufferImageCopyRegion mip{};
    mip.bufferOffset = 256; mip.imageExtent = {4, 4, 1}; mip.imageSubresource.mipLevel = 1; mip.imageSubresource.baseArrayLayer = 1;
    commands.CopyBufferToImage(intermediate, first, ImageLayout::TransferDestinationOptimal, {base, mip});

    PipelineBarrierInfo transfer{}; transfer.sourceStages = PipelineStage::Transfer; transfer.destinationStages = PipelineStage::Transfer;
    transition.image = &first; transition.oldLayout = ImageLayout::TransferDestinationOptimal; transition.newLayout = ImageLayout::TransferSourceOptimal;
    transition.sourceAccess = AccessFlags::TransferWrite; transition.destinationAccess = AccessFlags::TransferRead;
    transfer.imageBarriers = {transition}; commands.PipelineBarrier(transfer);
    ImageCopyRegion baseImage{}; baseImage.extent = {8, 8, 1};
    ImageCopyRegion mipImage{}; mipImage.extent = {4, 4, 1};
    mipImage.sourceSubresource.mipLevel = mipImage.destinationSubresource.mipLevel = 1;
    mipImage.sourceSubresource.baseArrayLayer = mipImage.destinationSubresource.baseArrayLayer = 1;
    commands.CopyImage(first, ImageLayout::TransferSourceOptimal, second, ImageLayout::TransferDestinationOptimal, {baseImage, mipImage});
    transition.image = &second; transfer.imageBarriers = {transition}; commands.PipelineBarrier(transfer);
    commands.CopyImageToBuffer(second, ImageLayout::TransferSourceOptimal, readback, {base, mip});

    PipelineBarrierInfo cpuReady{}; cpuReady.sourceStages = PipelineStage::Transfer; cpuReady.destinationStages = PipelineStage::Host;
    bufferBarrier.buffer = &readback; bufferBarrier.sourceAccess = AccessFlags::TransferWrite; bufferBarrier.destinationAccess = AccessFlags::HostRead;
    cpuReady.bufferBarriers = {bufferBarrier}; commands.PipelineBarrier(cpuReady);
    commands.End();
    QueueSubmitInfo submit{}; submit.commandBuffers = {&commands}; queue.Submit(submit, &fence);
    Check(fence.Wait(10'000'000'000ull), "Memory transfer fence timed out.");
    auto* result = readback.getMemory().Map();
    readback.getMemory().Invalidate(0, size);
    Check(std::memcmp(result, expected.data(), expected.size()) == 0, "GPU buffer/image round-trip corrupted data.");
    readback.getMemory().Unmap();
    device.DestroyResource(pool);
    device.DestroyResource(first); device.DestroyResource(second);
    device.DestroyResource(intermediate); device.DestroyResource(upload); device.DestroyResource(readback); device.DestroyResource(fence);
    std::cout << "Vulkan buffer/image memory round-trip passed (320 bytes, two mip/layer regions).\n";
}
