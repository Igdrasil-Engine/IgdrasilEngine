#pragma once
#include "../../Bifrost/Core/Buffers/Buffer.h"
#include "TestDeviceMemory.h"
class TestBuffer final : public bifrost::Buffer
{
    std::vector<std::string>& _events;
public:
    TestBuffer(bifrost::LogicalDevice& device, const bifrost::BufferProperties& properties, std::vector<std::string>& events)
        : Buffer(device, properties), _events(events)
    {
        _requirements = {properties.size, 1, 1};
        _memory = std::make_unique<TestDeviceMemory>(properties.size, properties.requiredMemory, events);
    }
    ~TestBuffer() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        ReleaseDependents();
        _events.push_back("buffer released");
        MemoryResource::Release();
    }
};
