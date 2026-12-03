#include "WindowState.h"
#include "RenderTargetState.h"
#include "MaterialState.h"
#include "MaterialProgramState.h"
#include "MeshState.h"
#include "InstanceBufferState.h"
#include "ComputeProgramState.h"
#include "FrameUniforms.h"
#include "ColorFormats.h"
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
        // Keep the slot count stable across rendering instances in this command buffer.
        // Null views/Undefined formats leave extra slots unused; shrinking the array
        // after MRT crashes some Intel drivers even when the Vulkan usage is valid.
        size_t colorSlots = 1;
        for (const auto& pass : passes) if (pass.target && !pass.compute) colorSlots = (std::max)(colorSlots,pass.target->colors.size());
        const auto colorsFor = [&](const std::shared_ptr<RenderTargetState>& target)
        {
            auto formats = target ? target->description.colorFormats : std::vector<Format>{current.format};
            formats.resize(colorSlots,Format::Undefined); return formats;
        };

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
            if (pass.compute)
            {
                auto output = target->colors.at(pass.outputIndex);
                pass.compute->ValidateDispatch(pass.groupsX,pass.groupsY,pass.groupsZ);
                auto sampledInputs = std::vector<std::shared_ptr<TextureState>>(pass.textureParameters.begin(),pass.textureParameters.end());
                sampledInputs.push_back(pass.inputIds); sampledInputs.push_back(pass.inputColor); sampledInputs.push_back(pass.inputDepth);
                for (const auto& sampled : sampledInputs)
                {
                    if (!sampled) continue;
                    if (sampled == output) throw std::logic_error("Compute cannot sample its own output attachment.");
                    if (!isValid(sampled)) throw std::logic_error("Compute input must be stored before sampling.");
                }
                valid[output.get()] = true; continue;
            }
            const auto colorFormats = colorsFor(target);
            const auto depthFormat = target ? target->description.depthFormat : slot.depth->getProperties().format;
            const auto checkLoad = [](AttachmentLoadOperation load, bool available)
            { if (load == AttachmentLoadOperation::Load && !available) throw std::logic_error("Cannot Load an attachment before it has stored contents."); };
            if (target) { for (const auto& color : target->colors) checkLoad(pass.options.colorLoad,isValid(color)); }
            else checkLoad(pass.options.colorLoad,windowColorValid);
            if (depthFormat != Format::Undefined) checkLoad(pass.options.depthLoad, target ? isValid(target->depth) : windowDepthValid);
            if (HasStencil(depthFormat))
            {
                const auto found = target ? stencilValid.find(target.get()) : stencilValid.end();
                checkLoad(pass.options.stencilLoad, target ? (found == stencilValid.end() ? target->stencilValid : found->second) : windowStencilValid);
            }
            for (size_t i = pass.first; i < pass.first + pass.count; ++i)
            {
                const auto& draw = draws.at(i);
                auto sampledInputs = std::vector<std::shared_ptr<TextureState>>(draw.textureParameters.begin(),draw.textureParameters.end());
                sampledInputs.push_back(draw.idTexture); sampledInputs.push_back(draw.texture); sampledInputs.push_back(draw.depthTexture);
                for (const auto& sampled : sampledInputs)
                {
                    if (!sampled) continue;
                    if (target && (std::find(target->colors.begin(),target->colors.end(),sampled) != target->colors.end() || sampled == target->depth))
                        throw std::logic_error("A render pass cannot sample one of its own attachments. Use a separate target or ping-pong passes.");
                    if (!isValid(sampled)) throw std::logic_error("Sampled render target contents are undefined; render and Store them before sampling.");
                }
                draw.material->Pipeline(colorFormats, depthFormat,target ? target->description.samples : 1);
            }
            if (target)
            {
                for (const auto& color : target->colors) valid[color.get()] = pass.options.colorStore == AttachmentStoreOperation::Store;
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
        PrepareComputeDescriptors(slot,std::count_if(passes.begin(),passes.end(),[](const PassRequest& pass) { return bool(pass.compute); }));
        if (!draws.empty() && (!slot.pool || slot.capacity < draws.size()))
        {
            if (slot.pool) device.DestroyResource(*slot.pool);
            slot.sets.clear(); slot.descriptorTextures.clear(); slot.descriptorDepthTextures.clear(); slot.descriptorIdTextures.clear();
            slot.descriptorParameterTextures.clear(); slot.descriptorParameters.clear();
            slot.descriptorParameterSizes.clear();
            slot.pool = nullptr; slot.capacity = 1;
            while (slot.capacity < draws.size()) slot.capacity *= 2;
            DescriptorPoolProperties p{}; p.maxSets = slot.capacity;
            p.sizes = {{DescriptorType::UniformBuffer,4 * slot.capacity}, {DescriptorType::CombinedImageSampler,11 * slot.capacity}};
            slot.pool = &device.CreateDescriptorPool(p); slot.sets.reserve(slot.capacity);
        }
        slot.descriptorTextures.resize((std::max)(slot.descriptorTextures.size(), draws.size()));
        slot.descriptorDepthTextures.resize((std::max)(slot.descriptorDepthTextures.size(), draws.size()));
        slot.descriptorIdTextures.resize((std::max)(slot.descriptorIdTextures.size(),draws.size()));
        slot.descriptorParameterTextures.resize((std::max)(slot.descriptorParameterTextures.size(),draws.size()));
        slot.descriptorParameters.resize((std::max)(slot.descriptorParameters.size(),draws.size()),nullptr);
        slot.descriptorParameterSizes.resize((std::max)(slot.descriptorParameterSizes.size(),draws.size()),0);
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
            if (pass.compute) continue;
            const auto w = pass.target ? pass.target->description.width : current.width;
            const auto h = pass.target ? pass.target->description.height : current.height;
            const auto camera = CameraUniforms::From(pass.view,w,h);
            for (size_t i = pass.first; i < pass.first + pass.count; ++i)
            {
                FrameUniforms data{draws[i].transform,pass.view.view,camera.projection,draws[i].color,draws[i].uvTransform,draws[i].identity,camera};
                auto& memory = slot.uniforms[i]->getMemory(); std::memcpy(slot.mappedUniforms[i], &data, sizeof(data)); memory.Flush(0,sizeof(data));
                auto depthSample = draws[i].depthTexture ? draws[i].depthTexture : draws[i].texture;
                auto& parameters = PrepareParameters(slot.parameters,i,draws[i].parameters);
                auto idSample = draws[i].idTexture ? draws[i].idTexture : draws[i].material->fallback;
                bool changed = slot.descriptorIdTextures[i].lock() != idSample || slot.descriptorTextures[i].lock() != draws[i].texture || slot.descriptorDepthTextures[i].lock() != depthSample || slot.descriptorParameters[i] != &parameters || slot.descriptorParameterSizes[i] != parameters.getProperties().size;
                for (uint32_t t = 0; t < 8; ++t)
                    changed = changed || slot.descriptorParameterTextures[i][t].lock() != (draws[i].textureParameters[t] ? draws[i].textureParameters[t] : draws[i].material->fallback);
                if (changed)
                {
                    DescriptorWrite uniform{}; uniform.binding = 0; uniform.buffers = {{slot.uniforms[i],0,sizeof(data)}};
                    DescriptorWrite color{}; color.binding = 1;
                    color.images = {{draws[i].texture->sampler,draws[i].texture->view,ReadLayout(*draws[i].texture)}};
                    DescriptorWrite depth{}; depth.binding = 2;
                    depth.images = {{depthSample->sampler,depthSample->view,ReadLayout(*depthSample)}};
                    DescriptorWrite values{}; values.binding = 3; values.buffers = {{&parameters,0,parameters.getProperties().size}};
                    DescriptorWrite identity = uniform; identity.binding = 12;
                    DescriptorWrite ids{}; ids.binding = 13; ids.images = {{idSample->sampler,idSample->view,ReadLayout(*idSample)}};
                    DescriptorWrite cameraBinding = uniform; cameraBinding.binding = 14;
                    std::vector<DescriptorWrite> writes{uniform,color,depth,values,identity,ids,cameraBinding};
                    for (uint32_t t = 0; t < 8; ++t)
                    {
                        auto texture = draws[i].textureParameters[t] ? draws[i].textureParameters[t] : draws[i].material->fallback;
                        DescriptorWrite write{}; write.binding = 4+t; write.images = {{texture->sampler,texture->view,ReadLayout(*texture)}}; writes.push_back(write);
                        slot.descriptorParameterTextures[i][t] = texture;
                    }
                    slot.sets[i]->Update(writes); slot.descriptorTextures[i] = draws[i].texture; slot.descriptorDepthTextures[i] = depthSample;
                    slot.descriptorIdTextures[i] = idSample;
                    slot.descriptorParameters[i] = &parameters;
                    slot.descriptorParameterSizes[i] = parameters.getProperties().size;
                }
                BufferMemoryBarrier barrier{}; barrier.buffer = slot.uniforms[i]; barrier.size = sizeof(data);
                barrier.sourceAccess = AccessFlags::HostWrite; barrier.destinationAccess = AccessFlags::UniformRead; host.bufferBarriers.push_back(barrier);
                barrier.buffer = &parameters; barrier.size = parameters.getProperties().size; host.bufferBarriers.push_back(barrier);
            }
        }
        if (!draws.empty()) command.PipelineBarrier(host);
        bool windowUsed = false; size_t computeIndex = 0;
        for (const auto& pass : passes)
        {
            if (pass.compute) { RecordCompute(pass,slot,computeIndex++,initialized); continue; }
            const auto target = pass.target;
            const auto w = target ? target->description.width : current.width;
            const auto h = target ? target->description.height : current.height;
            const auto colorFormats = colorsFor(target);
            const auto samples = target ? target->description.samples : 1;
            const auto depthFormat = target ? target->description.depthFormat : slot.depth->getProperties().format;
            PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::AllCommands;
            begin.destinationStages = PipelineStage::ColorAttachmentOutput | PipelineStage::EarlyFragmentTests | PipelineStage::LateFragmentTests;
            const auto transition = [&](Image* image, ImageAspect aspect, ImageLayout oldLayout, ImageLayout layout)
            {
                ImageMemoryBarrier barrier{}; barrier.image = image; barrier.subresource.aspects = aspect;
                barrier.oldLayout = oldLayout; barrier.newLayout = layout;
                barrier.sourceAccess = oldLayout == ImageLayout::Undefined ? AccessFlags::None : AccessFlags::ShaderRead | AccessFlags::ShaderWrite | AccessFlags::ColorAttachmentWrite | AccessFlags::DepthStencilAttachmentRead | AccessFlags::DepthStencilAttachmentWrite;
                barrier.destinationAccess = aspect == ImageAspect::Color ? AccessFlags::ColorAttachmentRead | AccessFlags::ColorAttachmentWrite : AccessFlags::DepthStencilAttachmentRead | AccessFlags::DepthStencilAttachmentWrite;
                // Depth/stencil resolve writes execute at ColorAttachmentOutput, too.
                if (samples > 1) barrier.destinationAccess = barrier.destinationAccess | AccessFlags::ColorAttachmentWrite;
                begin.imageBarriers.push_back(barrier);
            };
            const auto oldLayout = [&](const std::shared_ptr<TextureState>& texture)
            {
                auto found = initialized.find(texture.get());
                return (found == initialized.end() ? texture->initialized : found->second) ? ReadLayout(*texture) : ImageLayout::Undefined;
            };
            const auto multisampleLayout = [&](const std::shared_ptr<TextureState>& texture)
            {
                auto found = initialized.find(texture.get());
                const bool ready = found == initialized.end() ? texture->initialized : found->second;
                return ready ? (texture->aspect == ImageAspect::Depth ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::ColorAttachmentOptimal) : ImageLayout::Undefined;
            };
            if (target)
            {
                for (size_t i = 0; i < target->colors.size(); ++i)
                {
                    transition(target->colors[i]->image,ImageAspect::Color,oldLayout(target->colors[i]),ImageLayout::ColorAttachmentOptimal);
                    if (samples > 1) transition(target->multisampleColors[i]->image,ImageAspect::Color,multisampleLayout(target->multisampleColors[i]),ImageLayout::ColorAttachmentOptimal);
                }
                if (target->multisampleDepth)
                    transition(target->multisampleDepth->image,HasStencil(depthFormat) ? ImageAspect::Depth | ImageAspect::Stencil : ImageAspect::Depth,
                        multisampleLayout(target->multisampleDepth),ImageLayout::DepthStencilAttachmentOptimal);
            }
            else transition(current.image,ImageAspect::Color,windowUsed ? ImageLayout::ColorAttachmentOptimal : current.previousLayout,ImageLayout::ColorAttachmentOptimal);
            if (depthFormat != Format::Undefined)
                transition(target ? target->depth->image : slot.depth, HasStencil(depthFormat) ? ImageAspect::Depth | ImageAspect::Stencil : ImageAspect::Depth,
                    target ? oldLayout(target->depth) : (windowUsed || slot.depthInitialized ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::Undefined), ImageLayout::DepthStencilAttachmentOptimal);
            command.PipelineBarrier(begin);
            RenderingAttachment depth{}; depth.view = target ? target->depthAttachment : slot.depthView;
            depth.layout = ImageLayout::DepthStencilAttachmentOptimal; depth.load = pass.options.depthLoad; depth.store = pass.options.depthStore; depth.clearDepth = pass.options.clearDepth;
            if (target && target->depthResolve) { depth.resolveMode = 1; depth.resolveView = target->depthResolve; }
            RenderingAttachment stencil = depth; stencil.load = pass.options.stencilLoad; stencil.store = pass.options.stencilStore; stencil.clearStencil = pass.options.clearStencil;
            RenderingInfo rendering{}; rendering.area = {0,0,w,h};
            for (size_t i = 0; i < colorFormats.size(); ++i)
            {
                if (colorFormats[i] == Format::Undefined) { rendering.colors.push_back({}); continue; }
                RenderingAttachment color{}; color.view = target ? (samples > 1 ? target->multisampleColors[i]->view : target->colors[i]->view) : current.view;
                color.clearColor.float32 = pass.view.clearColor; color.load = pass.options.colorLoad; color.store = pass.options.colorStore;
                if (IsUnsignedColor(colorFormats[i])) color.clearColor.type = ClearColorType::Uint;
                if (samples > 1) { color.resolveMode = IsUnsignedColor(colorFormats[i]) ? 1u : 2u; color.resolveView = target->colors[i]->view; }
                rendering.colors.push_back(color);
            }
            if (depthFormat != Format::Undefined) rendering.depth = &depth;
            if (HasStencil(depthFormat)) rendering.stencil = &stencil;
            command.BeginRendering(rendering); command.SetViewport({0,0,float(w),float(h),0,1}); command.SetScissor(rendering.area);
            GraphicsPipeline* boundPipeline = nullptr; const MeshState* boundMesh = nullptr; const InstanceBufferState* boundInstances = nullptr;
            for (size_t i = pass.first; i < pass.first + pass.count; ++i)
            {
                auto& pipeline = draws[i].material->Pipeline(colorFormats, depthFormat,samples);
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
                ready.destinationStages = PipelineStage::VertexShader | PipelineStage::FragmentShader;
                if (owner->computeLayout) ready.destinationStages = ready.destinationStages | PipelineStage::ComputeShader;
                auto textures = target->colors; if (target->depth) textures.push_back(target->depth);
                for (const auto& texture : textures)
                {
                    if (!texture) continue;
                    ImageMemoryBarrier barrier{}; barrier.image = texture->image;
                    barrier.subresource.aspects = texture->aspect == ImageAspect::Depth && HasStencil(depthFormat) ? ImageAspect::Depth | ImageAspect::Stencil : texture->aspect;
                    barrier.oldLayout = texture->aspect == ImageAspect::Depth ? ImageLayout::DepthStencilAttachmentOptimal : ImageLayout::ColorAttachmentOptimal;
                    barrier.newLayout = ReadLayout(*texture); barrier.sourceAccess = texture->aspect == ImageAspect::Depth ? AccessFlags::DepthStencilAttachmentWrite : AccessFlags::ColorAttachmentWrite;
                    if (samples > 1) barrier.sourceAccess = barrier.sourceAccess | AccessFlags::ColorAttachmentWrite;
                    barrier.destinationAccess = AccessFlags::ShaderRead; ready.imageBarriers.push_back(barrier); initialized[texture.get()] = true;
                }
                command.PipelineBarrier(ready);
                for (const auto& texture : target->multisampleColors) initialized[texture.get()] = true;
                if (target->multisampleDepth) initialized[target->multisampleDepth.get()] = true;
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
            if (pass.compute)
            {
                auto output = pass.target->colors.at(pass.outputIndex); output->initialized = output->contentValid = true; continue;
            }
            if (!pass.target)
            {
                slot.depthContentValid = pass.options.depthStore == AttachmentStoreOperation::Store;
                slot.stencilContentValid = pass.options.stencilStore == AttachmentStoreOperation::Store;
                windowPass = true; continue;
            }
            for (const auto& color : pass.target->colors) { color->initialized = true; color->contentValid = pass.options.colorStore == AttachmentStoreOperation::Store; }
            for (const auto& color : pass.target->multisampleColors) color->initialized = true;
            if (pass.target->multisampleDepth) pass.target->multisampleDepth->initialized = true;
            if (pass.target->depth) { pass.target->depth->initialized = true; pass.target->depth->contentValid = pass.options.depthStore == AttachmentStoreOperation::Store; }
            pass.target->stencilValid = pass.options.stencilStore == AttachmentStoreOperation::Store;
        }
        if (!windowPass) slot.depthContentValid = slot.stencilContentValid = true;
    }
}
