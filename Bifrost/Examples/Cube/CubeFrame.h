#pragma once
namespace bifrost { class Buffer; class DescriptorSet; class Image; class ImageView; }
namespace cube
{
    struct CubeFrame
    {
        bifrost::Buffer* uniform = nullptr;
        bifrost::DescriptorSet* descriptors = nullptr;
        bifrost::Image* depth = nullptr;
        bifrost::ImageView* depthView = nullptr;
        bool depthInitialized = false;
    };
}
