#pragma once
#include "DeviceState.h"
namespace bifrost::forge::detail
{
    struct MeshState
    {
        std::shared_ptr<DeviceState> owner;
        Buffer* vertices = nullptr;
        Buffer* indices = nullptr;
        uint32_t indexCount = 0;
        uint64_t indexOffset = 0;
        bool recyclable = false;
        ~MeshState();
    };
}
