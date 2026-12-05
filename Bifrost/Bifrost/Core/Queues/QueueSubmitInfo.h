#pragma once
#include "SemaphoreWait.h"
#include "SemaphoreSignal.h"
#include <vector>

namespace bifrost
{
    class CommandBuffer;
    struct QueueSubmitInfo
    {
        std::vector<CommandBuffer*> commandBuffers;
        std::vector<SemaphoreWait> waitSemaphores;
        std::vector<SemaphoreSignal> signalSemaphores;
    };
}
