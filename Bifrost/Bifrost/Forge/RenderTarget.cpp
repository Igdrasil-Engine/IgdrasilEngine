#include "RenderTarget.h"
#include "Detail/ColorFormats.h"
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
        try
        {
            if (depthAttachment) owner->device->DestroyResource(*depthAttachment);
            if (depthResolve) owner->device->DestroyResource(*depthResolve);
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}
namespace bifrost::forge
{
    Texture RenderTarget::ColorTexture(uint32_t index) const
    {
        if (!_state || index >= _state->colors.size()) throw std::out_of_range("Render target color attachment index is out of range.");
        Texture result; result._state = _state->colors[index]; return result;
    }
    Texture RenderTarget::DepthTexture() const
    {
        if (!_state || !_state->depth) throw std::logic_error("Render target has no depth attachment.");
        Texture result; result._state = _state->depth; return result;
    }
    RenderTarget RenderContext::CreateRenderTarget(const RenderTargetDescription& description)
    {
        _state->RequireDevice();
        auto formats = description.colorFormats;
        if (formats.empty() && description.colorFormat != Format::Undefined) formats.push_back(description.colorFormat);
        if (!description.width || !description.height || (formats.empty() && description.depthFormat == Format::Undefined))
            throw std::invalid_argument("Render targets need positive dimensions and at least one attachment.");
        if (formats.size() > 8 || !description.samples || description.samples > 64 || (description.samples & (description.samples - 1)))
            throw std::invalid_argument("Forge targets require at most eight colors and samples of 1,2,4,8,16,32 or 64.");
        for (auto format : formats)
            if (format != Format::R8G8B8A8Unorm && format != Format::R8G8B8A8Srgb && format != Format::R16G16B16A16Sfloat && format != Format::R32G32B32A32Sfloat && !detail::IsUnsignedColor(format))
                throw std::invalid_argument("Unsupported Forge color attachment format.");
        if (description.storage && (description.samples != 1 || formats.empty()))
            throw std::invalid_argument("Storage targets require single-sample color attachments.");
        if (description.storage) for (auto format : formats)
            if (format == Format::R8G8B8A8Srgb) throw std::invalid_argument("sRGB storage attachments are not supported.");
        if (description.depthFormat != Format::Undefined && description.depthFormat != Format::D32Sfloat && description.depthFormat != Format::D24UnormS8Uint && description.depthFormat != Format::D32SfloatS8Uint)
            throw std::invalid_argument("Unsupported Forge depth/stencil attachment format.");
        auto state = std::make_shared<detail::RenderTargetState>(); state->owner = _state; state->description = description;
        state->description.colorFormats = formats;
        const auto create = [&](Format format, bool depth, uint32_t samples)
        {
            auto texture = std::make_shared<detail::TextureState>(); texture->owner = _state;
            texture->width = description.width; texture->height = description.height; texture->renderAttachment = true;
            texture->aspect = depth ? ImageAspect::Depth : ImageAspect::Color;
            texture->srgb = format == Format::R8G8B8A8Srgb;
            ImageProperties image{}; image.format = format; image.extent = {description.width, description.height, 1};
            image.samples = samples;
            image.usage = depth ? ImageUsageFlags::DepthStencilAttachment : ImageUsageFlags::ColorAttachment;
            if (samples == 1) image.usage = image.usage | ImageUsageFlags::Sampled | (depth ? ImageUsageFlags::None : ImageUsageFlags::TransferSrc);
            if (!depth && description.storage) image.usage = image.usage | ImageUsageFlags::Storage;
            texture->image = &_state->device->CreateImage(image);
            ImageViewProperties view{}; view.image = texture->image; view.subresource.aspects = texture->aspect;
            texture->view = &_state->device->CreateImageView(view);
            SamplerProperties sampler{}; sampler.maxLod = 0;
            if (detail::IsUnsignedColor(format)) sampler.minFilter = sampler.magFilter = sampler.mipmapFilter = Filter::Nearest;
            sampler.addressU = sampler.addressV = sampler.addressW = SamplerAddressMode::ClampToEdge;
            if (depth) sampler.minFilter = sampler.magFilter = sampler.mipmapFilter = Filter::Nearest;
            texture->sampler = &_state->device->CreateSampler(sampler);
            return texture;
        };
        for (auto format : formats)
        {
            state->colors.push_back(create(format,false,1));
            if (description.samples > 1) state->multisampleColors.push_back(create(format,false,description.samples));
        }
        if (description.depthFormat != Format::Undefined)
        {
            state->depth = create(description.depthFormat, true,1);
            if (description.samples > 1) state->multisampleDepth = create(description.depthFormat,true,description.samples);
            ImageViewProperties view{}; view.image = state->multisampleDepth ? state->multisampleDepth->image : state->depth->image;
            view.subresource.aspects = ImageAspect::Depth;
            if (description.depthFormat != Format::D32Sfloat) view.subresource.aspects = ImageAspect::Depth | ImageAspect::Stencil;
            state->depthAttachment = &_state->device->CreateImageView(view);
            if (state->multisampleDepth)
            {
                view.image = state->depth->image; state->depthResolve = &_state->device->CreateImageView(view);
            }
        }
        RenderTarget result; result._state = std::move(state); return result;
    }
    void RenderTarget::ReadColorRgba8(uint8_t* destination, size_t length, uint32_t index) const { ReadColor(destination,length,index,false); }
    void RenderTarget::ReadColorUint32(uint8_t* destination, size_t length, uint32_t index) const { ReadColor(destination,length,index,true); }
    void RenderTarget::ReadColor(uint8_t* destination, size_t length, uint32_t index, bool integer) const
    {
        if (!_state || index >= _state->colors.size()) throw std::out_of_range("Render target color attachment index is out of range.");
        const auto color = _state->colors[index];
        if (!color->contentValid) throw std::logic_error("Render and Store target color before readback.");
        const auto& p = _state->description;
        const auto channels = detail::UnsignedChannels(p.colorFormats[index]);
        const size_t stride = integer ? channels * 4 : 4;
        if (integer ? !channels : (p.colorFormats[index] != Format::R8G8B8A8Unorm && p.colorFormats[index] != Format::R8G8B8A8Srgb))
            throw std::invalid_argument("Readback numeric type does not match the color attachment format.");
        if (!destination || uint64_t(p.width) * p.height > SIZE_MAX / stride || length != size_t(p.width) * p.height * stride)
            throw std::invalid_argument("Color readback destination has an invalid size.");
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
            ImageMemoryBarrier image{}; image.image = color->image; image.oldLayout = ImageLayout::ShaderReadOnlyOptimal;
            image.newLayout = ImageLayout::TransferSourceOptimal; image.sourceAccess = AccessFlags::ShaderRead | AccessFlags::ColorAttachmentWrite; image.destinationAccess = AccessFlags::TransferRead;
            PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::AllCommands; begin.destinationStages = PipelineStage::Transfer; begin.imageBarriers = {image}; commands.PipelineBarrier(begin);
            BufferImageCopyRegion copy{}; copy.imageExtent = {p.width,p.height,1}; commands.CopyImageToBuffer(*image.image,image.newLayout,*buffer,{copy});
            image.oldLayout = image.newLayout; image.newLayout = ImageLayout::ShaderReadOnlyOptimal; image.sourceAccess = AccessFlags::TransferRead; image.destinationAccess = AccessFlags::ShaderRead;
            PipelineBarrierInfo ready{}; ready.sourceStages = PipelineStage::Transfer; ready.destinationStages = PipelineStage::AllCommands | PipelineStage::Host;
            ready.imageBarriers = {image}; ready.memoryBarriers = {{AccessFlags::TransferWrite,AccessFlags::HostRead}}; commands.PipelineBarrier(ready); commands.End();
            QueueSubmitInfo submit{}; submit.commandBuffers = {&commands}; _state->owner->graphics->Submit(submit,fence);
            if (!fence->Wait(10'000'000'000ull)) throw std::runtime_error("Render target readback timed out.");
            auto& memory = buffer->getMemory(); auto* mapped = memory.Map(); memory.Invalidate(0,length); std::memcpy(destination,mapped,length); memory.Unmap();
            cleanup();
        }
        catch (...) { try { device.WaitIdle(); cleanup(); } catch (...) {} throw; }
    }
}
