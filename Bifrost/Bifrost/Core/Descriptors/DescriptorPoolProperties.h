#pragma once
#include "DescriptorPoolSize.h"
#include <vector>
namespace bifrost
{
    struct DescriptorPoolProperties
    {
        uint32_t maxSets = 1;
        std::vector<DescriptorPoolSize> sizes;
    };
}
