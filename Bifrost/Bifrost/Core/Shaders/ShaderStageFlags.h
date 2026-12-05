#pragma once
#include <cstdint>
namespace bifrost
{
    enum class ShaderStageFlags : uint32_t
    {
        None = 0, Vertex = 1u << 0, TessellationControl = 1u << 1, TessellationEvaluation = 1u << 2,
        Geometry = 1u << 3, Fragment = 1u << 4, Compute = 1u << 5, AllGraphics = 0x1f, All = 0x3f
    };
    constexpr ShaderStageFlags operator|(ShaderStageFlags a, ShaderStageFlags b)
    { return static_cast<ShaderStageFlags>(static_cast<uint32_t>(a) | static_cast<uint32_t>(b)); }
}
