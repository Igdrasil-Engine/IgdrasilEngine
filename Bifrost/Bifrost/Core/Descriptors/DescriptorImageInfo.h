#pragma once
#include "../Images/ImageLayout.h"
namespace bifrost
{
    class Sampler;
    class ImageView;
    struct DescriptorImageInfo
    {
        Sampler* sampler = nullptr;
        ImageView* imageView = nullptr;
        ImageLayout layout = ImageLayout::ShaderReadOnlyOptimal;
    };
}
