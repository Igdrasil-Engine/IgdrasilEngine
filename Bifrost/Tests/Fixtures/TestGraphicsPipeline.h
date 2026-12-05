#pragma once
#include "../../Bifrost/Core/Pipelines/GraphicsPipeline.h"
#include "../../Bifrost/Core/Pipelines/GraphicsPipelineProperties.h"
class TestGraphicsPipeline final : public bifrost::GraphicsPipeline
{
    std::vector<std::string>& _events;
public:
    TestGraphicsPipeline(bifrost::LogicalDevice& device, const bifrost::GraphicsPipelineProperties& p, std::vector<std::string>& events)
        : GraphicsPipeline(device, *p.layout, p.state), _events(events) {}
    ~TestGraphicsPipeline() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return; ReleaseDependents();
        _events.push_back("graphics pipeline released"); DeviceResource::Release();
    }
};
