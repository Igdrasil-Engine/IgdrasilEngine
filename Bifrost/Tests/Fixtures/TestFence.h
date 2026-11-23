#pragma once
#include "../../Bifrost/Core/Synchronization/Fence.h"
#include <string>
#include <vector>

class TestFence final : public bifrost::Fence
{
    bool _signaled;
    std::vector<std::string>& _events;
protected:
    bool IsSignaledInternal() const override { return _signaled; }
    bool WaitInternal(uint64_t timeout) const override
    {
        if (!_signaled && timeout == UINT64_MAX) throw std::logic_error("Test detected a wait that would block forever.");
        return _signaled;
    }
    void ResetInternal() override { _signaled = false; }
public:
    TestFence(bifrost::LogicalDevice& device, bool signaled, std::vector<std::string>& events)
        : Fence(device), _signaled(signaled), _events(events) {}
    ~TestFence() override { Release(); }
    void Complete() { _signaled = true; }
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("fence released");
        DeviceResource::Release();
    }
};
