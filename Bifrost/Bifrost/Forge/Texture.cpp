#include "Texture.h"
#include "../Core/Images/Image.h"
#include "Detail/TextureState.h"
#include "Detail/DeviceState.h"
#include "TextureData.h"
#include "../Core/Buffers/Buffer.h"
#include "../Core/Commands/CommandBuffer.h"
#include "../Core/Images/Image.h"
#include "../Core/Images/ImageView.h"
#include "../Core/Samplers/Sampler.h"
#include "../Utils/BifrostLogging.h"
#include "../Vulkan/Forge/VulkanExternalImage.h"
#include <stdexcept>
namespace bifrost::forge::detail
{
    TextureState::~TextureState()
    {
        try
        {
            if (sampler) owner->device->DestroyResource(*sampler);
            if (view) owner->device->DestroyResource(*view);
            if (image && !external) owner->device->DestroyResource(*image);
            external.reset();
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}

namespace bifrost::forge
{
    Format Texture::ColorFormat() const { if (!_state) throw std::logic_error("Empty texture."); return _state->aspect == ImageAspect::Color ? _state->image->getProperties().format : Format::Undefined; }
    void Texture::Update(const TextureData& data)
    {
        if (_state && _state->renderAttachment) throw std::logic_error("Render target attachments cannot be updated as RGBA8 textures.");
        if (_state && _state->external) throw std::logic_error("Published external textures are immutable.");
        if (!_state || !_state->image || !_state->owner)
            throw std::logic_error("Texture handle is empty.");
        if (data.width != _state->width || data.height != _state->height || data.srgb != _state->srgb ||
            !data.width || !data.height || uint64_t(data.width) * data.height > SIZE_MAX / 4 ||
            uint64_t(data.width) * data.height * 4 != data.rgba.size())
            throw std::invalid_argument("Texture updates must preserve dimensions, color-space and tightly packed RGBA8 size.");

        const Extent3D extent{data.width, data.height, 1};
        _state->owner->Upload(data.rgba.data(), data.rgba.size(), [&](CommandBuffer& commands, Buffer& staging)
        {
            ImageMemoryBarrier image{};
            image.image = _state->image;
            image.oldLayout = ImageLayout::ShaderReadOnlyOptimal;
            image.newLayout = ImageLayout::TransferDestinationOptimal;
            image.sourceAccess = AccessFlags::ShaderRead;
            image.destinationAccess = AccessFlags::TransferWrite;
            PipelineBarrierInfo begin{};
            begin.sourceStages = PipelineStage::AllCommands;
            begin.destinationStages = PipelineStage::Transfer;
            begin.imageBarriers = {image};
            commands.PipelineBarrier(begin);

            BufferImageCopyRegion copy{};
            copy.imageExtent = extent;
            commands.CopyBufferToImage(staging, *_state->image, image.newLayout, {copy});

            image.oldLayout = image.newLayout;
            image.newLayout = ImageLayout::ShaderReadOnlyOptimal;
            image.sourceAccess = AccessFlags::TransferWrite;
            image.destinationAccess = AccessFlags::ShaderRead;
            PipelineBarrierInfo ready{};
            ready.sourceStages = PipelineStage::Transfer;
            ready.destinationStages = PipelineStage::AllCommands;
            ready.imageBarriers = {image};
            commands.PipelineBarrier(ready);
        });
    }
}
