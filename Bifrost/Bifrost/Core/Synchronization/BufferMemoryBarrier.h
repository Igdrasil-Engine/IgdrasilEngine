#pragma once
#include "AccessFlags.h"
#include "../Memory/DeviceMemory.h"
namespace bifrost
{
    class Buffer;
    struct BufferMemoryBarrier
    {
        Buffer* buffer = nullptr;
        uint64_t offset = 0, size = DeviceMemory::WholeSize;
        AccessFlags sourceAccess = AccessFlags::None, destinationAccess = AccessFlags::None;
        uint32_t sourceQueueFamily = UINT32_MAX, destinationQueueFamily = UINT32_MAX;
    };
}
