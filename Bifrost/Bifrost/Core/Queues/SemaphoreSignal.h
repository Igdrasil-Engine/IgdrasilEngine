#pragma once
#include <cstdint>

namespace bifrost
{
    class Semaphore;
    struct SemaphoreSignal
    {
        Semaphore* semaphore = nullptr;
        uint64_t value = 0;
    };
}
