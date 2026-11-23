#pragma once
#include "../Synchronization/PipelineStage.h"
#include <cstdint>

namespace bifrost
{
    class Semaphore;
    struct SemaphoreWait
    {
        Semaphore* semaphore = nullptr;
        PipelineStage stages = PipelineStage::AllCommands;
        uint64_t value = 0;
    };
}
