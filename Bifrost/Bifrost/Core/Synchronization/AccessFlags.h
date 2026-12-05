#pragma once
#include <cstdint>
namespace bifrost
{
    enum class AccessFlags : uint32_t
    {
        None = 0,
        IndirectCommandRead = 1u << 0,
        IndexRead = 1u << 1,
        VertexAttributeRead = 1u << 2,
        UniformRead = 1u << 3,
        InputAttachmentRead = 1u << 4,
        ShaderRead = 1u << 5,
        ShaderWrite = 1u << 6,
        ColorAttachmentRead = 1u << 7,
        ColorAttachmentWrite = 1u << 8,
        DepthStencilAttachmentRead = 1u << 9,
        DepthStencilAttachmentWrite = 1u << 10,
        TransferRead = 1u << 11,
        TransferWrite = 1u << 12,
        HostRead = 1u << 13,
        HostWrite = 1u << 14,
        MemoryRead = 1u << 15,
        MemoryWrite = 1u << 16,
    };
    constexpr AccessFlags operator|(AccessFlags a, AccessFlags b)
    { return static_cast<AccessFlags>(static_cast<uint32_t>(a) | static_cast<uint32_t>(b)); }
    constexpr AccessFlags operator&(AccessFlags a, AccessFlags b)
    { return static_cast<AccessFlags>(static_cast<uint32_t>(a) & static_cast<uint32_t>(b)); }
    inline AccessFlags& operator|=(AccessFlags& a, AccessFlags b) { return a = a | b; }
}
