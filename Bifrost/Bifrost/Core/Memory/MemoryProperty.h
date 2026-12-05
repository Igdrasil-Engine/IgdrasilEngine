#pragma once
#include <cstdint>
namespace bifrost
{
    enum class MemoryProperty : uint32_t
    {
        None = 0,
        DeviceLocal = 1u << 0,
        HostVisible = 1u << 1,
        HostCoherent = 1u << 2,
        HostCached = 1u << 3,
        LazilyAllocated = 1u << 4,
    };
    constexpr MemoryProperty operator|(MemoryProperty a, MemoryProperty b)
    { return static_cast<MemoryProperty>(static_cast<uint32_t>(a) | static_cast<uint32_t>(b)); }
    constexpr MemoryProperty operator&(MemoryProperty a, MemoryProperty b)
    { return static_cast<MemoryProperty>(static_cast<uint32_t>(a) & static_cast<uint32_t>(b)); }
    inline MemoryProperty& operator|=(MemoryProperty& a, MemoryProperty b) { return a = a | b; }
}
