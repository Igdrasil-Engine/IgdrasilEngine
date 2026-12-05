#pragma once
namespace bifrost
{
    // GPU completion is tracked externally through fences or queue/device idle.
    enum class CommandBufferState { Initial, Recording, Executable, Released };
}
