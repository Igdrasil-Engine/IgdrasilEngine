#pragma once
#include "../Shaders/ShaderStage.h"
namespace bifrost
{
    class PipelineLayout;
    struct ComputePipelineProperties { PipelineLayout* layout = nullptr; ShaderStage stage; };
}
