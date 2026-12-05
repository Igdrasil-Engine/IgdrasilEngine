#pragma once
#include "Filter.h"
#include "SamplerAddressMode.h"
#include "CompareOperation.h"
#include "BorderColor.h"
namespace bifrost
{
    struct SamplerProperties
    {
        Filter minFilter = Filter::Linear, magFilter = Filter::Linear, mipmapFilter = Filter::Linear;
        SamplerAddressMode addressU = SamplerAddressMode::Repeat, addressV = SamplerAddressMode::Repeat, addressW = SamplerAddressMode::Repeat;
        float mipLodBias = 0, minLod = 0, maxLod = 1000;
        bool anisotropyEnable = false;
        float maxAnisotropy = 1;
        bool compareEnable = false;
        CompareOperation compareOperation = CompareOperation::Always;
        BorderColor borderColor = BorderColor::FloatTransparentBlack;
        bool unnormalizedCoordinates = false;
    };
}
