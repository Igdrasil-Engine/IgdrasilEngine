#pragma once
#include <cstdint>

namespace bifrost
{
    struct CommandPoolProperties
    {
        uint32_t familyIndex = 0;
        bool transient = false;
        bool resetCommandBuffer = true;
    };
}
