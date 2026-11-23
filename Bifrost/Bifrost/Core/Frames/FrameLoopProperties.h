#pragma once
#include <cstdint>
namespace bifrost
{
    struct FrameLoopProperties
    {
        uint32_t framesInFlight = 2;
        uint64_t acquireTimeout = 1'000'000'000ull;
        bool requirePresentCompletion = false;
    };
}
