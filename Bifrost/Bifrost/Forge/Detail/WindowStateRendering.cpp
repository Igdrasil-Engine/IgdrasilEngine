#include "WindowState.h"
#include "RenderTargetState.h"
#include "MaterialState.h"
#include "MaterialProgramState.h"
#include "MeshState.h"
#include "InstanceBufferState.h"
#include "FrameUniforms.h"
#include "../../Core/Commands/CommandBuffer.h"
#include "../../Core/Descriptors/DescriptorPool.h"
#include "../../Core/Descriptors/DescriptorSet.h"
#include "../../Core/Buffers/Buffer.h"
#include "../../Core/Images/Image.h"
#include "../../Core/Images/ImageView.h"
#include "../../Core/Pipelines/GraphicsPipeline.h"
#include <algorithm>
#include <cmath>
#include <cstring>
#include <map>
namespace bifrost::forge::detail
{
    namespace
    {
        bool HasStencil(Format format) { return format == Format::D24UnormS8Uint || format == Format::D32SfloatS8Uint; }
        ImageLayout ReadLayout(const TextureState& texture)
        { return texture.aspect == ImageAspect::Depth ? ImageLayout::DepthStencilReadOnlyOptimal : ImageLayout::ShaderReadOnlyOptimal; }
    }
    void WindowState::Record(const RenderView& view, const std::vector<DrawRequest>& draws, const std::vector<PassRequest>& requested)
    {
        auto& device = *owner->device; auto& command = *current.commands; auto& slot = slots.at(current.slot);
        if (generation != current.generation || width != current.width || height != current.height)
        {
            device.WaitIdle(); ClearDepth();
            for (auto& target : slots)
            {
                ImageProperties image{}; image.format = Format::D32SfloatS8Uint; image.extent = {current.width,current.height,1};
                image.usage = ImageUsageFlags::DepthStencilAttachment; target.depth = &device.CreateImage(image);
                ImageViewProperties p{}; p.image = target.depth; p.subresource.aspects = ImageAspect::Depth | ImageAspect::Stencil;
                target.depthView = &device.CreateImageView(p);
            }
            generation = current.generation; width = current.width; height = current.height;
        }
        auto passes = requested;
        if (passes.empty()) passes.push_back({nullptr,view,{},0,draws.size()});
        if (std::none_of(passes.begin(), passes.end(), [](const PassRequest& pass) { return !pass.target; }))
            passes.push_back({nullptr,view,{},draws.size(),0});

        // Validate the complete sequence before recording. Contents/layouts are committed only after submission.
        std::map<TextureState*, bool> valid, initialized;
        std::map<RenderTargetState*, bool> stencilValid;
        const auto isValid = [&](const std::shared_ptr<TextureState>& texture)
        {
            if (!texture->renderAttachment) return true;
            auto found = valid.find(texture.get()); return found == valid.end() ? texture->contentValid : found->second;
        };
        bool windowColorValid = false, windowDepthValid = slot.depthContentValid, windowStencilValid = slot.stencilContentValid;
        for (const auto& pass : passes)
        {
            auto target = pass.target;
            const auto colorFormat = target ? target->description.colorFormat : current.format;
            const auto depthFormat = target ? target->description.depthFormat : slot.depth->getProperties().format;
            const auto checkLoad = [](AttachmentLoadOperation load, bool available)
            { if (load == AttachmentLoadOperation::Load && !available) throw std::logic_error("Cannot Load an attachment before it has stored contents."); };
            if (colorFormat != Format::Undefined) checkLoad(pass.options.colorLoad, target ? isValid(target->color) : windowColorValid);
            if (depthFormat != Format::Undefined) checkLoad(pass.options.depthLoad, target ? isValid(target->depth) : windowDepthValid);
            if (HasStencil(depthFormat))
            {
                const auto found = target ? stencilValid.find(target.get()) : stencilValid.end();
                checkLoad(pass.options.stencilLoad, target ? (found == stencilValid.end() ? target->stencilValid : found->second) : windowStencilValid);
            }
            for (size_t i = pass.first; i < pass.first + pass.count; ++i)
            {
                const auto& draw = draws.at(i);
                for (const auto& sampled : {draw.texture,draw.depthTexture})
                {
                    if (!sampled) continue;
                    if (target && (sampled == target->color || sampled == target->depth))
                        throw std::logic_error("A render pass cannot sample one of its own attachments. Use a separate target or ping-pong passes.");
                    if (!isValid(sampled)) throw std::logic_error("Sampled render target contents are undefined; render and Store them before sampling.");
                }
                draw.material->Pipeline(colorFormat, depthFormat);
            }
            if (target)
            {
                if (target->color) valid[target->color.get()] = pass.options.colorStore == AttachmentStoreOperation::Store;
                if (target->depth) valid[target->depth.get()] = pass.options.depthStore == AttachmentStoreOperation::Store;
                stencilValid[target.get()] = pass.options.stencilStore == AttachmentStoreOperation::Store;
            }
            else
            {
                windowColorValid = pass.options.colorStore == AttachmentStoreOperation::Store;
                windowDepthValid = pass.options.depthStore == AttachmentStoreOperation::Store;
                windowStencilValid = pass.options.stencilStore == AttachmentStoreOperation::Store;
            }
        }
        if (!draws.empty() && (!slot.pool || slot.capacity < draws.size()))
        {
            if (slot.pool) device.DestroyResource(*slot.pool);
            slot.sets.clear(); slot.descriptorTextures.clear(); slot.descriptorDepthTextures.clear();
            slot.pool = nullptr; slot.capacity = 1;
            while (slot.capacity < draws.size()) slot.capacity *= 2;
            DescriptorPoolProperties p{}; p.maxSets = slot.capacity;
            p.sizes = {{DescriptorType::UniformBuffer,slot.capacity}, {DescriptorType::CombinedImageSampler,2 * slot.capacity}};
            slot.pool = &device.CreateDescriptorPool(p); slot.sets.reserve(slot.capacity);
        }
        slot.descriptorTextures.resize((std::max)(slot.descriptorTextures.size(), draws.size()));
        slot.descriptorDepthTextures.resize((std::max)(slot.descriptorDepthTextures.size(), draws.size()));
        while (slot.sets.size() < draws.size()) slot.sets.push_back(&slot.pool->Allocate(*owner->bindings));
        slot.uniforms.reserve(draws.size()); slot.mappedUniforms.reserve(draws.size());
        while (slot.uniforms.size() < draws.size())
        {
            BufferProperties p{}; p.size = sizeof(FrameUniforms); p.usage = BufferUsage::Uniform;
            p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::HostCoherent;
            auto& uniform = device.CreateBuffer(p);
            try { auto* mapped = uniform.getMemory().Map(); slot.uniforms.push_back(&uniform); slot.mappedUniforms.push_back(mapped); }
            catch (...) { device.DestroyResource(uniform); throw; }
        }
        PipelineBarrierInfo host{}; host.sourceStages = PipelineStage::Host;
        host.destinationStages = PipelineStage::VertexShader | PipelineStage::FragmentShader | PipelineStage::VertexInput;
        host.memoryBarriers = {{AccessFlags::HostWrite, AccessFlags::VertexAttributeRead | AccessFlags::IndexRead}};
        for (const auto& pass : passes)
        {
            const auto w = pass.target ? pass.target->description.width : current.width;
            const auto h = pass.target ? pass.target->description.height : current.height;
            Matrix4 projection{}; projection.values.fill(0);
            const auto f = 1.0f / std::tan(pass.view.verticalFovRadians / 2.0f);
            projection.values[0] = f * float(h) / float(w); projection.values[5] = -f;
            projection.values[10] = pass.view.farPlane / (pass.view.nearPlane - pass.view.farPlane);
            projection.values[11] = -1; projection.values[14] = pass.view.farPlane * pass.view.nearPlane / (pass.view.nearPlane - pass.view.farPlane);
            for (size_t i = pass.first; i < pass.first + pass.count; ++i)
            {
                FrameUniforms data{draws[i].transform,pass.view.view,projection,draws[i].color,draws[i].uvTransform};
                auto& memory = slot.uniforms[i]->getMemory(); std::memcpy(slot.mappedUniforms[i], &data, sizeof(data)); memory.Flush(0,sizeof(data));
                auto depthSample = draws[i].depthTexture ? draws[i].depthTexture : draws[i].texture;
                if (slot.descriptorTextures[i].lock() != draws[i].texture || slot.descriptorDepthTextures[i].lock() != depthSample)
                {
                    DescriptorWrite uniform{}; uniform.binding = 0; uniform.buffers = {{slot.uniforms[i],0,sizeof(data)}};
                    DescriptorWrite color{}; color.binding = 1;
                    color.images = {{draws[i].texture->sampler,draws[i].texture->view,ReadLayout(*draws[i].texture)}};
                    DescriptorWrite depth{}; depth.binding = 2;
                    depth.images = {{depthSample->sampler,depthSample->view,ReadLayout(*depthSample)}};
                    slot.sets[i]->Update({uniform,color,depth}); slot.descriptorTextures[i] = draws[i].texture; slot.descriptorDepthTextures[i] = depthSample;
                }
                BufferMemoryBarrier barrier{}; barrier.buffer = slot.uniforms[i]; barrier.size = sizeof(data);
                barrier.sourceAccess = AccessFlags::HostWrite; barrier.destinationAccess = AccessFlags::UniformRead; host.bufferBarriers.push_back(barrier);
            }
        }
        if (!draws.empty()) command.PipelineBarrier(host);
        bool windowUsed = false;
        for (const auto& pass : passes)
        {
            const auto target = pass.target;
            const auto w = target ? target->description.width : current.width;
            const auto h = target ? target->description.height : current.height;
            const auto colorFormat = target ? target->description.colorFormat : current.format;
            const auto depthFormat = target ? target->description.depthFormat : slot.depth->getProperties().format;
            PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::AllCommands;
            begin.destinationStages = PipelineStage::ColorAttachmentOutput | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
            const auto transition = [&](Image* image, ImageAspect aspect, ImageLayout oldLayout, ImageLayout layout)
            {
                ImageMemoryBarrier barrier{}; barrier.image = image; barrier.subresource.aspects = aspect;
                barrier.oldLayout = oldLayout; barrier.newLayout = layout;
                barrier.sourceAccess = oldLayout == ImageLayout::Undefined ? AccessFlags::None : AccessFlags::ShaderRead | AccessFlags::ColorAttachmentWrite | AccessFlags::DepthStencilAttachmentRead | AccessFlags::DepthStencilAttachmentWrite;
                barrier.destinationAccess = aspect == ImageAspect::Color ? AccessFlags::ColorAttachmentRead | AccessFlags::ColorAttachmentWrite : AccessFlags::DepthStencilAttachmentRead | AccessFlags::DepthStencilAttachmentWrite;
                begin.imageBarriers.push_back(barrier);
            };
            const auto oldLayout = [&](const std::shared_ptr<TextureState>& texture)
            {
                auto found = initialized.find(texture.get());
                return (found == initialized.end() ? texture->initialized : found->second) ? ReadLayout(*texture) : ImageLayout::Undefined;
            };
            if (colorFormat != Format::Undefined)
                transition(target ? target->color->image : current.image, ImageAspect::Color,
                    target ? oldLayout(target->color) : (windowUsed ? ImageLayout::ColorAttachmentOptimal : current.previousLayout), ImageLayout::ColorAttachmentOptimal);
            if (depthFormat != Format::Undefined)
                transition(target ? target->depth->image : slot.depth, HasStencil(depthFormat) ? ImageAspect::Depth | ImageAspect::Stencil : ImageAspect::Depth,
                    target ? oldLayout(target->depth) : (windowUsed || slot.depthInitialized ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::Undefined), ImageLayout::DepthStencilAttachmentOptimal);
            command.PipelineBarrier(begin);
            RenderingAttachment color{}; color.view = target ? (target->color ? target->color->view : nullptr) : current.view;
            color.clearColor.float32 = pass.view.clearColor; color.load = pass.options.colorLoad; color.store = pass.options.colorStore;
            RenderingAttachment depth{}; depth.view = target ? target->depthAttachment : slot.depthView;
            depth.layout = ImageLayout::DepthStencilAttachmentOptimal; depth.load = pass.options.depthLoad; depth.store = pass.options.depthStore; depth.clearDepth = pass.options.clearDepth;
            RenderingAttachment stencil = depth; stencil.load = pass.options.stencilLoad; stencil.store = pass.options.stencilStore; stencil.clearStencil = pass.options.clearStencil;
            RenderingInfo rendering{}; rendering.area = {0,0,w,h};
            if (colorFormat != Format::Undefined) rendering.colors = {color};
            if (depthFormat != Format::Undefined) rendering.depth = &depth;
            if (HasStencil(depthFormat)) rendering.stencil = &stencil;
            command.BeginRendering(rendering); command.SetViewport({0,0,float(w),float(h),0,1}); command.SetScissor(rendering.area);
            GraphicsPipeline* boundPipeline = nullptr; const MeshState* boundMesh = nullptr; const InstanceBufferState* boundInstances = nullptr;
            for (size_t i = pass.first; i < pass.first + pass.count; ++i)
            {
                auto& pipeline = draws[i].material->Pipeline(colorFormat, depthFormat);
                if (boundPipeline != &pipeline) { command.BindPipeline(pipeline); boundPipeline = &pipeline; }
                if (boundMesh != draws[i].mesh.get() || boundInstances != draws[i].instances.get())
                {
                    std::vector<Buffer*> buffers = {draws[i].mesh->vertices}; std::vector<uint64_t> offsets = {0};
                    if (draws[i].instances) { buffers.push_back(draws[i].instances->buffer); offsets.push_back(0); }
                    command.BindVertexBuffers(0,buffers,offsets); command.BindIndexBuffer(*draws[i].mesh->indices,draws[i].mesh->indexOffset,IndexType::Uint32);
                    boundMesh = draws[i].mesh.get(); boundInstances = draws[i].instances.get();
                }
                command.BindDescriptorSets(PipelineBindPoint::Graphics,*owner->layout,0,{slot.sets[i]});
                command.DrawIndexed(draws[i].mesh->indexCount,draws[i].instanceCount ? draws[i].instanceCount : (draws[i].instances ? draws[i].instances->count : 1));
            }
            command.EndRendering();
            if (target)
            {
                PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::ColorAttachmentOutput | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
                ready.destinationStages = PipelineStage::FragmentShader;
                for (const auto& texture : {target->color,target->depth})
                {
                    if (!texture) continue;
                    ImageMemoryBarrier barrier{}; barrier.image = texture->image;
                    barrier.subresource.aspects = texture->aspect == ImageAspect::Depth && HasStencil(depthFormat) ? ImageAspect::Depth | ImageAspect::Stencil : texture->aspect;
                    barrier.oldLayout = texture->aspect == ImageAspect::Depth ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::ColorAttachmentOptimal;
                    barrier.newLayout = ReadLayout(*texture); barrier.sourceAccess = texture->aspect == ImageAspect::Depth ? AccessFlags::DepthStencilAttachmentWrite : AccessFlags::ColorAttachmentWrite;
                    barrier.destinationAccess = AccessFlags::ShaderRead; ready.imageBarriers.push_back(barrier); initialized[texture.get()] = true;
                }
                command.PipelineBarrier(ready);
            }
            else windowUsed = true;
        }
        ImageMemoryBarrier present{}; present.image = current.image; present.oldLayout = ImageLayout::ColorAttachmentOptimal; present.newLayout = ImageLayout::PresentSource;
        present.sourceAccess = AccessFlags::ColorAttachmentWrite;
        PipelineBarrierInfo end{}; end.sourceStages = PipelineStage::ColorAttachmentOutput; end.destinationStages = PipelineStage::BottomOfPipe; end.imageBarriers = {present}; command.PipelineBarrier(end);
    }
    void WindowState::CommitPasses(const std::vector<PassRequest>& passes)
    {
        auto& slot = slots.at(current.slot); bool windowPass = false;
        for (const auto& pass : passes)
        {
            if (!pass.target)
            {
                slot.depthContentValid = pass.options.depthStore == AttachmentStoreOperation::Store;
                slot.stencilContentValid = pass.options.stencilStore == AttachmentStoreOperation::Store;
                windowPass = true; continue;
            }
            if (pass.target->color) { pass.target->color->initialized = true; pass.target->color->contentValid = pass.options.colorStore == AttachmentStoreOperation::Store; }
            if (pass.target->depth) { pass.target->depth->initialized = true; pass.target->depth->contentValid = pass.options.depthStore == AttachmentStoreOperation::Store; }
            pass.target->stencilValid = pass.options.stencilStore == AttachmentStoreOperation::Store;
        }
        if (!windowPass) slot.depthContentValid = slot.stencilContentValid = true;
    }
}
