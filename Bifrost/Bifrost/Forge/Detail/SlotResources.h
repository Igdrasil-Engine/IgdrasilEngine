#pragma once
#include "DrawRequest.h"
#include <vector>
namespace bifrost { class DescriptorPool; class Buffer; class Image; class ImageView; }
namespace bifrost::forge::detail
{
    struct SlotResources
    {
        DescriptorPool* pool = nullptr;
        uint32_t capacity = 0;
        std::vector<Buffer*> uniforms;
        Image* depth = nullptr;
        ImageView* depthView = nullptr;
        bool depthInitialized = false;
        // Pins every snapshot referenced by the preceding GPU submission of this slot.
        std::vector<DrawRequest> retained;
    };
}
