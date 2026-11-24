#pragma once
#include "DrawRequest.h"
#include <memory>
#include <vector>
namespace bifrost { class DescriptorPool; class DescriptorSet; class Buffer; class Image; class ImageView; }
namespace bifrost::forge::detail
{
    struct TextureState;
    struct SlotResources
    {
        DescriptorPool* pool = nullptr;
        uint32_t capacity = 0;
        std::vector<Buffer*> uniforms;
        std::vector<void*> mappedUniforms;
        // Reused only after the frame scheduler has waited for this slot's submission.
        std::vector<DescriptorSet*> sets;
        // A weak identity avoids keeping unused textures alive or mistaking reused
        // allocation addresses for descriptors that still contain the same image.
        std::vector<std::weak_ptr<TextureState>> descriptorTextures;
        Image* depth = nullptr;
        ImageView* depthView = nullptr;
        bool depthInitialized = false;
        // Pins every snapshot referenced by the preceding GPU submission of this slot.
        std::vector<DrawRequest> retained;
    };
}
