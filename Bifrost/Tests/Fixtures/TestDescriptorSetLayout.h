#pragma once
#include "../../Bifrost/Core/Descriptors/DescriptorSetLayout.h"
#include <string>
class TestDescriptorSetLayout final : public bifrost::DescriptorSetLayout
{
    std::vector<std::string>& _events;
public:
    TestDescriptorSetLayout(bifrost::LogicalDevice& device, const bifrost::DescriptorSetLayoutProperties& p, std::vector<std::string>& events)
        : DescriptorSetLayout(device, p), _events(events) {}
    ~TestDescriptorSetLayout() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        ReleaseDependents(); _events.push_back("descriptor layout released"); DeviceResource::Release();
    }
};
