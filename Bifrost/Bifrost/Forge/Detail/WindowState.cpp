#include "WindowState.h"
#include "FrameUniforms.h"
#include "MeshState.h"
#include "MaterialState.h"
#include "../../Core/Frames/FrameLoop.h"
#include "../../Core/Buffers/Buffer.h"
#include "../../Core/Images/Image.h"
#include "../../Core/Images/ImageView.h"
#include "../../Core/Descriptors/DescriptorPool.h"
#include "../../Core/Commands/CommandBuffer.h"
#include "../../Core/Pipelines/GraphicsPipeline.h"
#include "../../Utils/BifrostLogging.h"
#include <algorithm>
#include <cmath>
#include <cstring>
namespace bifrost::forge::detail
{
    WindowState::~WindowState() { Close(); }
    void WindowState::Cancel(uint64_t serial) noexcept
    {
        if (!active || closed || current.serial != serial) return;
        try { if (loop && loop->getHasActiveFrame()) loop->CancelFrame(current); }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        active = false;
    }
    void WindowState::ClearDepth()
    {
        for (auto& slot : slots)
        {
            if (slot.depthView) owner->device->DestroyResource(*slot.depthView);
            slot.depthView = nullptr;
            if (slot.depth) owner->device->DestroyResource(*slot.depth);
            slot.depth = nullptr; slot.depthInitialized = false;
        }
    }
    void WindowState::Close() noexcept
    {
        if (closed) return;
        Cancel(current.serial);
        closed = true;
        try
        {
            if (owner && owner->device)
            {
                owner->device->WaitIdle();
                if (window && !window->getIsClosed() && loop) loop->WaitIdle();
                for (auto& slot : slots)
                {
                    if (slot.pool) owner->device->DestroyResource(*slot.pool);
                    slot.pool = nullptr;
                    slot.sets.clear();
                    slot.descriptorTextures.clear();
                    slot.retained.clear();
                    for (auto* uniform : slot.uniforms) owner->device->DestroyResource(*uniform);
                    slot.uniforms.clear();
                    slot.mappedUniforms.clear();
                }
                ClearDepth();
            }
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        try { if (window) window->Close(); } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        loop = nullptr; swapchain = nullptr;
    }
    void WindowState::Record(const RenderView& view, const std::vector<DrawRequest>& draws)
    {
        auto& device = *owner->device; auto& command = *current.commands; auto& slot = slots.at(current.slot);
        if (generation != current.generation || width != current.width || height != current.height)
        {
            device.WaitIdle(); ClearDepth();
            for (auto& target : slots)
            {
                ImageProperties image{}; image.format = Format::D32Sfloat; image.extent = {current.width,current.height,1};
                image.usage = ImageUsageFlags::DepthStencilAttachment; target.depth = &device.CreateImage(image);
                ImageViewProperties p{}; p.image = target.depth; p.subresource.aspects = ImageAspect::Depth;
                target.depthView = &device.CreateImageView(p);
            }
            generation = current.generation; width = current.width; height = current.height;
        }
        if (!draws.empty() && (!slot.pool || slot.capacity < draws.size()))
        {
            if (slot.pool) device.DestroyResource(*slot.pool);
            slot.sets.clear();
            slot.descriptorTextures.clear();
            slot.pool = nullptr; slot.capacity = 1;
            while (slot.capacity < draws.size()) slot.capacity *= 2;
            DescriptorPoolProperties p{}; p.maxSets = slot.capacity;
            p.sizes = {{DescriptorType::UniformBuffer,slot.capacity}, {DescriptorType::CombinedImageSampler,slot.capacity}};
            slot.pool = &device.CreateDescriptorPool(p);
            slot.sets.reserve(slot.capacity);
        }
        // Grow both arrays before allocation so their indices stay paired if an
        // allocation fails. The slot fence has completed before this method runs.
        slot.descriptorTextures.resize((std::max)(slot.descriptorTextures.size(), draws.size()));
        while (slot.sets.size() < draws.size())
            slot.sets.push_back(&slot.pool->Allocate(*owner->bindings));
        slot.uniforms.reserve(draws.size()); slot.mappedUniforms.reserve(draws.size());
        while (slot.uniforms.size() < draws.size())
        {
            BufferProperties p{}; p.size = sizeof(FrameUniforms); p.usage = BufferUsage::Uniform;
            p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::HostCoherent;
            auto& uniform = device.CreateBuffer(p);
            try
            {
                auto* mapped = uniform.getMemory().Map();
                slot.uniforms.push_back(&uniform); slot.mappedUniforms.push_back(mapped);
            }
            catch (...) { device.DestroyResource(uniform); throw; }
        }
        Matrix4 projection{}; projection.values.fill(0);
        const auto f = 1.0f / std::tan(view.verticalFovRadians / 2.0f);
        projection.values[0] = f * float(current.height) / float(current.width);
        projection.values[5] = -f;
        projection.values[10] = view.farPlane / (view.nearPlane - view.farPlane);
        projection.values[11] = -1;
        projection.values[14] = view.farPlane * view.nearPlane / (view.nearPlane - view.farPlane);
        PipelineBarrierInfo host{}; host.sourceStages = PipelineStage::Host; host.destinationStages = PipelineStage::VertexShader;
        for (size_t i = 0; i < draws.size(); ++i)
        {
            FrameUniforms data{draws[i].transform, view.view, projection, draws[i].color, draws[i].uvTransform};
            auto& memory = slot.uniforms[i]->getMemory();
            std::memcpy(slot.mappedUniforms[i], &data, sizeof(data)); memory.Flush(0,sizeof(data));
            // Uniform buffers are stable per slot/index; changing their contents
            // does not change a descriptor. TextureState owns immutable views and
            // samplers. Rebind only when this draw's snapshot points elsewhere.
            if (slot.descriptorTextures[i].lock() != draws[i].texture)
            {
                DescriptorWrite uniform{}; uniform.binding = 0; uniform.buffers = {{slot.uniforms[i],0,sizeof(data)}};
                DescriptorWrite texture{}; texture.binding = 1;
                texture.images = {{draws[i].texture->sampler,draws[i].texture->view,ImageLayout::ShaderReadOnlyOptimal}};
                slot.sets[i]->Update({uniform,texture});
                slot.descriptorTextures[i] = draws[i].texture;
            }
            BufferMemoryBarrier barrier{}; barrier.buffer = slot.uniforms[i]; barrier.size = sizeof(data);
            barrier.sourceAccess = AccessFlags::HostWrite; barrier.destinationAccess = AccessFlags::UniformRead;
            host.bufferBarriers.push_back(barrier);
        }
        if (!draws.empty()) command.PipelineBarrier(host);
        ImageMemoryBarrier color{}; color.image = current.image; color.oldLayout = current.previousLayout;
        color.newLayout = ImageLayout::ColorAttachmentOptimal; color.destinationAccess = AccessFlags::ColorAttachmentWrite;
        ImageMemoryBarrier depth{}; depth.image = slot.depth; depth.subresource.aspects = ImageAspect::Depth;
        depth.oldLayout = slot.depthInitialized ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::Undefined;
        depth.sourceAccess = slot.depthInitialized ? AccessFlags::DepthStencilAttachmentWrite : AccessFlags::None;
        depth.newLayout = ImageLayout::DepthStencilAttachmentOptimal;
        depth.destinationAccess = AccessFlags::DepthStencilAttachmentRead | AccessFlags::DepthStencilAttachmentWrite;
        PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::TopOfPipe | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
        begin.destinationStages = PipelineStage::ColorAttachmentOutput | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
        begin.imageBarriers = {color,depth}; command.PipelineBarrier(begin);
        RenderingAttachment target{}; target.view = current.view; target.clearColor.float32 = view.clearColor;
        RenderingAttachment z{}; z.view = slot.depthView; z.layout = ImageLayout::DepthStencilAttachmentOptimal;
        RenderingInfo rendering{}; rendering.area = {0,0,current.width,current.height}; rendering.colors = {target}; rendering.depth = &z;
        command.BeginRendering(rendering); command.SetViewport({0,0,float(current.width),float(current.height),0,1}); command.SetScissor(rendering.area);
        GraphicsPipeline* boundPipeline = nullptr;
        const MeshState* boundMesh = nullptr;
        for (size_t i = 0; i < draws.size(); ++i)
        {
            auto& pipeline = draws[i].material->Pipeline(current.format);
            if (boundPipeline != &pipeline)
            {
                command.BindPipeline(pipeline);
                boundPipeline = &pipeline;
            }
            if (boundMesh != draws[i].mesh.get())
            {
                command.BindVertexBuffers(0,{draws[i].mesh->vertices},{0}); command.BindIndexBuffer(*draws[i].mesh->indices,0,IndexType::Uint32);
                boundMesh = draws[i].mesh.get();
            }
            command.BindDescriptorSets(PipelineBindPoint::Graphics,*owner->layout,0,{slot.sets[i]}); command.DrawIndexed(draws[i].mesh->indexCount);
        }
        command.EndRendering();
        color.oldLayout = ImageLayout::ColorAttachmentOptimal; color.newLayout = ImageLayout::PresentSource;
        color.sourceAccess = AccessFlags::ColorAttachmentWrite; color.destinationAccess = AccessFlags::None;
        PipelineBarrierInfo end{}; end.sourceStages = PipelineStage::ColorAttachmentOutput; end.destinationStages = PipelineStage::BottomOfPipe;
        end.imageBarriers = {color}; command.PipelineBarrier(end);
    }
}
