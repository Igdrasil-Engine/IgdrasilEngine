#pragma once
#include <cstdint>
namespace bifrost
{
    struct MemoryRequirements
    {
        uint64_t size = 0;
        uint64_t alignment = 1;
        uint32_t memoryTypeBits = 0;
    };
}
