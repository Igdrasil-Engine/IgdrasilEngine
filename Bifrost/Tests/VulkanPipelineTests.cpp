#include "../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "../Bifrost/Core/Shaders/Shader.h"
#include "../Bifrost/Core/Pipelines/ComputePipeline.h"
#include "../Bifrost/Core/Pipelines/GraphicsPipeline.h"
#include "../Bifrost/Core/Descriptors/DescriptorPool.h"
#include "../Bifrost/Core/Descriptors/DescriptorSetLayout.h"
#include "../Bifrost/Core/Commands/CommandPool.h"
#include "../Bifrost/Core/Buffers/Buffer.h"
#include "../Bifrost/Core/Images/Image.h"
#include "../Bifrost/Core/Images/ImageView.h"
#include "../Bifrost/Core/Synchronization/Fence.h"
#include <fstream>
#include <filesystem>
#include <cstring>
#include <iostream>
using namespace bifrost;
void Check(bool condition, const char* message);
namespace
{
    ShaderProperties Load(const char* name)
    {
        char path[32768]; const auto length = GetModuleFileNameA(nullptr, path, sizeof(path));
        Check(length > 0 && length < sizeof(path), "Could not resolve test executable path.");
        std::ifstream file(std::filesystem::path(path).parent_path() / name, std::ios::binary | std::ios::ate);
        Check(bool(file), "Compiled test shader is missing.");
        const auto lengthBytes = file.tellg(); Check(lengthBytes > 0, "Empty test shader.");
        ShaderProperties p{}; p.codeFormat = "spirv"; p.code.resize(static_cast<size_t>(lengthBytes));
        file.seekg(0); file.read(reinterpret_cast<char*>(p.code.data()), p.code.size()); Check(bool(file), "Shader read failed."); return p;
    }
    std::vector<uint8_t> Bytes(uint32_t value)
    { std::vector<uint8_t> bytes(4); std::memcpy(bytes.data(), &value, 4); return bytes; }
    void Upload(Buffer& buffer, const void* data, size_t size)
    {
        auto* mapped = buffer.getMemory().Map(); std::memcpy(mapped, data, size); buffer.getMemory().Flush(0, size); buffer.getMemory().Unmap();
    }
}
void RunVulkanPipelineTests(LogicalDevice& device, Queue& queue)
{
    CommandPoolProperties cp{}; cp.familyIndex = queue.getFamilyIndex(); auto& pool = device.CreateCommandPool(cp);
    auto& c = pool.Allocate(); auto& fence = device.CreateFence();
    BufferProperties host{}; host.size = 8192; host.usage = BufferUsage::Storage; host.requiredMemory = MemoryProperty::HostVisible;
    host.preferredMemory = MemoryProperty::HostCoherent; auto& output = device.CreateBuffer(host);
    DescriptorSetLayoutProperties dp{}; dp.bindings = {{0, DescriptorType::StorageBufferDynamic, 1, ShaderStageFlags::Compute}};
    auto& descriptors = device.CreateDescriptorSetLayout(dp); PipelineLayoutProperties lp{}; lp.setLayouts = {&descriptors};
    lp.pushConstants = {{ShaderStageFlags::Compute, 0, 4}}; auto& layout = device.CreatePipelineLayout(lp);
    auto& shader = device.CreateShader(Load("pipeline.comp.spv"));
    ComputePipelineProperties compute{}; compute.layout = &layout; compute.stage.shader = &shader; compute.stage.specialization = {{0, Bytes(7)}};
    auto& pipeline = device.CreateComputePipeline(compute); device.DestroyResource(shader);
    DescriptorPoolProperties dpp{}; dpp.sizes = {{DescriptorType::StorageBufferDynamic, 1}};
    auto& descriptorPool = device.CreateDescriptorPool(dpp); auto& set = descriptorPool.Allocate(descriptors);
    DescriptorWrite write{}; write.buffers = {{&output, 0, 256}}; set.Update({write});
    c.Begin(); c.BindPipeline(pipeline); c.BindDescriptorSets(PipelineBindPoint::Compute, layout, 0, {&set}, {4096});
    c.PushConstants(layout, ShaderStageFlags::Compute, 0, Bytes(3)); c.Dispatch(64);
    PipelineBarrierInfo cpu{}; cpu.sourceStages = PipelineStage::ComputeShader; cpu.destinationStages = PipelineStage::Host;
    BufferMemoryBarrier out{}; out.buffer = &output; out.sourceAccess = AccessFlags::ShaderWrite; out.destinationAccess = AccessFlags::HostRead;
    cpu.bufferBarriers = {out}; c.PipelineBarrier(cpu); c.End(); QueueSubmitInfo submit{}; submit.commandBuffers = {&c}; queue.Submit(submit, &fence);
    Check(fence.Wait(10'000'000'000ull), "Compute pipeline fence timed out.");
    auto* result = static_cast<uint8_t*>(output.getMemory().Map()); output.getMemory().Invalidate(4096, 256);
    for (uint32_t i = 0; i < 64; ++i) { uint32_t value; std::memcpy(&value, result + 4096 + i * 4, 4); Check(value == i * 7 + 3, "Compute shader result mismatch."); }
    output.getMemory().Unmap(); c.Reset(); fence.Reset();

    auto& vs = device.CreateShader(Load("pipeline.vert.spv")); auto& fs = device.CreateShader(Load("pipeline.frag.spv"));
    DescriptorSetLayoutProperties uniformLayout{}; uniformLayout.bindings = {{0, DescriptorType::UniformBuffer, 1, ShaderStageFlags::Fragment}};
    auto& graphicsDescriptors = device.CreateDescriptorSetLayout(uniformLayout); PipelineLayoutProperties glp{}; glp.setLayouts = {&graphicsDescriptors};
    auto& graphicsLayout = device.CreatePipelineLayout(glp);
    GraphicsPipelineProperties gp{}; gp.layout = &graphicsLayout; gp.stages = {{&vs, ShaderStageFlags::Vertex}, {&fs, ShaderStageFlags::Fragment}};
    gp.state.colorFormats = {Format::R8G8B8A8Unorm}; gp.state.vertexBindings = {{0, 8, VertexInputRate::Vertex}};
    gp.state.vertexAttributes = {{0, 0, Format::R32G32Sfloat, 0}}; auto& graphics = device.CreateGraphicsPipeline(gp);
    device.DestroyResource(vs); device.DestroyResource(fs);
    host.size = 24; host.usage = BufferUsage::Vertex; auto& vertices = device.CreateBuffer(host);
    const float positions[] = {-1,-1, 3,-1, -1,3}; Upload(vertices, positions, sizeof(positions));
    host.size = 6; host.usage = BufferUsage::Index; auto& indices = device.CreateBuffer(host);
    const uint16_t indexData[] = {0,1,2}; Upload(indices, indexData, sizeof(indexData));
    host.size = 16; host.usage = BufferUsage::Uniform; auto& uniform = device.CreateBuffer(host);
    const float tint[] = {0,1,0,1}; Upload(uniform, tint, sizeof(tint));
    host.size = 256; host.usage = BufferUsage::TransferDestination; auto& readback = device.CreateBuffer(host);
    DescriptorPoolProperties graphicsPoolProperties{}; graphicsPoolProperties.sizes = {{DescriptorType::UniformBuffer, 1}};
    auto& graphicsPool = device.CreateDescriptorPool(graphicsPoolProperties); auto& graphicsSet = graphicsPool.Allocate(graphicsDescriptors);
    write.buffers = {{&uniform, 0, 16}}; graphicsSet.Update({write});
    ImageProperties imageProperties{}; imageProperties.extent = {8,8,1}; imageProperties.usage = ImageUsageFlags::ColorAttachment | ImageUsageFlags::TransferSrc;
    auto& image = device.CreateImage(imageProperties); ImageViewProperties vp{}; vp.image = &image; auto& view = device.CreateImageView(vp);
    c.Begin(); PipelineBarrierInfo hostReady{}; hostReady.sourceStages = PipelineStage::Host;
    hostReady.destinationStages = PipelineStage::VertexInput | PipelineStage::FragmentShader;
    hostReady.memoryBarriers = {{AccessFlags::HostWrite, AccessFlags::VertexAttributeRead | AccessFlags::IndexRead | AccessFlags::UniformRead}}; c.PipelineBarrier(hostReady);
    ImageMemoryBarrier transition{}; transition.image = &image; transition.newLayout = ImageLayout::ColorAttachmentOptimal; transition.destinationAccess = AccessFlags::ColorAttachmentWrite;
    PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::TopOfPipe; begin.destinationStages = PipelineStage::ColorAttachmentOutput; begin.imageBarriers = {transition}; c.PipelineBarrier(begin);
    RenderingAttachment attachment{}; attachment.view = &view; RenderingInfo render{}; render.area = {0,0,8,8}; render.colors = {attachment};
    c.BeginRendering(render); c.BindPipeline(graphics); c.SetViewport({0,0,8,8,0,1}); c.SetScissor({0,0,8,8});
    c.BindVertexBuffers(0, {&vertices}, {0}); c.BindIndexBuffer(indices, 0, IndexType::Uint16);
    c.BindDescriptorSets(PipelineBindPoint::Graphics, graphicsLayout, 0, {&graphicsSet}); c.DrawIndexed(3); c.EndRendering();
    transition.oldLayout = ImageLayout::ColorAttachmentOptimal; transition.newLayout = ImageLayout::TransferSourceOptimal;
    transition.sourceAccess = AccessFlags::ColorAttachmentWrite; transition.destinationAccess = AccessFlags::TransferRead;
    PipelineBarrierInfo transfer{}; transfer.sourceStages = PipelineStage::ColorAttachmentOutput; transfer.destinationStages = PipelineStage::Transfer; transfer.imageBarriers = {transition}; c.PipelineBarrier(transfer);
    BufferImageCopyRegion copy{}; copy.imageExtent = {8,8,1}; c.CopyImageToBuffer(image, ImageLayout::TransferSourceOptimal, readback, {copy});
    out.buffer = &readback; out.sourceAccess = AccessFlags::TransferWrite; cpu.sourceStages = PipelineStage::Transfer; cpu.bufferBarriers = {out}; c.PipelineBarrier(cpu); c.End();
    queue.Submit(submit, &fence); Check(fence.Wait(10'000'000'000ull), "Graphics pipeline fence timed out.");
    auto* pixels = static_cast<uint8_t*>(readback.getMemory().Map()); readback.getMemory().Invalidate(0, 256);
    for (uint32_t i = 0; i < 64; ++i) Check(pixels[i*4] == 0 && pixels[i*4+1] == 255 && pixels[i*4+2] == 0 && pixels[i*4+3] == 255, "Graphics shader pixel mismatch.");
    readback.getMemory().Unmap(); c.Reset();
    // The test device owns the remaining objects and checks cascading destruction on release.
    device.DestroyResource(pool); device.DestroyResource(fence);
    std::cout << "Vulkan compute dispatch (64 results) and graphics indexed draw (64 pixels) passed.\n";
}
