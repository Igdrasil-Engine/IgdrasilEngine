#pragma once
#include <cstdint>
namespace bifrost
{
    class Queue;
    struct SwapChainProperties
    {
        Queue* graphicsQueue = nullptr;
        Queue* presentQueue = nullptr;
        uint32_t preferredImageCount = 3;
        bool verticalSync = true;
    };
}
