#pragma once
#include <cstdint>
namespace bifrost
{
    template<typename T> constexpr bool HasFlags(T value, T flags)
    { return (static_cast<uint32_t>(value) & static_cast<uint32_t>(flags)) == static_cast<uint32_t>(flags); }
}
