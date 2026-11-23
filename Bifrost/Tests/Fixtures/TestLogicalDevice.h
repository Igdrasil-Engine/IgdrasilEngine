#pragma once
#include "../../Bifrost/Core/LogicalDevices/LogicalDevice.h"
#include "TestQueue.h"

class TestLogicalDevice final : public bifrost::LogicalDevice
{
    std::vector<std::string>& _events;
public:
    TestLogicalDevice(const bifrost::PhysicalDevice* parent, const char* name,
        std::vector<std::string>& events) : LogicalDevice(parent, name), _events(events)
    {
        _queues.push_back(std::make_unique<TestQueue>(this, events));
    }
    ~TestLogicalDevice() override { Release(); _events.push_back("device destroyed"); }
    void Release() override
    {
        if (getIsReleased()) return;
        LogicalDevice::Release();
        _events.push_back("device released");
    }
};
