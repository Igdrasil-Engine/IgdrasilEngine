#pragma once
#include "PushConstantRange.h"
#include <vector>
namespace bifrost
{
    class DescriptorSetLayout;
    struct PipelineLayoutProperties { std::vector<DescriptorSetLayout*> setLayouts; std::vector<PushConstantRange> pushConstants; };
}
