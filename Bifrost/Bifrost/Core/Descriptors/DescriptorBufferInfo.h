#pragma once
#include "../Memory/DeviceMemory.h"
namespace bifrost
{
    class Buffer;
    struct DescriptorBufferInfo { Buffer* buffer = nullptr; uint64_t offset = 0, range = DeviceMemory::WholeSize; };
}
