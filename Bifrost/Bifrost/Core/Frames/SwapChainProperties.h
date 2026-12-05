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
        // Preferred mode overrides verticalSync when supported; otherwise the VSync fallback order applies.
        std::optional<PresentMode> presentMode;
    };
}
