#pragma once
#include "Pipeline.h"
namespace bifrost
{
    class ComputePipeline : public Pipeline
    {
    protected:
        ComputePipeline(LogicalDevice& device, PipelineLayout& layout) : Pipeline(device, layout, PipelineBindPoint::Compute) {}
    };
}
