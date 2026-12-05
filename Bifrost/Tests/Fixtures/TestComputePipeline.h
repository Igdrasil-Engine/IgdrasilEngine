#pragma once
#include "../../Bifrost/Core/Pipelines/ComputePipeline.h"
#include "../../Bifrost/Core/Pipelines/ComputePipelineProperties.h"
class TestComputePipeline final : public bifrost::ComputePipeline
{
    std::vector<std::string>& _events;
public:
    TestComputePipeline(bifrost::LogicalDevice& device, const bifrost::ComputePipelineProperties& p, std::vector<std::string>& events)
        : ComputePipeline(device, *p.layout), _events(events) {}
    ~TestComputePipeline() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return; ReleaseDependents();
        _events.push_back("compute pipeline released"); DeviceResource::Release();
    }
};
