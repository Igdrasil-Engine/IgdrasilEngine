#pragma once
#include "../Core/Resources/Format.h"
#include <cstdint>
namespace bifrost::forge
{
    struct RenderTargetDescription
    {
        uint32_t width = 1, height = 1;
        Format colorFormat = Format::R8G8B8A8Unorm;
        Format depthFormat = Format::D32SfloatS8Uint;
    };
}
