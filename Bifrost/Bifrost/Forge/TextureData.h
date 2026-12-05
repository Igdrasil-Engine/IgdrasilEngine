#pragma once
#include <vector>
#include <cstdint>
namespace bifrost::forge
{
    /// Tightly packed RGBA8 pixels. One mip, linear filtering and repeat addressing.
    struct TextureData { uint32_t width = 0, height = 0; std::vector<uint8_t> rgba; bool srgb = true; };
}
