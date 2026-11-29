#pragma once
#include "TextureState.h"
#include "../RenderTargetDescription.h"
namespace bifrost::forge::detail
{
    struct RenderTargetState
    {
        std::shared_ptr<DeviceState> owner;
        RenderTargetDescription description;
        std::shared_ptr<TextureState> color, depth;
        ImageView* depthAttachment = nullptr;
        bool stencilValid = false;
        ~RenderTargetState();
    };
}
