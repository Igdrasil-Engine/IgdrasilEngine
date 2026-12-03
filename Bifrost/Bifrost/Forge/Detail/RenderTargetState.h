#pragma once
#include "TextureState.h"
#include "../RenderTargetDescription.h"
namespace bifrost::forge::detail
{
    struct RenderTargetState
    {
        std::shared_ptr<DeviceState> owner;
        RenderTargetDescription description;
        std::vector<std::shared_ptr<TextureState>> colors, multisampleColors;
        std::shared_ptr<TextureState> depth, multisampleDepth;
        ImageView* depthAttachment = nullptr;
        ImageView* depthResolve = nullptr;
        bool stencilValid = false;
        ~RenderTargetState();
    };
}
