#pragma once
#include "../../Bifrost/Core/Samplers/Sampler.h"
class TestSampler final : public bifrost::Sampler
{
public:
    TestSampler(bifrost::LogicalDevice& device, const bifrost::SamplerProperties& p) : Sampler(device, p) {}
};
