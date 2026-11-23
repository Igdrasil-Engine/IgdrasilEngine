#pragma once
#include "../Resources/Format.h"
#include <cstdint>
namespace bifrost
{
    struct SwapChainInfo
    {
        uint32_t width = 0, height = 0, imageCount = 0;
        Format format = Format::Undefined;
        uint64_t generation = 0;
    };
}
