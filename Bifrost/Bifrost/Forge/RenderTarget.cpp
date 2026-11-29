#include "RenderTarget.h"
#include "RenderContext.h"
#include "Detail/RenderTargetState.h"
#include "../Core/Images/Image.h"
#include "../Core/Images/ImageView.h"
#include "../Core/Samplers/Sampler.h"
#include "../Core/Buffers/Buffer.h"
#include "../Core/Commands/CommandPool.h"
#include "../Core/Synchronization/Fence.h"
#include <cstring>
#include "../Utils/BifrostLogging.h"
namespace bifrost::forge::detail
{
    RenderTargetState::~RenderTargetState()
    {
        try { if (depthAttachment) owner->device->DestroyResource(*depthAttachment); }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}
namespace bifrost::forge
{
    Texture RenderTarget::ColorTexture() const
    {
        if (!_state || !_state->color) throw std::logic_error("Render target has no color attachment.");
        Texture result; result._state = _state->color; return result;
    }
    Texture RenderTarget::DepthTexture() const
    {
        if (!_state || !_state->depth) throw std::logic_error("Render target has no depth attachment.");
        Texture result; result._state = _state->depth; return result;
    }
    RenderTarget RenderContext::CreateRenderTarget(const RenderTargetDescription& description)
    {
        _state->RequireDevice();
        if (!description.width || !description.height || (description.colorFormat == Format::Undefined && description.depthFormat == Format::Undefined))
            throw std::invalid_argument("Render targets need positive dimensions and at least one attachment.");
        if (description.colorFormat != Format::Undefined && description.colorFormat != Format::R8G8B8A8Unorm && description.colorFormat != Format::R8G8B8A8Srgb &&
            description.colorFormat != Format::R16G16B16A16Sfloat && description.colorFormat != Format::R32G32B32A32Sfloat)
            throw std::invalid_argument("Unsupported Forge color attachment format.");
        if (description.depthFormat != Format::Undefined && description.depthFormat != Format::D32Sfloat && description.depthFormat != Format::D24UnormS8Uint && description.depthFormat != Format::D32SfloatS8Uint)
            throw std::invalid_argument("Unsupported Forge depth/stencil attachment format.");
        auto state = std::make_shared<detail::RenderTargetState>(); state->owner = _state; state->description = description;
        const auto create = [&](Format format, bool depth)
        {
            auto texture = std::make_shared<detail::TextureState>(); texture->owner = _state;
            texture->width = description.width; texture->height = description.height; texture->renderAttachment = true;
            texture->aspect = depth ? ImageAspect::Depth : ImageAspect::Color;
            texture->srgb = format == Format::R8G8B8A8Srgb;
            ImageProperties image{}; image.format = format; image.extent = {description.width, description.height, 1};
            image.usage = ImageUsageFlags::Sampled | (depth ? ImageUsageFlags::DepthStencilAttachment : ImageUsageFlags::ColorAttachment | ImageUsageFlags::TransferSrc);
            texture->image = &_state->device->CreateImage(image);
            ImageViewProperties view{}; view.image = texture->image; view.subresource.aspects = texture->aspect;
            texture->view = &_state->device->CreateImageView(view);
            SamplerProperties sampler{}; sampler.maxLod = 0;
            sampler.addressU = sampler.addressV = sampler.addressW = SamplerAddressMode::ClampToEdge;
            if (depth) sampler.minFilter = sampler.magFilter = sampler.mipmapFilter = Filter::Nearest;
            texture->sampler = &_state->device->CreateSampler(sampler);
            return texture;
        };
        if (description.colorFormat != Format::Undefined) state->color = create(description.colorFormat, false);
        if (description.depthFormat != Format::Undefined)
        {
            state->depth = create(description.depthFormat, true);
            ImageViewProperties view{}; view.image = state->depth->image;
            view.subresource.aspects = ImageAspect::Depth;
            if (description.depthFormat != Format::D32Sfloat) view.subresource.aspects = ImageAspect::Depth | ImageAspect::Stencil;
            state->depthAttachment = &_state->device->CreateImageView(view);
        }
        RenderTarget result; result._state = std::move(state); return result;
    }
    void RenderTarget::ReadColorRgba8(uint8_t* destination, size_t length) const
    {
        if (!_state || !_state->color || !_state->color->contentValid) throw std::logic_error("Render and Store target color before readback.");
        const auto& p = _state->description;
        if (p.colorFormat != Format::R8G8B8A8Unorm && p.colorFormat != Format::R8G8B8A8Srgb)
            throw std::invalid_argument("RGBA8 readback requires an RGBA8 target.");
        if (!destination || uint64_t(p.width) * p.height > SIZE_MAX / 4 || length != size_t(p.width) * p.height * 4)
            throw std::invalid_argument("RGBA8 readback destination has an invalid size.");
        auto& device = *_state->owner->device;
        Buffer* buffer = nullptr; CommandPool* pool = nullptr; Fence* fence = nullptr;
        const auto cleanup = [&]
        {
            if (pool) { device.DestroyResource(*pool); pool = nullptr; }
            if (fence) { device.DestroyResource(*fence); fence = nullptr; }
            if (buffer) { device.DestroyResource(*buffer); buffer = nullptr; }
        };
        try
        {
            BufferProperties properties{}; properties.size = length; properties.usage = BufferUsage::TransferDestination;
            properties.requiredMemory = MemoryProperty::HostVisible; properties.preferredMemory = MemoryProperty::HostCached | MemoryProperty::HostCoherent;
            buffer = &device.CreateBuffer(properties);
            CommandPoolProperties cp{}; cp.familyIndex = _state->owner->graphics->getFamilyIndex(); pool = &device.CreateCommandPool(cp);
            fence = &device.CreateFence(); auto& commands = pool->Allocate(); commands.Begin();
            ImageMemoryBarrier image{}; image.image = _state->color->image; image.oldLayout = ImageLayout::ShaderReadOnlyOptimal;
            image.newLayout = ImageLayout::TransferSourceOptimal; image.sourceAccess = AccessFlags::ShaderRead | AccessFlags::ColorAttachmentWrite; image.destinationAccess = AccessFlags::TransferRead;
            PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::AllCommands; begin.destinationStages = PipelineStage::Transfer; begin.imageBarriers = {image}; commands.PipelineBarrier(begin);
            BufferImageCopyRegion copy{}; copy.imageExtent = {p.width,p.height,1}; commands.CopyImageToBuffer(*image.image,image.newLayout,*buffer,{copy});
            image.oldLayout = image.newLayout; image.newLayout = ImageLayout::ShaderReadOnlyOptimal; image.sourceAccess = AccessFlags::TransferRead; image.destinationAccess = AccessFlags::ShaderRead;
            PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer; ready.destinationStages = PipelineStage::FragmentShader | PipelineStage::Host;
            ready.imageBarriers = {image}; ready.memoryBarriers = {{AccessFlags::TransferWrite,AccessFlags::HostRead}}; commands.PipelineBarrier(ready); commands.End();
            QueueSubmitInfo submit{}; submit.commandBuffers = {&commands}; _state->owner->graphics->Submit(submit,fence);
            if (!fence->Wait(10'000'000'000ull)) throw std::runtime_error("Render target readback timed out.");
            auto& memory = buffer->getMemory(); auto* mapped = memory.Map(); memory.Invalidate(0,length); std::memcpy(destination,mapped,length); memory.Unmap();
            cleanup();
        }
        catch (...) { try { device.WaitIdle(); cleanup(); } catch (...) {} throw; }
    }
}
