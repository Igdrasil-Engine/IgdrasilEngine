#pragma once
#include "ClearColorType.h"
#include <array>
#include <cstdint>
namespace bifrost
{
    struct ClearColorValue
    {
        ClearColorType type = ClearColorType::Float;
        std::array<float, 4> float32{};
        std::array<int32_t, 4> int32{};
        std::array<uint32_t, 4> uint32{};
    };
}
