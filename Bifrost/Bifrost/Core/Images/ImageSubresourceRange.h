#pragma once
#include "ImageAspect.h"
namespace bifrost
{
    struct ImageSubresourceRange
    {
        ImageAspect aspects = ImageAspect::Color;
        uint32_t baseMipLevel = 0;
        uint32_t levelCount = 1;
        uint32_t baseArrayLayer = 0;
        uint32_t layerCount = 1;
    };
}
