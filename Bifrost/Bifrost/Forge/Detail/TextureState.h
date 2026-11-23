#pragma once
#include "DeviceState.h"
namespace bifrost { class Image; class ImageView; class Sampler; }
namespace bifrost::forge::detail
{
    struct TextureState
    {
        std::shared_ptr<DeviceState> owner;
        Image* image = nullptr;
        ImageView* view = nullptr;
        Sampler* sampler = nullptr;
        ~TextureState();
    };
}
