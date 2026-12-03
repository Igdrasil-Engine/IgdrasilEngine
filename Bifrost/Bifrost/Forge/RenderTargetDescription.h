#pragma once
#include "../Core/Resources/Format.h"
#include <cstdint>
#include <vector>
namespace bifrost::forge
{
    struct RenderTargetDescription
    {
        uint32_t width = 1, height = 1;
        Format colorFormat = Format::R8G8B8A8Unorm;
        Format depthFormat = Format::D32SfloatS8Uint;
        // Nonempty overrides colorFormat; retained for source compatibility.
        std::vector<Format> colorFormats;
        uint32_t samples = 1;
        bool storage = false;
    };
}
