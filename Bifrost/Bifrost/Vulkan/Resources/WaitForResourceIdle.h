#pragma once
#include "../../Core/LogicalDevices/LogicalDevice.h"
#include "../../Utils/BifrostLogging.h"
#include <exception>

namespace bifrost::vulkan
{
    // Destruction must continue even when a lost device cannot become idle.
    inline void WaitForResourceIdle(LogicalDevice& device) noexcept
    {
        try { if (!device.getIsReleased()) device.WaitIdle(); }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
}
