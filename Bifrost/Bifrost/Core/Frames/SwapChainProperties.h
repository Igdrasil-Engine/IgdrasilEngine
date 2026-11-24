#pragma once
#include <cstdint>
#include <optional>
#include "PresentMode.h"
namespace bifrost
{
    class Queue;
    struct SwapChainProperties
    {
        Queue* graphicsQueue = nullptr;
        Queue* presentQueue = nullptr;
        uint32_t preferredImageCount = 3;
        bool verticalSync = true;
        // Overrides verticalSync when set. Unsupported modes fail instead of falling back.
        std::optional<PresentMode> presentMode;
    };
}
