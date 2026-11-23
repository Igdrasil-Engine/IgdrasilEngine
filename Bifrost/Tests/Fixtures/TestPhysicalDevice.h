#pragma once
#include "../../Bifrost/Core/PhysicalDevices/PhysicalDevice.h"
#include "TestLogicalDevice.h"

class TestPhysicalDevice final : public bifrost::PhysicalDevice
{
    std::vector<std::string>& _events;
public:
    TestPhysicalDevice(const bifrost::RenderBackend* backend, std::vector<std::string>& events)
        : PhysicalDevice(backend), _events(events) {}
    std::unique_ptr<bifrost::LogicalDevice> CreateLogicalDevice(
        const bifrost::LogicalDeviceProperties& properties) const override
    {
        return std::make_unique<TestLogicalDevice>(this, properties.name, _events);
    }
};
