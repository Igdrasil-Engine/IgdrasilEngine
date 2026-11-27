#pragma once
#include "DeviceState.h"
namespace bifrost { class Buffer; }
namespace bifrost::forge::detail
{
    struct InstanceBufferState { std::shared_ptr<DeviceState> owner; Buffer* buffer = nullptr; uint32_t count = 0; ~InstanceBufferState(); };
}
