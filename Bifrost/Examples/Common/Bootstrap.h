#pragma once
#include "../../Bifrost/Core/RenderBackend.h"
#include <memory>

namespace examples
{
    // Adapter selection and native capability checks stay in Bootstrap.cpp.
    std::unique_ptr<bifrost::RenderBackend> CreateBackend(bool validation);
    bifrost::LogicalDevice& CreateDevice(bifrost::RenderBackend& backend, bifrost::BackendWindowData& window);
}
