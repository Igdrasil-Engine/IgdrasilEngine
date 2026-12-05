#pragma once
#include "../../Bifrost/Core/Memory/DeviceMemory.h"
#include <vector>
#include <string>
class TestDeviceMemory final : public bifrost::DeviceMemory
{
    std::vector<uint8_t> _bytes;
    std::vector<std::string>& _events;
protected:
    void* MapInternal() override { return _bytes.data(); }
    void UnmapInternal() override {}
    void FlushInternal(uint64_t, uint64_t) override { _events.push_back("memory flushed"); }
    void InvalidateInternal(uint64_t, uint64_t) override { _events.push_back("memory invalidated"); }
public:
    TestDeviceMemory(uint64_t size, bifrost::MemoryProperty properties, std::vector<std::string>& events)
        : DeviceMemory(size, properties), _bytes(static_cast<size_t>(size)), _events(events) {}
    ~TestDeviceMemory() override { Unmap(); _events.push_back("memory freed"); }
};
