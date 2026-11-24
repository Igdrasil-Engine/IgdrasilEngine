#pragma once
#include <string>
#include "../../Core/RenderBackend.h"
namespace bifrost::vulkan
{
    LogicalDevice& CreateForgeDeviceWithName(RenderBackend& backend, BackendWindowData& window, const std::string& deviceName);
    std::unique_ptr<RenderBackend> CreateForgeBackend(bool validation);
    LogicalDevice& CreateForgeDevice(RenderBackend& backend, BackendWindowData& window);
}
