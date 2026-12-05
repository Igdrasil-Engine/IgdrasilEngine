#pragma once
#include "GraphicsPipelineState.h"
#include "../Shaders/ShaderStage.h"
namespace bifrost
{
    class PipelineLayout;
    struct GraphicsPipelineProperties
    {
        PipelineLayout* layout = nullptr;
        std::vector<ShaderStage> stages;
        GraphicsPipelineState state;
    };
}
