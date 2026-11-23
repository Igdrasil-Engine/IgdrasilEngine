#pragma once
#include "../../Bifrost/Core/Buffers/BufferView.h"
#include <string>
class TestBufferView final : public bifrost::BufferView
{
    std::vector<std::string>& _events;
public:
    TestBufferView(bifrost::LogicalDevice& device, const bifrost::BufferViewProperties& p, std::vector<std::string>& events)
        : BufferView(device, p), _events(events) {}
    ~TestBufferView() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        ReleaseDependents(); _events.push_back("buffer view released"); DeviceResource::Release();
    }
};
