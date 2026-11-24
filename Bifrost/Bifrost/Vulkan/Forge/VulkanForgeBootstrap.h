#pragma once
#include "../../Core/RenderBackend.h"
namespace bifrost::vulkan
{
    std::unique_ptr<RenderBackend> CreateForgeBackend(bool validation);
    LogicalDevice& CreateForgeDevice(RenderBackend& backend, BackendWindowData& window);
}
