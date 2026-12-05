#include "../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "../Bifrost/Core/Images/Image.h"
#include "../Bifrost/Core/Images/ImageView.h"
#include "../Bifrost/Core/Buffers/Buffer.h"
#include "../Bifrost/Core/Buffers/BufferView.h"
#include "../Bifrost/Core/Samplers/Sampler.h"
#include "../Bifrost/Core/Descriptors/DescriptorSetLayout.h"
#include "../Bifrost/Core/Descriptors/DescriptorPool.h"
#include "../Bifrost/Core/Commands/CommandPool.h"
#include "../Bifrost/Core/Synchronization/Fence.h"
#include <array>
#include <iostream>

using namespace bifrost;
void Check(bool condition, const char* message);

void RunVulkanDescriptorTests(LogicalDevice& device, Queue& queue)
{
    BufferProperties bp{}; bp.size = 4096; bp.usage = BufferUsage::Uniform | BufferUsage::Storage;
    auto& buffer = device.CreateBuffer(bp);
    bp.usage = BufferUsage::UniformTexel | BufferUsage::StorageTexel;
    auto& texels = device.CreateBuffer(bp);
    BufferViewProperties bvp{}; bvp.buffer = &texels; bvp.format = Format::R32Sfloat;
    auto& texelView = device.CreateBufferView(bvp);
    ImageProperties ip{}; ip.extent = {4, 4, 1}; ip.arrayLayers = 2;
    ip.usage = ImageUsageFlags::Sampled | ImageUsageFlags::Storage | ImageUsageFlags::InputAttachment;
    auto& image = device.CreateImage(ip);
    ImageViewProperties vp{}; vp.image = &image;
    auto& view = device.CreateImageView(vp);
    vp.type = ImageViewType::Image2DArray; vp.subresource.layerCount = 2;
    auto& arrayView = device.CreateImageView(vp);
    auto& sampler = device.CreateSampler();
    SamplerProperties unnormalized{}; unnormalized.unnormalizedCoordinates = true;
    unnormalized.mipmapFilter = Filter::Nearest; unnormalized.maxLod = 0;
    unnormalized.addressU = unnormalized.addressV = SamplerAddressMode::ClampToEdge;
    auto& pixelSampler = device.CreateSampler(unnormalized);

    CommandPoolProperties cp{}; cp.familyIndex = queue.getFamilyIndex();
    auto& commandsPool = device.CreateCommandPool(cp); auto& commands = commandsPool.Allocate(); auto& fence = device.CreateFence();
    commands.Begin();
    ImageMemoryBarrier transition{}; transition.image = &image; transition.subresource.layerCount = 2;
    transition.newLayout = ImageLayout::General; transition.destinationAccess = AccessFlags::ShaderRead | AccessFlags::ShaderWrite;
    PipelineBarrierInfo barrier{}; barrier.sourceStages = PipelineStage::TopOfPipe;
    barrier.destinationStages = PipelineStage::FragmentShader | PipelineStage::ComputeShader; barrier.imageBarriers = {transition};
    commands.PipelineBarrier(barrier); commands.End();
    QueueSubmitInfo submit{}; submit.commandBuffers = {&commands}; queue.Submit(submit, &fence);
    Check(fence.Wait(10'000'000'000ull), "Descriptor image transition timed out.");

    const std::array<DescriptorType, 11> types = {DescriptorType::Sampler, DescriptorType::CombinedImageSampler,
        DescriptorType::SampledImage, DescriptorType::StorageImage, DescriptorType::UniformTexelBuffer,
        DescriptorType::StorageTexelBuffer, DescriptorType::UniformBuffer, DescriptorType::StorageBuffer,
        DescriptorType::UniformBufferDynamic, DescriptorType::StorageBufferDynamic, DescriptorType::InputAttachment};
    DescriptorSetLayoutProperties lp{}; DescriptorPoolProperties pp{}; pp.maxSets = 2;
    for (uint32_t i = 0; i < types.size(); ++i)
    {
        const uint32_t count = types[i] == DescriptorType::CombinedImageSampler || types[i] == DescriptorType::UniformBuffer ? 2 : 1;
        lp.bindings.push_back({i, types[i], count, types[i] == DescriptorType::InputAttachment ? ShaderStageFlags::Fragment : ShaderStageFlags::Compute});
        pp.sizes.push_back({types[i], count * 2});
    }
    auto& layout = device.CreateDescriptorSetLayout(lp); auto& pool = device.CreateDescriptorPool(pp);
    auto& first = pool.Allocate(layout); auto& second = pool.Allocate(layout);
    std::vector<DescriptorWrite> writes;
    for (uint32_t i = 0; i < types.size(); ++i)
    {
        DescriptorWrite write{}; write.binding = i;
        switch (types[i])
        {
        case DescriptorType::Sampler: write.images = {{&sampler, nullptr, ImageLayout::Undefined}}; break;
        case DescriptorType::CombinedImageSampler: write.images = {{&sampler, &view, ImageLayout::General}, {&sampler, &view, ImageLayout::General}}; break;
        case DescriptorType::SampledImage: write.images = {{nullptr, &arrayView, ImageLayout::General}}; break;
        case DescriptorType::StorageImage: case DescriptorType::InputAttachment: write.images = {{nullptr, &view, ImageLayout::General}}; break;
        case DescriptorType::UniformTexelBuffer: case DescriptorType::StorageTexelBuffer: write.texelBuffers = {&texelView}; break;
        case DescriptorType::UniformBuffer: write.buffers = {{&buffer, 0, 64}, {&buffer, 0, 64}}; break;
        default: write.buffers = {{&buffer, 0, 64}}; break;
        }
        writes.push_back(std::move(write));
    }
    first.Update(writes); second.Update(writes);
    auto partial = writes[1]; partial.arrayElement = 1; partial.images.resize(1); first.Update({partial});
    pool.Free(first); auto& replacement = pool.Allocate(layout); replacement.Update(writes);
    pool.Reset(); auto& resetSet = pool.Allocate(layout); resetSet.Update(writes);
    device.DestroyResource(layout);
    Check(resetSet.getIsReleased() && resetSet.getLayout() == nullptr, "Destroying layout did not release its descriptor set.");
    pool.Reset();
    device.DestroyResource(pool);

    ip = {}; ip.extent = {4, 4, 1}; ip.arrayLayers = 6; ip.cubeCompatible = true; ip.usage = ImageUsageFlags::Sampled;
    auto& cube = device.CreateImage(ip); vp = {}; vp.image = &cube; vp.type = ImageViewType::Cube; vp.subresource.layerCount = 6;
    auto& cubeView = device.CreateImageView(vp); device.DestroyResource(cube);
    Check(cubeView.getIsReleased(), "Cube image was destroyed before its view."); device.DestroyResource(cubeView);
    device.DestroyResource(image);
    Check(view.getIsReleased() && arrayView.getIsReleased(), "Image views survived parent destruction.");
    device.DestroyResource(view); device.DestroyResource(arrayView);
    device.DestroyResource(texels); Check(texelView.getIsReleased(), "Buffer view survived parent destruction.");
    device.DestroyResource(texelView); device.DestroyResource(buffer);
    device.DestroyResource(sampler); device.DestroyResource(pixelSampler);
    device.DestroyResource(commandsPool); device.DestroyResource(fence);
    std::cout << "Vulkan views/samplers and all 11 descriptor types passed create/update/free/reset tests.\n";
}
