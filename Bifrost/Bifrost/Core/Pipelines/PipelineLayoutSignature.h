#pragma once
#include "../Descriptors/DescriptorBinding.h"
#include "PushConstantRange.h"
#include <vector>
namespace bifrost
{
    struct PipelineLayoutSignature
    {
        std::vector<std::vector<DescriptorBinding>> sets;
        std::vector<PushConstantRange> pushConstants;
        bool CompatiblePrefix(const PipelineLayoutSignature& other, size_t count) const;
    };
}
