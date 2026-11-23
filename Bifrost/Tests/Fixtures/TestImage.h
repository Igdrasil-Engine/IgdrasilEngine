#pragma once
#include "../../Bifrost/Core/Images/Image.h"
#include "TestDeviceMemory.h"
class TestImage final : public bifrost::Image
{
    std::vector<std::string>& _events;
public:
    TestImage(bifrost::LogicalDevice& device, const bifrost::ImageProperties& properties, std::vector<std::string>& events)
        : Image(device, properties), _events(events)
    {
        _requirements = {256, 1, 1};
        _memory = std::make_unique<TestDeviceMemory>(256, properties.requiredMemory, events);
    }
    ~TestImage() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        ReleaseDependents();
        _events.push_back("image released");
        MemoryResource::Release();
    }
};
