#pragma once
#include <cstdint>
namespace bifrost
{
    enum class StencilOperation : uint32_t { Keep, Zero, Replace, IncrementClamp, DecrementClamp, Invert, IncrementWrap, DecrementWrap };
}
