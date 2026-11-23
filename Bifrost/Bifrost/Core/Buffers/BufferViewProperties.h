#pragma once
#include "../Resources/Format.h"
#include "../Memory/DeviceMemory.h"
namespace bifrost
{
    class Buffer;
    struct BufferViewProperties
    {
        Buffer* buffer = nullptr;
        Format format = Format::Undefined;
        uint64_t offset = 0, range = DeviceMemory::WholeSize;
    };
}
