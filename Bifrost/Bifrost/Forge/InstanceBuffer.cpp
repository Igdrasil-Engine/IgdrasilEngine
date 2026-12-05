#include "Detail/InstanceBufferState.h"
#include "../Core/Buffers/Buffer.h"
#include "../Utils/BifrostLogging.h"
namespace bifrost::forge::detail
{
    InstanceBufferState::~InstanceBufferState() { try { if (buffer) owner->device->DestroyResource(*buffer); } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); } }
}
