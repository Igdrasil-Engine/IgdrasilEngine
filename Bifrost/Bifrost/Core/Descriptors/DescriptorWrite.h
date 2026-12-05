#pragma once
#include "DescriptorBufferInfo.h"
#include "DescriptorImageInfo.h"
#include <vector>
namespace bifrost
{
    class BufferView;
    /// The binding determines the descriptor type. Supply exactly one matching payload category.
    struct DescriptorWrite
    {
        uint32_t binding = 0, arrayElement = 0;
        std::vector<DescriptorBufferInfo> buffers;
        std::vector<DescriptorImageInfo> images;
        std::vector<BufferView*> texelBuffers;
    };
}
