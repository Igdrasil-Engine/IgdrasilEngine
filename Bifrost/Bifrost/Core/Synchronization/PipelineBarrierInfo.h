#pragma once
#include "PipelineStage.h"
#include "MemoryBarrier.h"
#include "BufferMemoryBarrier.h"
#include "ImageMemoryBarrier.h"
#include <vector>
namespace bifrost
{
    struct PipelineBarrierInfo
    {
        PipelineStage sourceStages = PipelineStage::AllCommands, destinationStages = PipelineStage::AllCommands;
        bool byRegion = false;
        std::vector<MemoryBarrier> memoryBarriers;
        std::vector<BufferMemoryBarrier> bufferBarriers;
        std::vector<ImageMemoryBarrier> imageBarriers;
    };
}
