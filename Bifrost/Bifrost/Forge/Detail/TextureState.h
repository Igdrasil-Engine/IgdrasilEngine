#pragma once
#include "DeviceState.h"
namespace bifrost { class Image; class ImageView; class Sampler; }
namespace bifrost::forge::detail
{
    struct TextureState
    {
        std::shared_ptr<DeviceState> owner;
        uint32_t width = 0, height = 0;
        bool srgb = true;
        Image* image = nullptr;
        ImageView* view = nullptr;
        Sampler* sampler = nullptr;
        ~TextureState();
    };
}
