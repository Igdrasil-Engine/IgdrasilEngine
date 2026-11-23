#pragma once
#include "../../Bifrost/Core/Pipelines/PipelineLayout.h"
class TestPipelineLayout final : public bifrost::PipelineLayout
{
    std::vector<std::string>& _events;
public:
    TestPipelineLayout(bifrost::LogicalDevice& device, const bifrost::PipelineLayoutProperties& p, std::vector<std::string>& events)
        : PipelineLayout(device, p), _events(events) {}
    ~TestPipelineLayout() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return; ReleaseDependents();
        _events.push_back("pipeline layout released"); DeviceResource::Release();
    }
};
