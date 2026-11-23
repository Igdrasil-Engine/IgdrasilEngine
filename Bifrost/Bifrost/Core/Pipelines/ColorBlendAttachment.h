#pragma once
#include "BlendFactor.h"
#include "BlendOperation.h"
#include <cstdint>
namespace bifrost
{
    struct ColorBlendAttachment
    {
        bool enable = false;
        BlendFactor sourceColor = BlendFactor::One, destinationColor = BlendFactor::Zero;
        BlendOperation colorOperation = BlendOperation::Add;
        BlendFactor sourceAlpha = BlendFactor::One, destinationAlpha = BlendFactor::Zero;
        BlendOperation alphaOperation = BlendOperation::Add;
        uint32_t writeMask = 0xf; // RGBA bits, low to high.
    };
}
