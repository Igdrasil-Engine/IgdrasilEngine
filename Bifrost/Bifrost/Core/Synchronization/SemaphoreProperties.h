#pragma once
#include "SemaphoreType.h"
#include <cstdint>

namespace bifrost
{
    struct SemaphoreProperties
    {
        SemaphoreType type = SemaphoreType::Binary;
        uint64_t initialValue = 0;
    };
}
