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
        ~MeshState();
    };
}
