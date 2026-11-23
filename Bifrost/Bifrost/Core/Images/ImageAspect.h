#pragma once
#include <cstdint>
namespace bifrost
{
    enum class ImageAspect : uint32_t
    {
        None = 0,
        Color = 1u << 0,
        Depth = 1u << 1,
        Stencil = 1u << 2,
    };
    constexpr ImageAspect operator|(ImageAspect a, ImageAspect b)
    { return static_cast<ImageAspect>(static_cast<uint32_t>(a) | static_cast<uint32_t>(b)); }
    constexpr ImageAspect operator&(ImageAspect a, ImageAspect b)
    { return static_cast<ImageAspect>(static_cast<uint32_t>(a) & static_cast<uint32_t>(b)); }
    inline ImageAspect& operator|=(ImageAspect& a, ImageAspect b) { return a = a | b; }
}
