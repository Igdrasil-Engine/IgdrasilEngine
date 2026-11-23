#pragma once
#include <cstdint>
namespace bifrost
{
    enum class BufferUsage : uint32_t
    {
        None = 0,
        TransferSource = 1u << 0,
        TransferDestination = 1u << 1,
        UniformTexel = 1u << 2,
        StorageTexel = 1u << 3,
        Uniform = 1u << 4,
        Storage = 1u << 5,
        Index = 1u << 6,
        Vertex = 1u << 7,
        Indirect = 1u << 8,
    };
    constexpr BufferUsage operator|(BufferUsage a, BufferUsage b)
    { return static_cast<BufferUsage>(static_cast<uint32_t>(a) | static_cast<uint32_t>(b)); }
    constexpr BufferUsage operator&(BufferUsage a, BufferUsage b)
    { return static_cast<BufferUsage>(static_cast<uint32_t>(a) & static_cast<uint32_t>(b)); }
    inline BufferUsage& operator|=(BufferUsage& a, BufferUsage b) { return a = a | b; }
}
