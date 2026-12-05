#pragma once
#include "ImageAspect.h"
namespace bifrost
{
    struct ImageSubresourceLayers
    {
        ImageAspect aspect = ImageAspect::Color;
        uint32_t mipLevel = 0;
        uint32_t baseArrayLayer = 0;
        uint32_t layerCount = 1;
    };
}
