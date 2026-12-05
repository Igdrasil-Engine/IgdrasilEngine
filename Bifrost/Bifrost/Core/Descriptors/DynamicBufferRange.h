#pragma once
#include "DescriptorType.h"
#include <cstdint>
namespace bifrost
{
    struct DynamicBufferRange
    {
        DescriptorType type = DescriptorType::UniformBufferDynamic;
        bool initialized = false;
        uint64_t baseOffset = 0, range = 0, bufferSize = 0;
    };
}
