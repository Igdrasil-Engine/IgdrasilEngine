#define NOMINMAX
#include "CubeResources.h"
#include "CubeVertex.h"
#include "CubeMatrices.h"
#include "../Common/ShaderFile.h"
#include "../../Bifrost/Core/Buffers/Buffer.h"
#include "../../Bifrost/Core/Images/Image.h"
#include "../../Bifrost/Core/Images/ImageView.h"
#include "../../Bifrost/Core/Samplers/Sampler.h"
#include "../../Bifrost/Core/Shaders/Shader.h"
#include "../../Bifrost/Core/Descriptors/DescriptorPool.h"
#include "../../Bifrost/Core/Descriptors/DescriptorSetLayout.h"
#include "../../Bifrost/Core/Pipelines/GraphicsPipeline.h"
#include "../../Bifrost/Core/Pipelines/PipelineLayout.h"
#include "../../Bifrost/Core/Commands/CommandPool.h"
#include "../../Bifrost/Core/Synchronization/Fence.h"
#include "../../Bifrost/Utils/BifrostLogging.h"
#include <algorithm>
#include <cstddef>
#include <cstring>
using namespace bifrost;
namespace cube
{
    namespace
    {
        const CubeVertex Vertices[] = {
            {{-1,-1, 1},{0,1},{ 0, 0, 1}}, {{ 1,-1, 1},{1,1},{ 0, 0, 1}}, {{ 1, 1, 1},{1,0},{ 0, 0, 1}}, {{-1, 1, 1},{0,0},{ 0, 0, 1}},
            {{ 1,-1,-1},{0,1},{ 0, 0,-1}}, {{-1,-1,-1},{1,1},{ 0, 0,-1}}, {{-1, 1,-1},{1,0},{ 0, 0,-1}}, {{ 1, 1,-1},{0,0},{ 0, 0,-1}},
            {{ 1,-1, 1},{0,1},{ 1, 0, 0}}, {{ 1,-1,-1},{1,1},{ 1, 0, 0}}, {{ 1, 1,-1},{1,0},{ 1, 0, 0}}, {{ 1, 1, 1},{0,0},{ 1, 0, 0}},
            {{-1,-1,-1},{0,1},{-1, 0, 0}}, {{-1,-1, 1},{1,1},{-1, 0, 0}}, {{-1, 1, 1},{1,0},{-1, 0, 0}}, {{-1, 1,-1},{0,0},{-1, 0, 0}},
            {{-1, 1, 1},{0,1},{ 0, 1, 0}}, {{ 1, 1, 1},{1,1},{ 0, 1, 0}}, {{ 1, 1,-1},{1,0},{ 0, 1, 0}}, {{-1, 1,-1},{0,0},{ 0, 1, 0}},
            {{-1,-1,-1},{0,1},{ 0,-1, 0}}, {{ 1,-1,-1},{1,1},{ 0,-1, 0}}, {{ 1,-1, 1},{1,0},{ 0,-1, 0}}, {{-1,-1, 1},{0,0},{ 0,-1, 0}}
        };
        const uint16_t Indices[] = {0,1,2,2,3,0, 4,5,6,6,7,4, 8,9,10,10,11,8, 12,13,14,14,15,12, 16,17,18,18,19,16, 20,21,22,22,23,20};
        constexpr uint32_t TextureSize = 64;
        void Write(Buffer& buffer, const void* data, size_t size)
        {
            auto& memory = buffer.getMemory();
            std::memcpy(memory.Map(), data, size);
            memory.Flush(0, size);
            memory.Unmap();
        }
    }

    CubeResources::CubeResources(LogicalDevice& device) : _device(device)
    {
        BufferProperties buffer{};
        buffer.size = sizeof(Vertices); buffer.usage = BufferUsage::Vertex | BufferUsage::TransferDestination;
        _vertices = &Own(device.CreateBuffer(buffer));
        buffer.size = sizeof(Indices); buffer.usage = BufferUsage::Index | BufferUsage::TransferDestination;
        _indices = &Own(device.CreateBuffer(buffer));
        ImageProperties texture{}; texture.extent = {TextureSize, TextureSize, 1};
        texture.format = Format::R8G8B8A8Srgb;
        texture.usage = ImageUsageFlags::TransferDst | ImageUsageFlags::Sampled;
        _texture = &Own(device.CreateImage(texture));
        UploadGeometryAndTexture();
        ImageViewProperties view{}; view.image = _texture;
        auto& textureView = Own(device.CreateImageView(view));
        SamplerProperties sampling{}; sampling.maxLod = 0;
        auto& sampler = Own(device.CreateSampler(sampling));
        buffer.size = sizeof(CubeMatrices); buffer.usage = BufferUsage::Uniform;
        buffer.requiredMemory = MemoryProperty::HostVisible; buffer.preferredMemory = MemoryProperty::HostCoherent;
        for (auto& frame : _frames) frame.uniform = &Own(device.CreateBuffer(buffer));
        DescriptorSetLayoutProperties bindings{};
        bindings.bindings = {{0, DescriptorType::UniformBuffer, 1, ShaderStageFlags::Vertex},
            {1, DescriptorType::CombinedImageSampler, 1, ShaderStageFlags::Fragment}};
        auto& descriptors = Own(device.CreateDescriptorSetLayout(bindings));
        DescriptorPoolProperties pool{}; pool.maxSets = FramesInFlight;
        pool.sizes = {{DescriptorType::UniformBuffer, FramesInFlight}, {DescriptorType::CombinedImageSampler, FramesInFlight}};
        auto& descriptorPool = Own(device.CreateDescriptorPool(pool));
        for (auto& frame : _frames)
        {
            frame.descriptors = &descriptorPool.Allocate(descriptors);
            DescriptorWrite uniform{}; uniform.binding = 0; uniform.buffers = {{frame.uniform, 0, sizeof(CubeMatrices)}};
            DescriptorWrite image{}; image.binding = 1; image.images = {{&sampler, &textureView, ImageLayout::ShaderReadOnlyOptimal}};
            frame.descriptors->Update({uniform, image});
        }
        PipelineLayoutProperties layout{}; layout.setLayouts = {&descriptors};
        _layout = &Own(device.CreatePipelineLayout(layout));
        _vertex = &Own(device.CreateShader(examples::LoadShader("cube.vert.spv")));
        _fragment = &Own(device.CreateShader(examples::LoadShader("cube.frag.spv")));
    }

    void CubeResources::UploadGeometryAndTexture()
    {
        constexpr auto vertexBytes = sizeof(Vertices), indexBytes = sizeof(Indices);
        std::vector<uint8_t> bytes(vertexBytes + indexBytes + TextureSize * TextureSize * 4);
        std::memcpy(bytes.data(), Vertices, vertexBytes);
        std::memcpy(bytes.data() + vertexBytes, Indices, indexBytes);
        for (uint32_t y = 0; y < TextureSize; ++y)
            for (uint32_t x = 0; x < TextureSize; ++x)
            {
                const auto offset = vertexBytes + indexBytes + (y * TextureSize + x) * 4;
                const bool light = ((x / 8) + (y / 8)) % 2 == 0;
                bytes[offset] = light ? 235 : 28;
                bytes[offset + 1] = light ? 220 : 105;
                bytes[offset + 2] = light ? 180 : 185;
                bytes[offset + 3] = 255;
            }
        BufferProperties properties{}; properties.size = bytes.size(); properties.usage = BufferUsage::TransferSource;
        properties.requiredMemory = MemoryProperty::HostVisible; properties.preferredMemory = MemoryProperty::HostCoherent;
        auto& staging = _device.CreateBuffer(properties); Write(staging, bytes.data(), bytes.size());
        CommandPoolProperties poolProperties{};
        poolProperties.familyIndex = _device.getQueues().front()->getFamilyIndex(); // Bootstrap creates the graphics queue first.
        auto& pool = _device.CreateCommandPool(poolProperties);
        auto& command = pool.Allocate(); auto& fence = _device.CreateFence();
        command.Begin();
        PipelineBarrierInfo host{}; host.sourceStages = PipelineStage::Host; host.destinationStages = PipelineStage::Transfer;
        host.memoryBarriers = {{AccessFlags::HostWrite, AccessFlags::TransferRead}}; command.PipelineBarrier(host);
        command.CopyBuffer(staging, *_vertices, {{0, 0, vertexBytes}});
        command.CopyBuffer(staging, *_indices, {{vertexBytes, 0, indexBytes}});
        ImageMemoryBarrier image{}; image.image = _texture; image.newLayout = ImageLayout::TransferDestinationOptimal;
        image.destinationAccess = AccessFlags::TransferWrite;
        PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::TopOfPipe; begin.destinationStages = PipelineStage::Transfer;
        begin.imageBarriers = {image}; command.PipelineBarrier(begin);
        BufferImageCopyRegion region{}; region.bufferOffset = vertexBytes + indexBytes; region.imageExtent = {TextureSize, TextureSize, 1};
        command.CopyBufferToImage(staging, *_texture, ImageLayout::TransferDestinationOptimal, {region});
        image.oldLayout = ImageLayout::TransferDestinationOptimal; image.newLayout = ImageLayout::ShaderReadOnlyOptimal;
        image.sourceAccess = AccessFlags::TransferWrite; image.destinationAccess = AccessFlags::ShaderRead;
        PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer;
        ready.destinationStages = PipelineStage::VertexInput | PipelineStage::FragmentShader;
        ready.memoryBarriers = {{AccessFlags::TransferWrite, AccessFlags::VertexAttributeRead | AccessFlags::IndexRead}};
        ready.imageBarriers = {image}; command.PipelineBarrier(ready); command.End();
        QueueSubmitInfo submit{}; submit.commandBuffers = {&command};
        _device.getQueues().front()->Submit(submit, &fence);
        if (!fence.Wait(10'000'000'000ull)) throw std::runtime_error("Cube upload timed out.");
        _device.DestroyResource(pool); _device.DestroyResource(fence); _device.DestroyResource(staging);
    }

    void CubeResources::ClearDepth()
    {
        for (auto& frame : _frames)
        {
            if (frame.depthView) _device.DestroyResource(*frame.depthView);
            frame.depthView = nullptr;
            if (frame.depth) _device.DestroyResource(*frame.depth);
            frame.depth = nullptr; frame.depthInitialized = false;
        }
    }

    void CubeResources::PrepareTargets(const FrameContext& frame)
    {
        if (_generation == frame.generation && _width == frame.width && _height == frame.height && _format == frame.format) return;
        _device.WaitIdle();
        ClearDepth();
        for (auto& slot : _frames)
        {
            ImageProperties image{}; image.format = Format::D32Sfloat; image.extent = {frame.width, frame.height, 1};
            image.usage = ImageUsageFlags::DepthStencilAttachment; slot.depth = &_device.CreateImage(image);
            ImageViewProperties view{}; view.image = slot.depth; view.subresource.aspects = ImageAspect::Depth;
            slot.depthView = &_device.CreateImageView(view);
        }
        if (!_pipeline || _format != frame.format)
        {
            if (_pipeline)
            {
                _owned.erase(std::find(_owned.begin(), _owned.end(), _pipeline));
                _device.DestroyResource(*_pipeline); _pipeline = nullptr;
            }
            GraphicsPipelineProperties properties{}; properties.layout = _layout;
            properties.stages = {{_vertex, ShaderStageFlags::Vertex}, {_fragment, ShaderStageFlags::Fragment}};
            properties.state.colorFormats = {frame.format}; properties.state.depthFormat = Format::D32Sfloat;
            properties.state.depthTest = properties.state.depthWrite = true;
            properties.state.vertexBindings = {{0, sizeof(CubeVertex), VertexInputRate::Vertex}};
            properties.state.vertexAttributes = {{0, 0, Format::R32G32B32Sfloat, offsetof(CubeVertex, position)},
                {1, 0, Format::R32G32Sfloat, offsetof(CubeVertex, uv)}, {2, 0, Format::R32G32B32Sfloat, offsetof(CubeVertex, normal)}};
            _pipeline = &Own(_device.CreateGraphicsPipeline(properties));
        }
        _generation = frame.generation; _width = frame.width; _height = frame.height; _format = frame.format;
    }

    void CubeResources::Record(const FrameContext& frame, float seconds)
    {
        PrepareTargets(frame);
        auto& slot = _frames.at(frame.slot);
        const auto matrices = CubeMatrices::ForFrame(seconds, float(frame.width) / float(frame.height));
        Write(*slot.uniform, &matrices, sizeof(matrices));
        PipelineBarrierInfo host{}; host.sourceStages = PipelineStage::Host; host.destinationStages = PipelineStage::VertexShader;
        BufferMemoryBarrier uniform{}; uniform.buffer = slot.uniform; uniform.size = sizeof(matrices);
        uniform.sourceAccess = AccessFlags::HostWrite; uniform.destinationAccess = AccessFlags::UniformRead;
        host.bufferBarriers = {uniform}; frame.commands->PipelineBarrier(host);
        ImageMemoryBarrier color{}; color.image = frame.image; color.oldLayout = frame.previousLayout;
        color.newLayout = ImageLayout::ColorAttachmentOptimal; color.destinationAccess = AccessFlags::ColorAttachmentWrite;
        ImageMemoryBarrier depth{}; depth.image = slot.depth; depth.subresource.aspects = ImageAspect::Depth;
        depth.oldLayout = slot.depthInitialized ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::Undefined;
        depth.sourceAccess = slot.depthInitialized ? AccessFlags::DepthStencilAttachmentWrite : AccessFlags::None;
        depth.newLayout = ImageLayout::DepthStencilAttachmentOptimal;
        depth.destinationAccess = AccessFlags::DepthStencilAttachmentRead | AccessFlags::DepthStencilAttachmentWrite;
        PipelineBarrierInfo begin{};
        begin.sourceStages = PipelineStage::TopOfPipe | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
        begin.destinationStages = PipelineStage::ColorAttachmentOutput | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
        begin.imageBarriers = {color, depth}; frame.commands->PipelineBarrier(begin);
        RenderingAttachment target{}; target.view = frame.view; target.clearColor.float32 = {0.015f, 0.02f, 0.035f, 1};
        RenderingAttachment z{}; z.view = slot.depthView; z.layout = ImageLayout::DepthStencilAttachmentOptimal;
        RenderingInfo rendering{}; rendering.area = {0, 0, frame.width, frame.height}; rendering.colors = {target}; rendering.depth = &z;
        frame.commands->BeginRendering(rendering);
        frame.commands->BindPipeline(*_pipeline);
        frame.commands->SetViewport({0, 0, float(frame.width), float(frame.height), 0, 1});
        frame.commands->SetScissor(rendering.area);
        frame.commands->BindVertexBuffers(0, {_vertices}, {0});
        frame.commands->BindIndexBuffer(*_indices, 0, IndexType::Uint16);
        frame.commands->BindDescriptorSets(PipelineBindPoint::Graphics, *_layout, 0, {slot.descriptors});
        frame.commands->DrawIndexed(36);
        frame.commands->EndRendering();
        color.oldLayout = ImageLayout::ColorAttachmentOptimal; color.newLayout = ImageLayout::PresentSource;
        color.sourceAccess = AccessFlags::ColorAttachmentWrite; color.destinationAccess = AccessFlags::None;
        PipelineBarrierInfo end{}; end.sourceStages = PipelineStage::ColorAttachmentOutput; end.destinationStages = PipelineStage::BottomOfPipe;
        end.imageBarriers = {color}; frame.commands->PipelineBarrier(end);
        slot.depthInitialized = true;
    }

    CubeResources::~CubeResources()
    {
        try
        {
            _device.WaitIdle(); ClearDepth();
            for (auto it = _owned.rbegin(); it != _owned.rend(); ++it) _device.DestroyResource(**it);
        }
        catch (const std::exception& error) { BF_LOG_ERROR(error.what()); } // Device still owns any remaining resources.
    }
}
