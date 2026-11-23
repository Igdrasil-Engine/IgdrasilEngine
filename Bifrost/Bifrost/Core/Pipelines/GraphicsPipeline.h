#pragma once
#include "Pipeline.h"
#include "GraphicsPipelineState.h"
namespace bifrost
{
    class GraphicsPipeline : public Pipeline
    {
        GraphicsPipelineState _state;
    protected:
        GraphicsPipeline(LogicalDevice& device, PipelineLayout& layout, const GraphicsPipelineState& state)
            : Pipeline(device, layout, PipelineBindPoint::Graphics), _state(state) {}
    public:
        const GraphicsPipelineState& getState() const { return _state; }
    };
}
