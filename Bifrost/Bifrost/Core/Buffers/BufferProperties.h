#pragma once
#include "BufferUsage.h"
#include "../Memory/MemoryProperty.h"
#include <cstdint>
namespace bifrost
{
    struct BufferProperties
    {
        uint64_t size = 0;
        BufferUsage usage = BufferUsage::None;
        MemoryProperty requiredMemory = MemoryProperty::DeviceLocal;
        MemoryProperty preferredMemory = MemoryProperty::None;
    };
}
