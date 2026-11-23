#pragma once
#include "../../Bifrost/Core/RenderBackend.h"
#include "TestPhysicalDevice.h"

class TestBackend final : public bifrost::RenderBackend
{
public:
    explicit TestBackend(std::vector<std::string>& events) : RenderBackend(false)
    {
        _physicalDevices.push_back(std::make_unique<TestPhysicalDevice>(this, events));
        SetPreferredPhysicalDevice(_physicalDevices.front().get());
    }
};
