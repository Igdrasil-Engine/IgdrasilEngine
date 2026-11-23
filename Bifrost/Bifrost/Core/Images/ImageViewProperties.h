#pragma once
#include "ImageViewType.h"
#include "ComponentMapping.h"
#include "ImageSubresourceRange.h"
#include "../Resources/Format.h"
namespace bifrost
{
    class Image;
    struct ImageViewProperties
    {
        Image* image = nullptr;
        ImageViewType type = ImageViewType::Image2D;
        Format format = Format::Undefined; // Inherit the image's format.
        ComponentMapping components;
        ImageSubresourceRange subresource;
    };
}
